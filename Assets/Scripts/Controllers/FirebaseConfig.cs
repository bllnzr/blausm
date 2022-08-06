public class FirebaseConfig : Singleton<FirebaseConfig>
{
    /*
    private Task _FetchingConfig;
    
    protected override void Awake() {
        base.Awake();

        Firebase
            .RemoteConfig
            .FirebaseRemoteConfig
            .SetDefaults(GetDefaultData());

        _FetchingConfig = Firebase
            .RemoteConfig
            .FirebaseRemoteConfig
            .FetchAsync();
    }

    protected void Update() {
        if (_FetchingConfig != null && _FetchingConfig.IsCompleted) {
            Debug.Log("Fetched config");
            _FetchingConfig = null;

            if (Firebase
                    .RemoteConfig
                    .FirebaseRemoteConfig
                    .ActivateFetched()) {
                InitialiseData();
            }
        }
    }

    protected Dictionary<String, object> GetDefaultData() {
        var defaults = new Dictionary<string, object>();

        return defaults;
    }
    
    protected void InitialiseData() {
        Debug.Log("Remote config intialised data");
        //TODO: initialise the data, notify about new data
    }
    */
}
