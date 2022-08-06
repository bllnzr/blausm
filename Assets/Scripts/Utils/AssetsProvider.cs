using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using UnityEngine;

class AssetsProvider
{

    public static string IDFromBuildTarget(RuntimePlatform target)
    {
        var targetPlatform = target.ToString();

        if (target == RuntimePlatform.WindowsEditor) targetPlatform = "Windows";
        if (target == RuntimePlatform.WindowsPlayer) targetPlatform = "Windows";
        if (target == RuntimePlatform.IPhonePlayer) targetPlatform = "iOS";

        return targetPlatform;
    }

    private static String HOSTING = "";
    private static Dictionary<String, String> _JsonCache = new Dictionary<String, String>();

    private static AssetBundle QuestBundle;
    public static AssetBundle ConfigBundle;

    [Serializable]
    public class AssetBundleData
    {
        [SerializeField]
        public List<String> Keys = new List<String>();
        [SerializeField]
        public List<int> Values = new List<int>();
    }

    private static AssetBundleData _Timestamp;

    public static IEnumerator LoadConfigAssetBundle(
            Action<string> logger,
            Action<string> onError,
            Action<WWW> onLoaderUpdated,
            Action onSuccess)
    {
        if (ConfigBundle != null)
        {
            ConfigBundle.Unload(true);
            ConfigBundle = null;
        }

        var loading = LoadAssetBundle(
            "q_config",
            logger,
            onError,
            onLoaderUpdated,
            b =>
            {
                ConfigBundle = b;
                onSuccess();
            });
        while (loading.MoveNext()) yield return null;
    }

    public static IEnumerator LoadQuestAssetBundle(
            string bundleName,
            Action<string> logger,
            Action<string> onError,
            Action<WWW> onLoaderUpdated)
    {
        UnloadCurrentQuestBundle();

        var loading = LoadAssetBundle(
            bundleName,
            logger,
            onError,
            onLoaderUpdated,
            b => { QuestBundle = b; });
        while (loading.MoveNext()) yield return null;

        if (QuestBundle == null) yield break;

        Debug.Log("Reading bundle");

        foreach (var name in QuestBundle.GetAllAssetNames())
        {
            if (name.EndsWith("json"))
            {
                var content = QuestBundle.LoadAsset<TextAsset>(name).text;
                if (content != null) _JsonCache.Add(name, content);
            }
        }
    }

