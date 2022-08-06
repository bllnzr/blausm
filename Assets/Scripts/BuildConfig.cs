using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildConfig : Singleton<BuildConfig> {
    public enum NormalisationMode {
        NONE,
        NAIVE,
        RMS
    }

    [Header("Release Switch")] 
    public bool Release;
    
    [Header("Config")]
    public string DefServer = "https://kiui8tq53c.execute-api.eu-west-2.amazonaws.com";
    
    public string DefVersion = "/prod";
    
    public string DebugDefServer = "https://cgbalv7l6h.execute-api.eu-west-2.amazonaws.com";
    
    public string DebugDefVersion = "/dev";

    public string ParamV = "1.1_";
    
    public string PaymentURL = "http://18.135.189.176/your-payment/";

    public string Server {
        get {
            if (!PlayerPrefs.HasKey($"{ParamV}DefServer")) {
                PlayerPrefs.SetString($"{ParamV}DefServer", DefServer);
                PlayerPrefs.Save();
            }

            return PlayerPrefs.GetString($"{ParamV}DefServer");
        }
        set {
            PlayerPrefs.SetString($"{ParamV}DefServer", value);
            PlayerPrefs.Save();
        }
    }

    public string Version {
        get {
            if (!PlayerPrefs.HasKey($"{ParamV}DefVersion")){
                PlayerPrefs.SetString($"{ParamV}DefVersion", DefVersion);
                PlayerPrefs.Save();
            }

            return PlayerPrefs.GetString($"{ParamV}DefVersion");
        }
        set {
            PlayerPrefs.SetString($"{ParamV}DefVersion",  value);
            PlayerPrefs.Save();
        }
    }

    public bool CompletedTutorial {
        get {
            if (!PlayerPrefs.HasKey($"{ParamV}TutorialCompleted")){
                PlayerPrefs.SetInt($"{ParamV}TutorialCompleted", 0);
                PlayerPrefs.Save();
            }

            return PlayerPrefs.GetInt($"{ParamV}TutorialCompleted") == 1;
        }
        set {
            PlayerPrefs.SetInt($"{ParamV}TutorialCompleted", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public void ResetEndpoint() {
        Server = DefServer;
        Version = DefVersion;
    }
    
    public string TermsAndConditions = "http://www.jivebird.com/terms/";
    
    public string LearnMore = "http://www.jivebird.com/";
    
    public int NumberOfRetries = 3;
    
    public bool RequestDebug = false;
    
    public int RequestTimeout;
    
    public bool KeyboardHeightDebug = false;

    [Header("Debug Settings")] 
    [SerializeField] 
    protected bool _SkipIntro;
    
    [Header("Recording Config")]
    public int RecordingSampleRate = 16000; //44100
    
    public float MaxUserRecordingTimeSec = 30.0f;
    
    public float RecordingVolumePlayback = 1.0f;
    
    public float MusicVolumePlayback = 1.0f;

    public NormalisationMode RecordingNormalisation;

    public float RMSNormalisationLevel = 0.3f;

    public int ImageCacheLimit = 20 * 1024 * 1024;
    
    public int SongsCacheLimit = 5;
    
    [Header("Selfie Config")] 
    public int MaxPhotoWidth;
    
    public int MaxPhotoHeight;
    
    [Header("Asset Bundles")]
    public bool SkipAssetBundles;
    
    public bool DoNotDownloadAssetBundles;    
    
    [Header("Placeholder Data")]
    public AudioClip PlaceholderAudioRecording;
    
    public Sprite PlaceholderImageDownload;
    
    #region Local Image Cache
    [Serializable]
    public struct CacheImageSettings {
        public string KeyID;

        public Texture2D Image;
    }
    
    [Header("Local Image Cache")]
    public List<CacheImageSettings> CachedImages = new List<CacheImageSettings>();
    #endregion
    
    #region Properties
    public bool SkipIntro => !Release && _SkipIntro;
    #endregion

    private List<Type> _ControllersList = new List<Type>() {
      
    };
    
    public int GetOrder(Type screenA, Type screenB) {
        if (screenA == screenB) return 0;
        return _ControllersList.IndexOf(screenA) - _ControllersList.IndexOf(screenB);
    }
}
