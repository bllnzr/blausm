
using Firebase.Analytics;
using UnityEngine;

public class AnalyticsController : MonoBehaviour
{
    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(this, (Msg.LogEvent e) =>
            {
                FirebaseAnalytics
                    .LogEvent(e.Key);
            });

        TinyTokenManager
            .Instance
            .Register(this, (Msg.LogScreenView e) =>
            {
                var screenID = e.ScreenName;

                FirebaseAnalytics
                    .LogEvent(
                        FirebaseAnalytics.EventScreenView,
                        new Parameter(FirebaseAnalytics.ParameterScreenName, screenID),
                        new Parameter(FirebaseAnalytics.ParameterScreenClass, screenID));

                /*   if (FB.IsInitialized) {
                       FB.LogAppEvent("ScreenViewed", parameters: new Dictionary<string, object> {["ScreenID"] = screenID});
                   }*/
            });

        TinyTokenManager
            .Instance
            .Register(this, (Msg.LogEventWithParam e) =>
            {
                FirebaseAnalytics
                    .LogEvent(e.Key, e.Param, e.Value);
            });

        TinyTokenManager
            .Instance
            .Register(this, (Msg.LogEventWithParam2 e) =>
            {
                FirebaseAnalytics
                    .LogEvent(e.Key,
                        new Parameter(e.Param1, e.Value1),
                        new Parameter(e.Param2, e.Value2));
            });

        TinyTokenManager
            .Instance
            .Register(this, (Msg.LogGiftPicked e) =>
            {
                FirebaseAnalytics
                    .LogEvent(
                        FirebaseAnalytics.EventSelectItem,
                        new Parameter(FirebaseAnalytics.ParameterItemId, e.GiftID));
            });

        TinyTokenManager
            .Instance
            .Register(this, (Msg.GiftViewed e) =>
            {
                FirebaseAnalytics
                    .LogEvent(
                        FirebaseAnalytics.EventViewItem,
                        FirebaseAnalytics.ParameterItemListID, e.GiftID);
            });
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }
}