    public static void UpdateTimestamp()
    {
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            try
            {
                using (var wc = new WebClient())
                {
                    Debug.Log("Loading timestamp");

                    var json = wc.DownloadString(String.Format(
                        "{0}{1}/{2}",
                        HOSTING,
                        IDFromBuildTarget(Application.platform),
                        "timestamps.json"));

                    Debug.Log("JSON: " + json);

                    if (json != null)
                        _Timestamp = JsonUtility.FromJson<AssetBundleData>(json);
                }
            }
            catch (WebException exc)
            {
                Debug.Log("Exception while loading timestamp");
            }
        }
    }

    private static IEnumerator LoadAssetBundle(
            string bundleName,
            Action<string> logger,
            Action<string> onError,
            Action<WWW> onLoaderUpdated,
            Action<AssetBundle> onBundleLoaded)
    {
        if (BuildConfig.Instance.SkipAssetBundles) yield break;

        AssetBundle bundleToLoad = null;
        var webError = "Error";

        if (!BuildConfig.Instance.DoNotDownloadAssetBundles)
        {
            Debug.Log("Trying to load from web");

            #region Try to update data file
            UpdateTimestamp();
            #endregion            

            Debug.Log("Downloading bundle");
            var e = DownloadAssetBundle(
                    bundleName,
                    logger,
                    (err) => { webError = err; },
                    onLoaderUpdated,
                    (AssetBundle ab) =>
                    {
                        bundleToLoad = ab;
                        onBundleLoaded(ab);
                    });

            while (e.MoveNext())
                yield return null;
        }

        if (bundleToLoad == null)
        { // load from local storage
            Debug.Log("Loading from local storage");
            Caching.ClearAllCachedVersions(bundleName);
            var streamingBundlePath = Path.Combine(Application.streamingAssetsPath, bundleName);

            if (Application.platform == RuntimePlatform.Android)
            {
                logger($"Parsing bundle {bundleName}");
                var reader = new WWW(streamingBundlePath);

                yield return reader;

                if (!reader.isDone)
                {
                    Debug.LogError(reader.error);

                    onError(reader.error);
                    yield break;
                }
                else
                {
                    onBundleLoaded(reader.assetBundle);
                    bundleToLoad = reader.assetBundle;
                }
            }
            else
            {
                if (File.Exists(streamingBundlePath))
                {
                    bundleToLoad = AssetBundle.LoadFromFile(streamingBundlePath);
                }
            }
        }

        if (bundleToLoad == null)
        {
            onError(webError);
        }
        else
        {
            onBundleLoaded(bundleToLoad);
        }
    }

    private static IEnumerator DownloadAssetBundle(
            string bundleName,
            Action<string> logger,
            Action<string> onError,
            Action<WWW> onLoaderUpdated,
            Action<AssetBundle> onCompleted)
    {

        var webPathName = $"{HOSTING}{IDFromBuildTarget(Application.platform)}/{bundleName}";

        Debug.Log("Trying to download bundle: " + webPathName);

        var newBundleKey = 0;
        if (!PlayerPrefs.HasKey(bundleName))
        {
            PlayerPrefs.SetInt(bundleName, newBundleKey);
        }
        newBundleKey = PlayerPrefs.GetInt(bundleName);

        if (_Timestamp != null)
        {
            for (var i = 0; i < _Timestamp.Keys.Count; i++)
                if (_Timestamp.Keys[i] == bundleName)
                {
                    newBundleKey = _Timestamp.Values[i];
                    break;
                }
        }

        while (!Caching.ready) yield return null;

        if (PlayerPrefs.GetInt(bundleName) != newBundleKey)
        {
            PlayerPrefs.SetInt(bundleName, newBundleKey);

            Caching.ClearAllCachedVersions(bundleName);
        }

        using (var www = WWW.LoadFromCacheOrDownload(webPathName, PlayerPrefs.GetInt(bundleName)))
        {

            onLoaderUpdated(www);

            while (!www.isDone) yield return www;

            onLoaderUpdated(null);

            if (!string.IsNullOrEmpty(www.error))
            {
                onError(www.error);
                yield break;
            }

            onCompleted(www.assetBundle);
        }
    }

    public static void UnloadCurrentQuestBundle()
    {
        if (QuestBundle == null) return;

        QuestBundle.Unload(true);
        QuestBundle = null;

        foreach (var key in _JsonCache.Keys)
            LocalizationManager
                .Instance
                .UnregisterFile(key);

        _JsonCache.Clear();
    }

    private static T Load<T>(String path, String assetBundlePath) where T : UnityEngine.Object
    {
        if (QuestBundle != null && QuestBundle.Contains(assetBundlePath))
        {
            return QuestBundle.LoadAsset<T>(assetBundlePath);
        }
        if (ConfigBundle != null && ConfigBundle.Contains(assetBundlePath))
        {
            return ConfigBundle.LoadAsset<T>(assetBundlePath);
        }

        return Resources.Load<T>(path);
    }

    public static void LoadTranslationJson(string path)
    {
        path = UnifyPath(path);

        var abPath = Path.Combine("Assets/Resources", path);
        abPath = abPath.Replace('\\', '/') + ".csv";
        var cachePath = abPath.ToLower();

        //try loading csv as well

        Debug.Log($"Loading translation at: {path}");
        var asset = Load<TextAsset>(path, abPath);
        if (asset == null) return;

        LocalizationManager
            .Instance
            .RegisterFile(path);
    }

    public static string LoadCsv(String path)
    {
        path = UnifyPath(path);

        var abPath = Path.Combine("Assets/Resources", path);
        abPath = abPath.Replace('\\', '/') + ".csv";

        var asset = Load<TextAsset>(path, abPath);

        return asset == null ? null : asset.text;
    }

    public static UnityEngine.Object LoadPrefab(String path)
    {
        if (path == null) return null;

        path = UnifyPath(path);

        var abPath = Path.Combine("Assets/Resources", path);
        abPath = abPath.Replace('\\', '/') + ".prefab";

        return Load<UnityEngine.Object>(path, abPath);
    }

    public static string UnifyPath(string path)
    {
        if (path.StartsWith("Assets/Resources/"))
            path = path.Substring("Assets/Resources/".Length);

        return
            Path.Combine(
                Path.GetDirectoryName(path),
                Path.GetFileNameWithoutExtension(path));
    }
}
