
/* Iståke Locations API */

using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace Istaake.Locations {

    /// <summary>
    /// Main API accessor functions; provided as an abstraction layer over Istaake.Locations.Api and Istaake.Locations.Client functions.
    /// Feel free to build your own functionality on the API directly, using this class as inspiration.
    /// </summary>
    public static class LocationsUtility {

        private static string version = null;

        /// <summary>
        /// Returns the version of the API running in the backend, or null if the backend is unresponsive.
        /// </summary>
        /// <returns>A string containing the API version number (semver), or null if no connection could be established.</returns>
        private static async Task<string> getVersion() {
            try {
                version = (await APIInfo.getInfo()).version;
                return version;
            }catch(Exception e) {
#if UNITY_EDITOR
                Debug.LogWarning("Iståke Locations Error: Cannot access remote API. Please try again later.\nIf the problem persists, please contact istaakestudio@gmail.com.\nError: " + e.Message + "\n" + e.StackTrace);
#endif
                return null;
            }
        }

        /// <summary>
        /// Returns the version of the API running in the backend.
        /// You should call this initially to make sure the network is accessible.
        /// Although not calling it will work most of the time, a warning will be logged on each request through to these functions.
        /// </summary>
        public static Task<string> Version {
            get {
                return getVersion();
            }
        }

        /// <summary>
        /// Given its ID, returns a location.
        /// </summary>
        /// <param name="locationId">The location's unique ID</param>
        /// <param name="languageCode">The language in which to query the information; ISO639-1 code. Example "en". Defaults to English.</param>
        /// <param name="full">Whether to include the country, timezone and language information in the response. Defaults to false.</param>
        /// <returns>A location object, with varying degrees of precision in the fields included depending on the query</returns>
        public static async Task<Location> GetLocation(string locationId, string languageCode = "en", bool full = false) {
            try {
                return await Location.getLocation(locationId, languageCode, full);
            } catch(Exception e) {
#if UNITY_EDITOR
                Debug.LogWarning("Iståke Locations Error: LocationsUtility.GetLocation was met with an error: " + e.Message + "\n" + e.StackTrace);
#endif
                return null;
            }
        }

        /// <summary>
        /// Given its ID, returns a country.
        /// </summary>
        /// <param name="countryId">The country's unique ID</param>
        /// <param name="languageCode">The language in which to query the information; ISO639-1 code. Example "en". Defaults to English.</param>
        /// <returns>A country object</returns>
        public static async Task<Country> GetCountry(string countryId, string languageCode = "en") {
            try {
                return await Country.getCountry(countryId, languageCode);
            }catch(Exception e) {
#if UNITY_EDITOR
                Debug.LogWarning("Iståke Locations Error: LocationsUtility.GetCountry was met with an error: " + e.Message + "\n" + e.StackTrace);
#endif
                return null;
            }
        }

        /// <summary>
        /// Search the database for a list of locations, given a string search term.
        /// </summary>
        /// <param name="searchTerm">A string to search the database for. Example "Oslo".</param>
        /// <param name="languageCode">The language in which to query the information; ISO639-1 code. Example "en". Defaults to English.</param>
        /// <param name="limit">How many entries to return at most. Defaults to 5.</param>
        /// <param name="full">Whether to include the country, timezone and language information in the response. Defaults to false.</param>
        /// <returns>A list of locations</returns>
        public static async Task<List<Location>> Search(string searchTerm, string languageCode = "en", int limit = 5, bool full = false) {
            try {
                return await Location.search(searchTerm, languageCode, limit, full);
            } catch(Exception e) {
#if UNITY_EDITOR
                Debug.LogWarning("Iståke Locations Error: LocationsUtility.Search was met with an error: " + e.Message + "\n" + e.StackTrace);
#endif
                return new List<Location>();
            }
        }

        /// <summary>
        /// Search the database for a list of locations, around a certain position (latitude/longitude)
        /// </summary>
        /// <param name="latitude">The latitude of the point to query.</param>
        /// <param name="longitude">The longitude of the point to query.</param>
        /// <param name="radius">How far to query around the original point, in kilometres. Defaults to 10km.</param>
        /// <param name="languageCode">The language in which to query the information; ISO639-1 code. Example "en". Defaults to English.</param>
        /// <param name="limit">How many entries to return at most. Defaults to 5.</param>
        /// <param name="full">Whether to include the country, timezone and language information in the response. Defaults to false.</param>
        /// <returns>A list of locations</returns>
        public static async Task<List<Location>> Search(decimal latitude, decimal longitude, decimal radius = 10, string languageCode = "en", int limit = 5, bool full = false) {
            try {
                return await Location.search(latitude, longitude, radius, languageCode, limit, full);
            } catch(Exception e) {
#if UNITY_EDITOR
                Debug.LogWarning("Iståke Locations Error: LocationsUtility.Search was met with an error: " + e.Message + "\n" + e.StackTrace);
#endif
                return new List<Location>();
            }
        }

        /// <summary>
        /// Search the database for a list of locations, around a certain position (latitude/longitude)
        /// </summary>
        /// <param name="latitude">The latitude of the point to query.</param>
        /// <param name="longitude">The longitude of the point to query.</param>
        /// <param name="radius">How far to query around the original point, in kilometres. Defaults to 10km.</param>
        /// <param name="languageCode">The language in which to query the information; ISO639-1 code. Example "en". Defaults to English.</param>
        /// <param name="limit">How many entries to return at most. Defaults to 5.</param>
        /// <param name="full">Whether to include the country, timezone and language information in the response. Defaults to false.</param>
        /// <returns>A list of locations</returns>
        public static Task<List<Location>> Search(float latitude, float longitude, float radius = 10, string languageCode = "en", int limit = 5, bool full = false) {
            return Search((decimal)latitude, (decimal)longitude, (decimal)radius, languageCode, limit, full);
        }

        /// <summary>
        /// Extension method. Returns the display name for a location, in the format %name, %region, %country.
        /// </summary>
        /// <param name="location">The location to display the name of</param>
        /// <returns>A verbose string display representation of the location</returns>
        public static string GetDisplayString(this Location location) {
            string display = location.name;
            if(location.regionName != null && location.regionName != "") display += ", " + location.regionName;
            if(location.country != null && location.country.name != null && location.country.name != "") display += ", " + location.country.name;
            return display;
        }

    }// class LocationsUtility

}// namespace Istaake.Locations
