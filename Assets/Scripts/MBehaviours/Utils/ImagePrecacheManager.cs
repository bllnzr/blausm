using ModestTree;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class ImagePrecacheManager
{
    private object _Lock = new object();

   
    [Inject]
    private IDataProvider _DataProvider;

    public bool IsPrecacheInitialised
    {
        get => _PrecacheInitialised;
    }

    private List<CacheResource> _CacheResources = new List<CacheResource>();

    private int _PrecacheInitialSize = 0;

    private bool _PrecacheInitialised = false;

    private int _PrecacheCounter = 0;

    public void TryBeginPreCache()
    {

        lock (_Lock)
        {
            if (_PrecacheInitialised) return;

       
            _PrecacheInitialSize = _CacheResources.Count;
            _PrecacheInitialised = true;
        }

        Debug.Log($":: Starting precache ({_PrecacheInitialSize})!");

        PopPrecache();
    }

    private void PopPrecache()
    {
        CacheResource? itemToPreCache = null;

        _PrecacheCounter++;

        lock (_Lock)
        {
            if (!_CacheResources.Any())
            {
                Debug.Log(":: Precache finished!");
                return;
            }

            itemToPreCache = _CacheResources.Pop();
        }

        if (itemToPreCache.HasValue)
            _DataProvider
                .Texture2DCache
                .PreCache(itemToPreCache.Value, PopPrecache);
    }

}
