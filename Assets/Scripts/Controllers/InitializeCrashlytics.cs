using UnityEngine;

public class InitializeCrashlytics : Singleton<InitializeCrashlytics>
{
    private Firebase.FirebaseApp App;

    private bool _ReadyToUseFirebase;

    public bool ReadyToUseFirebase => _ReadyToUseFirebase;

    void Awake()
    {
        Debug.Log(":: Initialising crashlytics");
        // Initialize Firebase
        Firebase
            .FirebaseApp
            .CheckAndFixDependenciesAsync()
            .ContinueWith(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    // Create and hold a reference to your FirebaseApp,
                    // where app is a Firebase.FirebaseApp property of your application class.
                    // Crashlytics will use the DefaultInstance, as well;
                    // this ensures that Crashlytics is initialized.
                    App = Firebase.FirebaseApp.DefaultInstance;

                    _ReadyToUseFirebase = true;

                    Debug.Log(":: Crashlytics initialised");
                }
                else
                {
                    Debug.LogError(System.String.Format(
                        "Could not resolve all Firebase dependencies: {0}", dependencyStatus));

                    // Firebase Unity SDK is not safe to use here.
                    _ReadyToUseFirebase = false;
                }
            });
    }
}