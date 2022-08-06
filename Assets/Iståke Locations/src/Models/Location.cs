
/* Iståke Locations API */

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Istaake.Locations {

    /// Represents a city or town somewhere in the world
    [Serializable]
    public class Location {
        // Unique location id; this can be used to retrieve location info from just the id
        public string id;
        // The full location name (can be localized)
        public string name;
        // The full region name in which the location is (can be localized)
        public string regionName;
        // The country that the location is found in
        public Country country;
        // The longitude of the location
        public decimal longitude;
        // The latitude of the location
        public decimal latitude;

        /// The following properties are included for backwards-compatibility with previous versions; this usage is deprecated and you should use lowerCamelCase instead.
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Id { get { return id; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Name { get { return name; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string RegionName { get { return regionName; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public Country Country { get { return country; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public decimal Longitude { get { return longitude; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public decimal Latitude { get { return latitude; } }

        [Serializable]
        private struct LocationList {
            public List<Location> locations;
        }

        /// <summary>
        /// Returns the Location object given its unique ID
        /// </summary>
        /// <param name="id">The id of the location to retrieve</param>
        /// <param name="language">The language code to use to retrieve localized fields</param>
        /// <param name="full">Whether to return the full model or a summary of the most important fields (quicker)</param>
        /// <returns>The data for a single location</returns>
        public static async Task<Location> getLocation(string id, string language, bool full) {
            var result = await Client.get("locations/" + id + "?language=" + language + "&full=" + (full ? "true" : "false"));
            return JsonUtility.FromJson<Location>(result);
        }

        /// <summary>
        /// Searches for locations by name
        /// </summary>
        /// <param name="searchTerm">The search term to search for; can be in any language</param>
        /// <param name="language">The language code to use to retrieve localized fields</param>
        /// <param name="limit">The amount of locations to return at most</param>
        /// <param name="full">Whether to return the full model or a summary of the most important fields (much quicker for large collections)</param>
        /// <returns>A list of locations with names resembling the given search term</returns>
        public static async Task<List<Location>> search(string searchTerm, string language, int limit, bool full) {
            var result = "{\"locations\":" + (await Client.get("locations/search/" + searchTerm + "?language=" + language + "&limit=" + limit + "&full=" + (full ? "true" : "false"))) + "}";
            return JsonUtility.FromJson<LocationList>(result).locations;
        }

        /// <summary>
        /// Searches for locations near a specific point in GPS coordinates
        /// </summary>
        /// <param name="latitude">The latitude around which to search for</param>
        /// <param name="longitude">The longitude around which to search for</param>
        /// <param name="radius">Radius, in kilometres, to search around the given point</param>
        /// <param name="language">The language code to use to retrieve localized fields</param>
        /// <param name="limit">The amount of locations to return at most</param>
        /// <param name="full">Whether to return the full model or a summary of the most important fields (much quicker for large collections)</param>
        /// <returns>A list of locations near the given coordinates</returns>
        public static async Task<List<Location>> search(decimal latitude, decimal longitude, decimal radius, string language, int limit, bool full) {
            var result = "{\"locations\":" + (await Client.get("locations/search/" + latitude + "/" + longitude + "?radius=" + radius + "&language=" + language + "&limit=" + limit + "&full=" + (full ? "true" : "false"))) + "}";
            return JsonUtility.FromJson<LocationList>(result).locations;
        }
    }

}