using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class CacheService<T> {

    public struct CachedFile {
        public T File;

        public String Timestamp;

        public long RequestId;

        public CachedFile SetRequestId(long newRequestId) {
            return new CachedFile() {
                File = File,
                Timestamp = Timestamp,
                RequestId = newRequestId
            };
        }
    }
    
    Dictionary<string, CachedFile> _Cache = new Dictionary<string, CachedFile>();

    Dictionary<string, List<Action<T>>> _PendingSuccesses = new Dictionary<string, List<Action<T>>>();

    HashSet<string> _PendingRequests = new HashSet<string>();

    Action<string, Action<T>, Action<string>> _Resolver;

    private Action<string, CachedFile> _SaveToPersistent;

    private Func<string, bool, CachedFile?> _LoadFromPersistent;

    private Func<T, long> _GetSize;

    private long _CurrentCacheSize = 0;
    
    private long _CurrentCacheCount = 0;

    private long _RequestID = 0;
    
    private object _Lock = new object();

    private long _CacheSizeLimit;

    private long _CacheCountLimit;
    
    public CacheService(
            Action<string, Action<T>, Action<string>> resolver,
            long cacheSizeLimit = 0, long cacheCountLimit = -1,
            Action<string, CachedFile> saveToPersistent = null,
            Func<string, bool, CachedFile?> loadFromPersistent = null,
            Func<T, long> getSize = null) {
        
        _Resolver = resolver;
        _SaveToPersistent = saveToPersistent;
        _LoadFromPersistent = loadFromPersistent;
        _GetSize = getSize;
        _CacheSizeLimit = cacheSizeLimit;
        _CacheCountLimit = cacheCountLimit;
    }

    public void PreCache(CacheResource resource, Action onFinished) {
        var shouldCallFinish = false;
        var shouldCallResolver = false;
        
        void Finish(string error) {
            lock (_Lock){
                _PendingRequests.Remove(resource.ID);
            }
            
            onFinished();
        }
        
        lock (_Lock) {
            var fromPersistent = _LoadFromPersistent?.Invoke(resource.ID, true);

            var isTimestampValid = 
                fromPersistent != null &&
                string.CompareOrdinal(resource.Timestamp, fromPersistent.Value.Timestamp) == 0;
            var isAlreadyPending = _PendingRequests.Contains(resource.ID);
            
            if (isTimestampValid || isAlreadyPending){
                shouldCallFinish = true;
            } else {
                _PendingRequests.Add(resource.ID);

                shouldCallResolver = true;
            }
        }

        if (shouldCallResolver) {
            _Resolver(
                resource.ID, 
                (T result) => {
                    lock (_Lock) {
                        if (result != null) {
                            _SaveToPersistent?.Invoke(
                                resource.ID,
                                new CachedFile() {
                                    File = result,
                                    Timestamp = resource.Timestamp
                                });
                            
                            // in case sb requested the file, deliver it
                            if(_PendingSuccesses.ContainsKey(resource.ID))
                                _PendingSuccesses[resource.ID]
                                    .RemoveAll(x => {
                                        x(result);
                                        return true;
                                    });
                        }

                        _PendingRequests.Remove(resource.ID);
                    }
                    
                    Resources.UnloadUnusedAssets();
                    //GC.Collect();

                    onFinished();
                },
                Finish);
        }
        
        if (shouldCallFinish){
            onFinished();
        }
    }
    
    public void Get(CacheResource resource, Action<T> success, Action<string> failure) {
        lock (_Lock) {
            var shortId = Path.GetFileName(resource.ID);
        
            if (!_PendingSuccesses.ContainsKey(resource.ID))
                _PendingSuccesses[resource.ID] = new List<Action<T>>();
            
            _PendingSuccesses[resource.ID].Add(success);

            #region Checking out persistent source
            if (!_Cache.ContainsKey(resource.ID)) {
                var fromPersistent = _LoadFromPersistent?.Invoke(resource.ID, false);

                if (fromPersistent.HasValue) {
                    //Debug.Log($" - {shortId} loaded from persistent into cache");
                    
                    CacheItem(
                        new CacheResource() {
                            ID = resource.ID,
                            Timestamp = fromPersistent.Value.Timestamp 
                        },
                        fromPersistent.Value.File);
                }
            }
            #endregion
            
            #region Checking out loaded cache
            if(_Cache.ContainsKey(resource.ID)) {
                var cachedFile = _Cache[resource.ID];
                
                // check if timestamp valid
                if (string.CompareOrdinal(resource.Timestamp,cachedFile.Timestamp) == 0) {
                    DeliverFile(resource.ID);
                    return;
                }

                //Debug.Log($" - {shortId} outdated timestamp {cachedFile.Timestamp} vs {resource.Timestamp}...");
                Unload(resource.ID);
            }
            #endregion

            #region Checking if we already are loading said resource
            if (_PendingRequests.Contains(resource.ID)) {
                //Debug.LogWarning($"Already fetching asset with id: {shortId}");            
                return;
            }
            #endregion

            _PendingRequests.Add(resource.ID);
            
            #region Downloading resource
            void HandleDownloadError(string error) {
                lock (_Lock) {
                    //Debug.LogWarning($"Error fetching asset {shortId}: {error}");
                        
                    _PendingRequests.Remove(resource.ID);

                    _PendingSuccesses[resource.ID]
                        .RemoveAll(x => {
                            // TODO: display error texture
                            x(default(T));
                            return true;
                        });

                    failure("Result is null");   
                }
            }
            
            _Resolver(
                resource.ID, 
                (T result) => {
                    if (result == null) {
                        HandleDownloadError("Result is null");
                        return;
                    }

                    lock (_Lock){
                        _PendingRequests.Remove(resource.ID);

                        var cItem = CacheItem(resource, result);

                        //Debug.Log($" - Delivered: {resource.ID}");
                        DeliverFile(resource.ID);

                        if (_SaveToPersistent != null){
                            _SaveToPersistent.Invoke(resource.ID, cItem);
                        }
                    }
                },
                HandleDownloadError);
            #endregion   
        }
    }

    public void ClearAll() {
        lock (_Lock) {
            if (_PendingRequests.Count > 0) {
                Debug.LogWarning($"Clearing cache while {_PendingRequests.Count} pending requests");
            }

            _Cache.Clear();   
        }
    }

    private CachedFile CacheItem(CacheResource resource,  T item) {
        long cacheFileSize = 0;
        
        if (_GetSize != null) {
            cacheFileSize = _GetSize(item);
        }
        
        _CurrentCacheSize += cacheFileSize;
        _CurrentCacheCount++;

        var cachedFile = new CachedFile() {
            File = item,
            Timestamp = resource.Timestamp,
            RequestId = ++_RequestID
        };
        
        _Cache.Add(resource.ID, cachedFile);
        
        Prune();

        return cachedFile;
    }

    private void Prune() {
        var revDict = new Dictionary<CachedFile, string>();

        foreach (var key in _Cache.Keys){
            revDict.Add(_Cache[key], key);
        }

        var files = revDict.Keys.ToList();
        files.Sort((a, b) => (int)(a.RequestId - b.RequestId));
        
        var id = 0;
        var logShown = false;
        bool isOverCacheLimit() => 
            _CurrentCacheSize > _CacheSizeLimit || 
            (_CacheCountLimit > 0 && _CurrentCacheCount > _CacheCountLimit);
        
        while (isOverCacheLimit() && id < files.Count){
            if (!logShown) {
                logShown = true;
            }
            
            Unload(revDict[files[id]]);
            id++;
        }

        Resources.UnloadUnusedAssets();
        GC.Collect();
    }
    
    private void DeliverFile(string fileID) {
        var file = _Cache[fileID].File;
        _Cache[fileID] = _Cache[fileID].SetRequestId(++_RequestID);
        
        _PendingSuccesses[fileID]
            .RemoveAll(x => {
                x(file);
                return true;
            });
    }
    
    private void Unload(string id) {        
        if (_PendingRequests.Contains(id)) {
            //Debug.LogWarning("Could not clear cache for: " + id + " - currently pending request");
            return;
        }
        
        if(!_Cache.ContainsKey(id)) {
            //Debug.LogWarning("Cache does not contain: " + id);
            return;
        }

        long fileSize = _GetSize == null ? 0 : _GetSize(_Cache[id].File);

        //Debug.Log($" - Unloading {Path.GetFileName(id)} with ID {_Cache[id].RequestId} - freed {fileSize}");

        _CurrentCacheSize -= fileSize;
        _CurrentCacheCount--;
        
        _Cache.Remove(id);
    }
}

[Serializable]
public struct CacheResource {
    public string ID;

    public string Timestamp;
}

