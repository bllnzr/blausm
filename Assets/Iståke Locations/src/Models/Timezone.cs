
/* Iståke Locations API */

using System;

namespace Istaake.Locations {

    /// Represents a timezone that locations and countries can be in
    [Serializable]
    public class Timezone {

        // The full English name of the timezone; for example "Europe/Oslo"
        public string name;
        // The amount of hours in front of GMT the timezone is; for example, GMT+1 would be 1.
        public decimal gmtOffset;
        // The amount of hours in front of DST the timezone is; for example, DST+2 would be 2.
        public decimal dstOffset;
        // The current time in the timezone at the moment the query was processed by the API, as a yyyy-MM-dd HH:ii formatted string
        public string currentTime;

        /// The following properties are included for backwards-compatibility with previous versions; this usage is deprecated and you should use lowerCamelCase instead.
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Name { get { return name; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public decimal GmtOffset { get { return gmtOffset; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public decimal DstOffset { get { return dstOffset; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string CurrentTime { get { return currentTime; } }
    }

}