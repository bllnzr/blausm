using System;
using TinyMessenger;

public class Msg
{
    #region Screen Navigation
    public class ShowScreenWorker : TinyMessenger.ITinyMessage
    {
        private static ShowScreenWorker _Instance = null;

        public Type ControllerClass;
        public bool Animated;
        public float RemainingAnimationTime;
        public object[] ExtraValues;

        #region Implementation
        public static ShowScreenWorker Get(Type controllerClass, bool animated, float remainingAnimTime, object[] extra)
        {
            if (_Instance == null)
                _Instance = new ShowScreenWorker();

            _Instance.ControllerClass = controllerClass;
            _Instance.Animated = animated;
            _Instance.RemainingAnimationTime = remainingAnimTime;
            _Instance.ExtraValues = extra;

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion        
    }

    public class HideScreen : TinyMessenger.ITinyMessage
    {
        private static HideScreen _Instance = null;

        public Type ControllerClass;
        public bool Animated;
        public Action<float> FinishedHideAnimation;

        #region Implementation
        public static HideScreen Get(
                Type controllerClass,
                bool animated,
                Action<float> finishedHideAnimation = null)
        {
            if (_Instance == null)
                _Instance = new HideScreen();

            _Instance.ControllerClass = controllerClass;
            _Instance.Animated = animated;
            _Instance.FinishedHideAnimation = finishedHideAnimation;

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion
    }
    #endregion

    public class PlaySound : TinyMessenger.ITinyMessage
    {
        private static PlaySound _Instance = null;

        public SoundController.Sounds Sound;
        public float Volume;

        #region Implementation
        public static PlaySound Get(
            SoundController.Sounds sound,
            float volume = 1.0f)
        {
            if (_Instance == null)
                _Instance = new PlaySound();

            _Instance.Sound = sound;
            _Instance.Volume = volume;

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion
    }

    public class Vibrate : TinyMessenger.ITinyMessage
    {

        public enum VibrateType
        {
            LIGHT,
            MEDIUM,
            HEAVY,
            SUCCESS,
            ERROR,
            WARNING
        }

        public VibrateType Type;

        private static Vibrate _Instance = null;

        #region Implementation
        public static Vibrate Get(VibrateType type)
        {
            if (_Instance == null)
                _Instance = new Vibrate();

            _Instance.Type = type;

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion
    }

    public class LanguageChanged : ITinyMessage
    {
        private static LanguageChanged _Instance;

        #region Implementation
        public static LanguageChanged Get()
        {
            if (_Instance == null)
                _Instance = new LanguageChanged();

            return _Instance;
        }

        public object Sender { get { return null; } }
        #endregion
    }

    public class AttemptPlaySong : ITinyMessage
    {
        private static AttemptPlaySong _Instance;

        public SongModel Song;
        public bool PreviewSong;

        #region Implementation
        public static AttemptPlaySong Get(SongModel song, bool previewSong = true)
        {
            if (_Instance == null)
                _Instance = new AttemptPlaySong();

            _Instance.Song = song;
            _Instance.PreviewSong = previewSong;

            return _Instance;
        }

        public object Sender { get { return null; } }
        #endregion
    }

    public class SongReadyToPlay : ITinyMessage
    {
        private static SongReadyToPlay _Instance;

        public SongModel Song;

        public bool PreviewSong;

        #region Implementation
        public static SongReadyToPlay Get(SongModel song, bool previewSong = true)
        {
            if (_Instance == null)
                _Instance = new SongReadyToPlay();

            _Instance.Song = song;
            _Instance.PreviewSong = previewSong;

            return _Instance;
        }

        public object Sender { get { return null; } }
        #endregion
    }

    public class StopSongPreview : ITinyMessage
    {
        private static StopSongPreview _Instance;

        #region  Implementation
        public static StopSongPreview Get()
        {
            if (_Instance == null)
                _Instance = new StopSongPreview();

            return _Instance;
        }

        public object Sender { get { return null; } }
        #endregion
    }

    public class SongChosen : ITinyMessage
    {
        private static SongChosen _Instance;
        public SongModel Song;

        #region Implementation
        public static SongChosen GetChosen(SongModel song)
        {
            if (_Instance == null)
                _Instance = new SongChosen();

            _Instance.Song = song;

            return _Instance;
        }

        public object Sender { get { return null; } }
        #endregion
    }

    public class ValidateForm : TinyMessenger.ITinyMessage
    {
        private static ValidateForm _Instance = null;

        #region Implementation
        public static ValidateForm Get()
        {
            if (_Instance == null)
                _Instance = new ValidateForm();

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion
    }

