
/* Iståke Locations API */

using System;
using System.Net;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Istaake.Locations {

    /// <summary>
    /// An input field that will suggest locations to users as they type a location name.
    /// Use provided Iståke Locations Input Field prefab, which you can customise by swapping out UI elements or modifying their appearance.
    /// </summary>
    public class LocationInputField : MonoBehaviour {

        [Header("Search settings")]
        [SerializeField][Range(1, 10)][Tooltip("The maximum number of suggestions that will be displayed; call Init() manually to set to a greater value than 10")] int maxNumberOfOptions = 5;
        [SerializeField][Tooltip("2-character language code that suggestions will be shown in")] string queryLanguage = "en";

        [Header("Display settings")]
        [SerializeField][Tooltip("Hide suggestions when Input Field loses focus")] bool hideSuggestionsWhenUnfocused = true;
#pragma warning disable CS0414 // Following field only used on mobile (Android/iOS)
        [SerializeField][Tooltip("Always show suggestions on mobile (Android/iOS)")] bool alwaysShowSuggestionsOnMobile = true;
#pragma warning restore CS0414
        [SerializeField][Tooltip("Default accent colour")] Color noSelectionColor = Color.grey;
        [SerializeField][Tooltip("Accent colour for invalid selections")] Color invalidSelectionColor = Color.red;
        [SerializeField][Tooltip("Accent colour for valid selections")] Color validSelectionColor = Color.green;
        [SerializeField][Tooltip("Accent colour for network errors")] Color errorColor = Color.red;

        [Header("Persistence")]
        [SerializeField][Tooltip("If you need to initialize the InputField with a different set of parameters (such as a different language, etc), turn this option off.")] bool initOnAwake = true;
        [SerializeField][Tooltip("The provider for saving and retrieving locations selected from the input field")] PersistentLocation persistentLocation = null;

        [Header("Events")]
        [SerializeField][Tooltip("Fired when a location is selected, with the corresponding Location object.")] LocationEvent onSelect = null;
        [SerializeField][Tooltip("Fired when the user removes a selected location.")] UnityEvent onDeselect = null;

        [Header("Components")]
        [SerializeField][Tooltip("The circle shown spinning while the backend is being queried")] RectTransform loadingCircle = null;
        [SerializeField][Tooltip("Prefab for displaying the different suggested locations")] GameObject suggestionPrefab = null;
        [SerializeField][Tooltip("Parent transform of where suggestions should be shown")] Transform suggestionContainer = null;
        [SerializeField][Tooltip("A GameObject that will be activated upon network errors happening")] GameObject networkErrorDisplay = null;
        [SerializeField][Tooltip("The gradient shown at the end of the line if it's too large to fit without scroll")] CanvasRenderer gradientOverlay = null;
        [SerializeField][Tooltip("Display of the selected location's country flag, when appropriate")] RawImage flagDisplay = null;


        // The driver for location selections
        LocationSelector selector = null;

        // Selection text
        InputField inputField = null;
        string lastValQueried = "";// the last time a value was queried from the backend
        string val = "";// the current value in the InputField
        DateTime lastSelection;// the last time a key was pressed in the input field

        // Loading animation
        bool loading;
        bool fillingUp = false;
        int loadingFrames = 0;
        Image loadingCircleFill = null;

        // The suggestions shown in the past frame
        int suggestionLoadNumber = 0;

        // Accent color
        Outline outline = null;
        CanvasRenderer canvasRenderer = null;

        // Flag display
        string flagDisplayId = null;
        Texture2D flagTexture = null;




        /// <summary>
        /// The location that has been selected by the user, or null if none has been selected yet.
        /// </summary>
        public Location SelectedLocation {
            get {
                return selector.Selected;
            }
        }

        /// <summary>
        /// The location ID of the currently selected location, or null if none has been selected yet.
        /// </summary>
        public string SelectedLocationId {
            get {
                return selector.Selected != null ? selector.Selected.id : null;
            }
        }

        /// <summary>
        /// The accent color shown in the UI
        /// </summary>
        private Color Accent {
            get {
                if(outline != null) return outline.effectColor;
                else return Color.black;
            }
            set {
                outline.effectColor = value;
            }
        }

        /// <summary>
        /// Wehther user is currently typing inside the input field
        /// </summary>
        private bool IsTyping {
            get;
            set;
        }




        /// <summary>
        /// Called once when the GameObject is added to the scene.
        /// </summary>
        private void Awake() {
            // init immediately unless initOnAwake is false.
            if(initOnAwake) Init();
        }

        /// <summary>
        /// If needed, the language and max number of options can be setup using this function; must be called once, preferably in Awake() or Start() from another MonoBehaviour.
        /// Make sure to set initOnAwake to false on the component if you plan on using this.
        /// </summary>
        /// <param name="language">2-character language code; the language that information will be shown in.</param>
        /// <param name="maxNumberOfOptions">The maximum amount of suggestions displayed to end-users; must be between 1 and 100. More than 10 is generally going to be too much regardless.</param>
        public void Init(string language, int maxNumberOfOptions = 5) {

            this.queryLanguage = language;
            this.maxNumberOfOptions = maxNumberOfOptions;

            Init();
        }

        /// <summary>
        /// Sets up the component and its driver. This must happen before the input field can be used.
        /// </summary>
        public void Init() {

            if(selector != null) {
                Debug.LogWarning("You've already called Init() on this Location Input Field component. Ensure you only call Init() once per Input Field (zero if you've checked Init On Awake in the inspector).", this);
                return;
            }

            // Attempt to bind events on the input field on the Game Object, if available
            inputField = GetComponent<InputField>();
            if(inputField != null) {
                inputField.onValueChanged.AddListener(OnValueChange);
                inputField.onEndEdit.AddListener(OnEndEdit);
            } else {
                Debug.LogWarning("Iståke Input Field Warning: No InputField component found on the object. Bind events manually (OnValueChanged => OnValueChange, OnEndEdit => OnEndEdit).");
            }

            // Attempt to get the Image component from the Loading Circle
            if(loadingCircle != null) loadingCircleFill = loadingCircle.GetComponent<Image>();

            // Attempt to get the Outline component on the GameObject
            outline = GetComponent<Outline>();

            // Attempt to get the CanvasRenderer component on the GameObject
            canvasRenderer = GetComponent<CanvasRenderer>();

            // Setup defaults
            Accent = noSelectionColor;
            IsTyping = false;

            // Initialize selector
            selector = new LocationSelector(maxNumberOfOptions, queryLanguage, persistentLocation, new Action<Location>((Location location) => {
                // Called whenever a new location is selected
                if(inputField != null && location != null) {
                    inputField.SetTextWithoutNotify(location.GetDisplayString());
                }
                if(onSelect != null && location != null) onSelect.Invoke(location);
                if(onDeselect != null && location == null) onDeselect.Invoke();
            }));// selector

        }

        /// <summary>
        /// Called in OnValueChanged from the Unity UI Input Field attached to this object, if any.
        /// </summary>
        /// <param name="val">The current value of the input field</param>
        public void OnValueChange(string val) {

            if(selector == null) return;// not initialized yet

            this.val = val;
            lastSelection = DateTime.Now;
            IsTyping = true;
            selector.ResetOptions();
            Accent = noSelectionColor;

        }

        /// <summary>
        /// Called in OnEndEdit from the Unity UI Input Field
        /// </summary>
        public void OnEndEdit(string val) {

            if(selector == null) return;// not initialized yet

            if(selector.Selected != null) {
                Accent = validSelectionColor;
            }else if(val == "") {
                Accent = noSelectionColor;
            } else {
                Accent = invalidSelectionColor;
            }

        }

        /// <summary>
        /// Called once per frame, to change the appearance of the element and process new locations being loaded.
        /// </summary>
        private void Update() {

            if(selector == null) return;// not initialized yet

            updateDisplay();
            updateLoading();
            if(updateErrorState()) {
                updateSelection();
                updateSuggestions();
            }

        }

        /// <summary>
        /// Updates the general UI display for the input field
        /// </summary>
        private void updateDisplay() {

            // Update gradient overlay colour
            if(gradientOverlay != null && canvasRenderer != null) {
                Color currentColor = canvasRenderer.GetColor();
                if(inputField != null && inputField.caretPosition >= inputField.text.Length) {
                    currentColor.a = 0;// fade out the overlay gradient
                }
                gradientOverlay.SetColor(currentColor);
            }

            // Does the selected country have a flag to display yet?
            if(selector.Selected != null && selector.Selected.country != null && selector.Selected.country.flagBitmap != null && selector.Selected.country.flagBitmap != "" && flagDisplay != null) {

                if(selector.Selected.country.id != flagDisplayId) {

                    // Load the flag bitmap
                    flagDisplayId = selector.Selected.country.id;
                    string base64Image = selector.Selected.country.flagBitmap;
                    while(base64Image.Length % 4 > 0) base64Image += "=";// pad data
                    byte[] imageBytes = Convert.FromBase64String(base64Image);
                    flagTexture = new Texture2D(24, 24);
                    flagTexture.LoadImage(imageBytes);
                    flagDisplay.texture = flagTexture;
                    flagDisplay.gameObject.SetActive(true);

                }

            } else if (flagDisplayId != null) {

                // Hide any displayed flag
                flagDisplayId = null;
                flagDisplay.texture = null;
                flagDisplay.gameObject.SetActive(false);
                flagTexture = null;
            }

        }

        /// <summary>
        /// Updates the display depending on the error state.
        /// </summary>
        /// <returns>True if no error is happening, false otherwise.</returns>
        private bool updateErrorState() {

            // Disable the input field if there's an unresolved error
            if(selector.LastError != null) {
                if(inputField != null)
                    inputField.interactable = false;

                if(selector.LastError is WebException && networkErrorDisplay != null) {
                    networkErrorDisplay.SetActive(true);
                    Accent = errorColor;
                }

                return false;

            } else {
                if(inputField != null)
                    inputField.interactable = true;
                if(networkErrorDisplay != null)
                    networkErrorDisplay.SetActive(false);

                return true;
            }

        }

        /// <summary>
        /// Checks whether it's been long enough since the last key press, and queries the backend for suggestions
        /// </summary>
        private void updateSelection() {

            // Wait 250ms after the last keypress to query the backend - the amount of time that passes between key presses is 170ms for average users.
            IsTyping = (DateTime.Now - lastSelection).TotalMilliseconds < 250;

            if(val != lastValQueried && !IsTyping) {

                lastValQueried = val;
                selector.LoadOptions(val);

            }

        }

        /// <summary>
        /// Updates the Loading Circle's status if necessary
        /// </summary>
        private void updateLoading() {

            if(loadingCircle == null) return;// nothing to update

            if(selector.Loading || loadingFrames < 3) {

                // Give some time padding to the animation to bleed over a little and let it run
                if(selector.Loading) loadingFrames = 0;
                else ++loadingFrames;

                // Turn on the circle, if not on already
                if(!loading) {
                    loading = true;
                    loadingCircle.gameObject.SetActive(true);
                    loadingCircle.localEulerAngles = Vector3.zero;
                    if(loadingCircleFill != null) loadingCircleFill.fillAmount = 0;
                    fillingUp = true;
                }

                // Animate the circle rotating
                loadingCircle.Rotate(0, 0, Time.deltaTime * 800);

                // Animate the circle filling up & down, if available
                if(loadingCircleFill) {
                    if(fillingUp) {
                        loadingCircleFill.fillAmount += Time.deltaTime * 0.7f;
                        if(loadingCircleFill.fillAmount >= 0.8) {
                            loadingCircleFill.fillAmount = 0.8f;
                            fillingUp = false;
                        }
                    } else {
                        loadingCircleFill.fillAmount -= Time.deltaTime * 1.2f;
                        if(loadingCircleFill.fillAmount <= 0.1) {
                            loadingCircleFill.fillAmount = 0.1f;
                            fillingUp = true;
                        }
                    }
                }

            } else if (loading) {
                // Turn off the circle
                loading = false;
                loadingCircle.gameObject.SetActive(false);
            }

        }

        /// <summary>
        /// Updates the shown Suggestions
        /// </summary>
        private void updateSuggestions() {

            if(hideSuggestionsWhenUnfocused) {
                // show/hide suggestions depending on whether the input field (or one of its children) is focused
                GameObject focused = EventSystem.current.currentSelectedGameObject;
                bool isFocused = false;
                if(focused != null)
                    isFocused = focused == gameObject || focused.transform.parent == suggestionContainer;
#if UNITY_ANDROID || UNITY_IOS
                if(alwaysShowSuggestionsOnMobile)
                    isFocused = true;
#endif
                suggestionContainer.gameObject.SetActive(isFocused);
            }

            // Need these two to be set for the suggestions to be displayed properly.
            if(suggestionContainer != null && suggestionPrefab != null) {

                // Should the displayed suggestions be updated
                if(suggestionLoadNumber != selector.OptionsLoadNumber) {
                    suggestionLoadNumber = selector.OptionsLoadNumber;

                    // Update accent color
                    if(selector.Selected != null) {
                        Accent = validSelectionColor;
                    } else if(selector.Options.Count <= 0 && val != "" && !selector.Loading && !IsTyping) {
                        Accent = invalidSelectionColor;
                    } else {
                        Accent = noSelectionColor;
                    }

                    // Remove all shown suggestions
                    for(int i = suggestionContainer.childCount-1; i >= 0; --i) {
                        Destroy(suggestionContainer.GetChild(i).gameObject);
                    }

                    // Add one suggestion for each of the options
                    foreach(Location loc in selector.Options) {

                        GameObject option = Instantiate(suggestionPrefab, suggestionContainer);
                        Text display = option.GetComponentInChildren<Text>();
                        if(display) {
                            display.text = loc.GetDisplayString();
                        }
                        Button button = option.GetComponent<Button>();
                        if(button) {
                            button.onClick.AddListener(new UnityAction(() => {

                                // Select the location
                                selector.SetSelected(loc);

                            }));
                        }

                    }

                }

            }

        }

    }// class LocationInputField

}// namespace Istaake.Locations
