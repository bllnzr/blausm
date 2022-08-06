
/* Iståke Locations API */

using System;
using System.Net;
using System.Collections.Generic;
using UnityEngine;

namespace Istaake.Locations {

    /// <summary>
    /// Driver for selecting locations by typing a partial location name and picking a result from a list of suggestions.
    /// Please refer to implementation in LocationInputField.cs.
    /// </summary>
    public class LocationSelector {

        /// <summary>
        /// How many locations to query for at most at any one time
        /// </summary>
        private int limit;

        /// <summary>
        /// The language that will be used to display information
        /// 2-character code.
        /// </summary>
        private string language;

        /// <summary>
        /// A list of the different locations that are available to the user to choose from
        /// </summary>
        private List<Location> locationOptions = new List<Location>();

        /// <summary>
        /// The amount of times in total that a list of locations was queried.
        /// If a new list is loaded and this value has already been incremented, the list will be ignored in favour of the new (future) query.
        /// </summary>
        private int locationLoad = 0;

        /// <summary>
        /// A provider for the default location
        /// </summary>
        private PersistentLocation persistentLocation = null;

        /// <summary>
        /// Marks whether the previous location handed to persistent location was null; if it was, no need to re-send it as null again.
        /// </summary>
        private bool isPersistentLocationNull = true;

        /// <summary>
        /// Called with the new location anytime a new location is selected on the object, or when more detail is gathered about the location.
        /// </summary>
        private Action<Location> onSelectLocation = null;



        /// <summary>
        /// The current (last) error, if any. Null otherwise.
        /// </summary>
        public Exception LastError {
            get;
            private set;
        }

        /// <summary>
        /// Whether the backend is being queried at the moment.
        /// </summary>
        public bool Loading {
            get;
            private set;
        }

        /// <summary>
        /// The currently proposed options, based on the input. May be empty.
        /// </summary>
        public List<Location> Options {
            get {
                return locationOptions;
            }
        }

        /// <summary>
        /// This value will increase each time the options are updated
        /// </summary>
        public int OptionsLoadNumber {
            get;
            private set;
        }

        /// <summary>
        /// The location that has been selected by the user, if any
        /// </summary>
        public Location Selected {
            get;
            private set;
        }




        /// <summary>
        /// Default constructor.
        /// </summary>
        /// <param name="maxNumberOfOptions">The maximum amount of options that will be loaded and given by the Selector. Defaults to 5. Must be between 1 and 100</param>
        /// <param name="queryLanguage">The language in which to query the backend.</param>
        public LocationSelector(int maxNumberOfOptions = 5, string queryLanguage = "en", PersistentLocation persistentLocation = null, Action<Location> onSelectLocation = null) {
            limit = maxNumberOfOptions;
            language = queryLanguage;
            this.persistentLocation = persistentLocation;
            this.onSelectLocation = onSelectLocation;

            Loading = false;
            Selected = null;
            OptionsLoadNumber = 0;

            if(limit < 1 || limit > 100) {
                LastError = new ArgumentException("Max number of options must be between 1 and 100.");
                return;
            }

            // Set error flag for now, until connection has been ensured to the server (can take up to ~1 second depending on network traffic).
            LastError = new InvalidOperationException("Connection to Iståke servers has not been initialized yet.");

            // Check version
            CheckVersion();
        }

        /// <summary>
        /// Checks the version from the backend, to make sure the service is available
        /// If the check fails, 
        /// </summary>
        private async void CheckVersion() {
            Loading = true;
            string version = await LocationsUtility.Version;
            Loading = false;
            if(version == null) LastError = new WebException("Cannot connect to Iståke servers. Please try again later.");
            else LastError = null;

            // Attempt to load the selected location from persistent location provider
            if(persistentLocation != null) {
                Loading = true;
                int currentLoad = locationLoad;
                Location persistent = await persistentLocation.GetDefaultLocation(language);
                isPersistentLocationNull = persistent == null;
                if(currentLoad == locationLoad) {
                    SetSelected(persistent);
                    Loading = false;
                }
            }

        }

        /// <summary>
        /// Loads the different Location options
        /// </summary>
        public async void LoadOptions(string query) {
            
            ResetOptions();

            if(LastError != null) {
                Debug.LogWarning("Cannot load Iståke options: " + LastError.Message);
                return;
            }

            if(query.Length < 2 || query.Length > 64) {
                // Cannot query with too little or too many characters
                return;
            }

            Loading = true;
            int currentLoad = locationLoad;
            var loaded = await LocationsUtility.Search(query, language, limit, false);
            if(currentLoad == locationLoad) {
                locationOptions = loaded;// only keep the data if no new data has been requested in the meantime.
                ++OptionsLoadNumber;
                Loading = false;
            }
        }

        /// <summary>
        /// Passes the location to the persistent location instance, if available
        /// </summary>
        /// <param name="loc"></param>
        private void persistLocation(Location loc) {

            // No need to pass it to the persistent location instance this time as it was already null the previous time.
            if(loc == null) {
                if(isPersistentLocationNull) return;
                isPersistentLocationNull = true;
            } else {
                isPersistentLocationNull = false;
            }

            // Save the value (somewhere out of this Script's control).
            if(persistentLocation != null) persistentLocation.SetLocation(loc);
            // Callback
            if(onSelectLocation != null) onSelectLocation.Invoke(Selected);
        }

        /// <summary>
        /// Resets the options list
        /// </summary>
        public void ResetOptions() {

            locationOptions = new List<Location>();
            ++locationLoad;
            ++OptionsLoadNumber;
            Loading = false;
            Selected = null;
            persistLocation(null);

        }

        /// <summary>
        /// Selects a location
        /// </summary>
        /// <param name="location">The location that has been selected by the user.</param>
        public async void SetSelected(Location location) {

            ResetOptions();
            Selected = location;

            if (Selected != null) {

                // Persist selection
                persistLocation(Selected);

                if (Selected.country == null || Selected.country.flagBitmap == "" || Selected.country.flagBitmap == null) {

                    // Load more info about the location
                    string selectedId = Selected.id;
                    Location moreDetail = await LocationsUtility.GetLocation(selectedId, language, true);
                    if(Selected != null && Selected.id == selectedId) {
                        Selected = moreDetail;// update the amount of detail given for the selected location

                        // Persist selection
                        persistLocation(Selected);

                    }

                }

            }

        }

    }// class LocationSelector

}// namespace Istaake.Locations
