
/* Iståke Locations API */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Istaake.Locations {

    /// <summary>
    /// This Script should be added to a GameObject in order to test the API in Editor mode.
    /// Enter a search term in the inspector to get started.
    /// A number of API calls will be made and their results logged to the console.
    /// This should serve as an example of what the API can do, however it is not exhaustive.
    /// Please ensure you remove the Script from your GameObjects before shipping.
    /// </summary>
    public class LocationsTest : MonoBehaviour {

#if UNITY_EDITOR
        [SerializeField][Tooltip("The name of a real-world location to search for.")] string searchTerm = "Oslo";
        [SerializeField][Tooltip("ISO639-1 language code for the language you wish to receive responses in.")] string searchLanguage = "en";

        /// <summary>
        /// Called upon the Scene being loaded; runs tests to check the API.
        /// </summary>
        async void Start() {

            Debug.Log("Running Iståke Locations API test. This will query each of the endpoints in turn and log the returned information. Note that this script is editor-only; ensure you remove it from your GameObjects before shipping.");

            // Fetch backend version
            DateTime time = DateTime.Now;
            string version = await LocationsUtility.Version;
            double timeTaken = (DateTime.Now - time).TotalMilliseconds;
            if(version == null) {
                Debug.LogError("Cannot access Iståke Locations API. Timed out after " + timeTaken + "ms.");
                return;
            }
            Debug.Log("Iståke Locations API version: " + version + " (ping: " + timeTaken + "ms)");

            // Search a location by name
            time = DateTime.Now;
            List<Location> locations = await LocationsUtility.Search(searchTerm, searchLanguage, 10, false);
            timeTaken = (DateTime.Now - time).TotalMilliseconds;
            if(locations.Count <= 0) {
                Debug.Log("Found no results for search term " + searchTerm + ", please try again with a different search term.");
                return;
            }
            Debug.Log("Found " + locations.Count + " locations in " + timeTaken + "ms.");
            foreach(Location loc in locations) {
                Debug.Log(loc.name + ", " + loc.regionName + " at " + loc.latitude + "°N, " + loc.longitude + "°E");
            }

            // Get the first location found's full information
            time = DateTime.Now;
            Location location = await LocationsUtility.GetLocation(locations[0].id, searchLanguage, true);
            timeTaken = (DateTime.Now - time).TotalMilliseconds;
            Debug.Log("Obtained more detailed information for " + location.name + ", " + location.regionName + ", " + location.country.name + ", " + location.country.continentName + " (" + timeTaken + "ms)");
            // Note that the timezone data is already available as part of the partial (non-full) information; full information is Languages + Flags + Continent name.
            Debug.Log("Timezone: " + location.country.timezone.name + " (GMT+" + location.country.timezone.gmtOffset + ", DST+" + location.country.timezone.dstOffset + "); it is " + location.country.timezone.currentTime + " local time");
            string languages = "";
            for(int i = 0; i < location.country.languages.Count; ++i) {
                languages += location.country.languages[i].englishName + " (" + location.country.languages[i].languageCodeShort + ")";
                if(i < location.country.languages.Count - 1) languages += ", ";
            }
            Debug.Log("Languages: " + languages);

            // Search a few other locations physically around that initial location
            time = DateTime.Now;
            locations = await LocationsUtility.Search(location.latitude, location.longitude, 100, searchLanguage, 10, false);
            timeTaken = (DateTime.Now - time).TotalMilliseconds;
            Debug.Log("Found " + locations.Count + " locations surrounding " + location.name + " in " + timeTaken + "ms.");
            foreach(Location loc in locations) {
                Debug.Log(loc.name + ", " + loc.regionName + " at " + loc.latitude + "°N, " + loc.longitude + "°E");
            }

            // Find the country information of that location (useless in this situation because we've already queried the full location data already, but this is just an example).
            time = DateTime.Now;
            Country country = await LocationsUtility.GetCountry(location.country.id, searchLanguage);
            timeTaken = (DateTime.Now - time).TotalMilliseconds;
            Debug.Log("Found information about the country: " + country.name + " in " + country.continentName + " (" + country.continentCode + ") in " + timeTaken + "ms.");

            Debug.Log("This concludes this test run of the Iståke Locations API. To learn more about what the API can do, check the documentation. You can now remove the LocationsTest script from all GameObjects in your scene.");

        }
#else
        void Awake() { // not actually the same signature as the function above, to be able to compile successfully even when removing the #if macros.
            Debug.LogWarning("Iståke Locations Warning: you still have the Iståke LocationsTest MonoBehaviour on one of the GameObjects in your Scene (" + gameObject.name + "). Make sure to remove it before shipping.");
        }
#endif

    }// class LocationsTest
    
}// namespace Istaake.Locations
