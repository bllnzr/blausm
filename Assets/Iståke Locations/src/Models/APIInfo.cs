
/* Iståke Locations API */

using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Istaake.Locations {

    /// Contains information about the remote API
    [Serializable]
    public class APIInfo {
        // The version of the remote API that will be used to respond to queries
        public string version;

        /// The following properties are included for backwards-compatibility with previous versions; this usage is deprecated and you should use lowerCamelCase instead.
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string Version { get { return version; } }

        /// <summary>
        /// Returns the current info for the API
        /// </summary>
        public static async Task<APIInfo> getInfo() {
            return JsonUtility.FromJson<APIInfo>(await Client.get("info"));
        }
    }

}