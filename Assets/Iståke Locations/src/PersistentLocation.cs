
/* Iståke Locations API */

using System.Threading.Tasks;
using UnityEngine;

namespace Istaake.Locations {

    /// <summary>
    /// Interface-like MonoBehaviour class to persist location data that plugs into an Iståke Input Field.
    /// See LocationSaver.cs (Istaake.Locations.LocationSaver class) for an example to develop your own overrides plugged into your own preference saving system.
    /// </summary>
    public abstract class PersistentLocation : MonoBehaviour {

        /// <summary>
        /// Override to implement saving a location once it's been selected within the Iståke Location Input Field.
        /// Will be called each time a new location is selected
        /// </summary>
        /// <param name="location">The new location, which can be saved for example</param>
        public abstract void SetLocation (Location location);

#pragma warning disable CS1998
        /// <summary>
        /// Override to implement retrieving a location that was saved prior (for example).
        /// </summary>
        /// <param name="languageCode">The language in which to obtain the location (if applicable)</param>
        /// <returns>A location to display within the selector, or null to leave it blank</returns>
        public virtual async Task<Location> GetDefaultLocation(string languageCode) { return null; }
#pragma warning restore CS1998

    }// class PersistentLocation

}// namespace Istaake.Locations
