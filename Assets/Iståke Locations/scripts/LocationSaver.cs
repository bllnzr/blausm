
/* Iståke Locations API */

using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Istaake.Locations {

    /// <summary>
    /// Plugs into an Iståke location input field to persist picked location throughout Scene changes, or by default offer a location inferred from device GPS on mobile platforms.
    /// </summary>
    public class LocationSaver : PersistentLocation {

        [SerializeField][Tooltip("The PlayerPrefs key at which the location will be saved")] string playerPrefsKey = "Iståke-Location-Pref";
#pragma warning disable CS0414 // Fields only used in mobile builds (Android/iOS)
        [SerializeField][Tooltip("Whether to infer the location from the user's GPS coordinates whenever no location was saved previously (Android/iOS only); if this is turned on, ACCESS_COARSE_LOCATION must be added in Player Settings.")] bool inferFromGPS = true;
        [SerializeField][Tooltip("How far to check for nearby locations when inferring the player's location from the device GPS (in kilometres)")][Range(1, 100)] float gpsRadius = 30;
        [SerializeField][Tooltip("How long to wait for the GPS chip to turn on before timing out and giving up on getting the user's location (in seconds)")][Range(1, 60)] float gpsTimeout = 10;
#pragma warning restore CS0414

        // Location saved/retrieved from PlayerPrefs
        string savedLocationId = null;// The location ID that is saved in PlayerPrefs, at any time.
        string targetSavedLocationId = null;// The location ID that will be saved in PlayerPrefs, if it hasn't been already, in the next frame.

        // GPS data (mobile only)
#if UNITY_ANDROID || UNITY_IOS
        float latitude, longitude;
        LocationServiceStatus locationStatus = LocationServiceStatus.Failed;
#endif


        /// <summary>
        /// Called to retrieve the previously saved Location for this key.
        /// </summary>
        /// <param name="languageCode">The language in which to get the location information</param>
        /// <returns>An asynchronous Location entity.</returns>
        public async override Task<Location> GetDefaultLocation(string languageCode) {
            // Check whether a location had been saved previously
            if(savedLocationId != null) {
                return await LocationsUtility.GetLocation(savedLocationId, languageCode, true);
            }
            
#if UNITY_ANDROID || UNITY_IOS
            // Since no location had been saved, should it be inferred from device GPS coordinates?
            while(locationStatus == LocationServiceStatus.Initializing) {
                // there's a guarantee (in Awake) that this shouldn't last more than $gpsTimeout seconds
                await Task.Delay(500);
            }
            if(locationStatus == LocationServiceStatus.Stopped) {
                // if it's marked as Stopped, it means the location service was able to provide a latitude/longitude set of coordinates
                // search database for locations near this place, in a 30 km radius
                List<Location> closeLocations = await LocationsUtility.Search(latitude, longitude, gpsRadius, languageCode, 1, true);
                if(closeLocations.Count > 0) return closeLocations[0];// a location was found in this radius; pick it.
            }
#endif

            return null;
        }

        /// <summary>
        /// Called to save the location; location may be null to delete the entry.
        /// </summary>
        /// <param name="location">The location to save and persist through Scene changes</param>
        public override void SetLocation(Location location) {

            // Persist new location in PlayerPrefs (next frame)
            targetSavedLocationId = location == null ? null : location.id;

        }


        /// <summary>
        /// Called upon the Scene being loaded; will load in the preferred display location from PlayerPrefs, and initialize the GPS location on mobile if necessary.
        /// </summary>
        private IEnumerator Start() {
            // Load saved location ID from PlayerPrefs
            targetSavedLocationId = savedLocationId = PlayerPrefs.HasKey(playerPrefsKey) ? PlayerPrefs.GetString(playerPrefsKey) : null;

#if UNITY_ANDROID || UNITY_IOS
            // If none was found, perhaps location should be fetched from GPS coordinates instead
            if(savedLocationId == null && inferFromGPS) {

                if(!Input.location.isEnabledByUser) yield break;

                locationStatus = LocationServiceStatus.Initializing;

                // Start location service and wait for it to initialize (10 seconds max)
                Input.location.Start(500);// using 500 meters accuracy to save battery power by not turning GPS chip on + only requires ACCESS_COARSE_LOCATION on Android.
                for(int i = 0; i < gpsTimeout * 2; ++i) {
                    if(Input.location.status == LocationServiceStatus.Running) break;
                    yield return new WaitForSeconds(0.5f);
                }

                // Give up if after 10 seconds the service hasn't been able to start
                if(Input.location.status != LocationServiceStatus.Running) {
                    locationStatus = LocationServiceStatus.Failed;
                    yield break;
                }

                // Otherwise, fetch device location
                latitude = Input.location.lastData.latitude;
                longitude = Input.location.lastData.longitude;

                // Stop location service
                Input.location.Stop();
                locationStatus = LocationServiceStatus.Stopped;

            }
#endif

            yield break;
        }

        /// <summary>
        /// Called once per frame, to update the saved location in Player Prefs if necessary.
        /// </summary>
        private void Update() {
            // Is there a need to re-save a new location ID
            if(targetSavedLocationId != savedLocationId) {
                savedLocationId = targetSavedLocationId;
                if(savedLocationId == null) {
                    // Remove the location from PlayerPrefs
                    PlayerPrefs.DeleteKey(playerPrefsKey);
                } else {
                    PlayerPrefs.SetString(playerPrefsKey, savedLocationId);
                }
                PlayerPrefs.Save();
            }
        }


    }// class LocationSaver

}// namespace Istaake.Locations
