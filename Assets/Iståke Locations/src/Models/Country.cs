
/* Iståke Locations API */

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Istaake.Locations {

    /// Represents a country in the world, which contains several locations
    [Serializable]
    public class Country {
        // Unique country id
        public string id;
        // The name of the country (can be localized in queries)
        public string name;
        // The name of the country's continent (English only)
        public string continentName;
        // Unique country code
        public string countryCode;
        // Unique continent code
        public string continentCode;
        // Base 64-encoding of a 64px by 64px bitmap of the country's flag
        public string flagBitmap;
        // SVG vector graphic of the flag
        public string flagVector;
        // List of languages spoken in the country
        public List<Language> languages;
        // The main timezone for that country
        public Timezone timezone;

        /// The following properties are included for backwards-compatibility with previous versions; this usage is deprecated and you should use lowerCamelCase instead.
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Id { get { return id; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Name { get { return name; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string ContinentName { get { return continentName; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string CountryCode { get { return countryCode; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string ContinentCode { get { return continentCode; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string FlagBitmap { get { return flagBitmap; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string FlagVector { get { return flagVector; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public List<Language> Languages { get { return languages; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public Timezone Timezone { get { return timezone; } }

        public static async Task<Country> getCountry(string id, string language) {
            return JsonUtility.FromJson<Country>(await Client.get("countries/" + id + "?language=" + language));
        }
    }

}