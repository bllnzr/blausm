
/* Iståke Locations API */

using System;
using System.Threading.Tasks;
using UnityEngine.Networking;
using UnityEngine;

namespace Istaake.Locations {
    /// <summary>
    /// Used by model classes to retrieve data from the remote API
    /// </summary>
    static class Client {

        static string baseUrl = "https://jonathan-kings.com/games-locations-api/api/v1/";

        public static async Task<string> get(string path) {
            var request = UnityWebRequest.Get(baseUrl + path);
            await request.SendWebRequest();
            if (request.isNetworkError) {
                throw new Exception("Iståke Locations API network error: " + request.error);
            }else if (request.isHttpError) {
                throw new Exception("Iståke Locations API HTTP error: " + request.error);
            }
            return request.downloadHandler.text;
        }

    }
}