    public class FormIsInvalid : TinyMessenger.ITinyMessage
    {
        private static FormIsInvalid _Instance = null;

        #region Implementation
        public static FormIsInvalid Get()
        {
            if (_Instance == null)
                _Instance = new FormIsInvalid();

            return _Instance;
        }

        public object Sender
        {
            get { return null; }
        }
        #endregion
    }

    public class ForceLogOutRequested : TinyMessenger.ITinyMessage
    {
        private static ForceLogOutRequested _Instance = null;

        #region Implementation
        public static ForceLogOutRequested Get()
        {
            if (_Instance == null)
                _Instance = new ForceLogOutRequested();

            return _Instance;
        }

        public object Sender => null;

        #endregion
    }

    public class PlayerModelChanged : TinyMessenger.ITinyMessage
    {
        private static PlayerModelChanged _Instance = null;

        #region Implementation
        public static PlayerModelChanged Get()
        {
            if (_Instance == null)
                _Instance = new PlayerModelChanged();

            return _Instance;
        }

        public object Sender => null;

        #endregion
    }

    public class DeselectButton : TinyMessenger.ITinyMessage
    {
        private static DeselectButton _Instance = null;

        #region Implementation
        public static DeselectButton Get()
        {
            if (_Instance == null)
                _Instance = new DeselectButton();

            return _Instance;
        }

        public object Sender => null;

        #endregion
    }

    public class SlideButtonSlider : TinyMessenger.ITinyMessage
    {
        public enum SlideDirection
        {
            LEFT,
            RIGHT
        }

        private static SlideButtonSlider _Instance = null;

        public SlideDirection SlideDir;

        #region Implementation
        public static SlideButtonSlider Get(SlideDirection slideDir)
        {
            if (_Instance == null)
                _Instance = new SlideButtonSlider();

            _Instance.SlideDir = slideDir;

            return _Instance;
        }

        public object Sender => null;

        #endregion
    }

    public class LogEvent : TinyMessenger.ITinyMessage
    {
        private static LogEvent _Instance = null;

        public string Key;

        #region Implementation
        public static LogEvent Get(string key)
        {
            if (_Instance == null)
                _Instance = new LogEvent();

            _Instance.Key = key;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class LogScreenView : TinyMessenger.ITinyMessage
    {
        private static LogScreenView _Instance = null;

        public string ScreenName;

        #region Implementation
        public static LogScreenView Get(string screenName)
        {
            if (_Instance == null)
                _Instance = new LogScreenView();

            _Instance.ScreenName = screenName;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class LogGiftPicked : TinyMessenger.ITinyMessage
    {
        private static LogGiftPicked _Instance = null;

        public string GiftID;

        #region Implementation
        public static LogGiftPicked Get(string giftId)
        {
            if (_Instance == null)
                _Instance = new LogGiftPicked();

            _Instance.GiftID = giftId;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class GiftViewed : TinyMessenger.ITinyMessage
    {
        private static GiftViewed _Instance = null;

        public string GiftID;

        #region Implementation
        public static GiftViewed Get(string giftId)
        {
            if (_Instance == null)
                _Instance = new GiftViewed();

            _Instance.GiftID = giftId;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class LogEventWithParam : TinyMessenger.ITinyMessage
    {
        private static LogEventWithParam _Instance = null;

        public string Key;

        public string Param;

        public string Value;

        #region Implementation
        public static LogEventWithParam Get(string key, string param, string value)
        {
            if (_Instance == null)
                _Instance = new LogEventWithParam();

            _Instance.Key = key;
            _Instance.Param = param;
            _Instance.Value = value;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class LogEventWithParam2 : TinyMessenger.ITinyMessage
    {
        private static LogEventWithParam2 _Instance = null;

        public string Key;

        public string Param1;

        public string Value1;

        public string Param2;

        public string Value2;

        #region Implementation
        public static LogEventWithParam2 Get(string key, string param1, string value1, string param2, string value2)
        {
            if (_Instance == null)
                _Instance = new LogEventWithParam2();

            _Instance.Key = key;
            _Instance.Param1 = param1;
            _Instance.Value1 = value1;
            _Instance.Param2 = param2;
            _Instance.Value2 = value2;

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }

    public class OptionsPopupUntoggleAll : TinyMessenger.ITinyMessage
    {
        private static OptionsPopupUntoggleAll _Instance = null;

        #region Implementation
        public static OptionsPopupUntoggleAll Get()
        {
            if (_Instance == null)
                _Instance = new OptionsPopupUntoggleAll();

            return _Instance;
        }

        public object Sender => null;
        #endregion
    }
}