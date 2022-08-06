/* using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;

namespace Analytics {
    public class FBEvents : Singleton<FBEvents> {
        public void LogPurchaseEvent(float paidPrice) {
            if (!FB.IsInitialized) {
                Debug.LogError("Could not log facebook purchase event - FB is not initialised!");
                return;
            }

            var price = paidPrice;
            var contentID = "['1']";
            var contentType = "product";
            var currency = "GBP";
            
            #region Log Viewed Content
            FB.LogAppEvent(
                AppEventName.ViewedContent,
                price,
                new Dictionary<string, object> {
                    [AppEventParameterName.ContentType] = contentType,
                    [AppEventParameterName.ContentID] = contentID,
                    [AppEventParameterName.Currency] = currency
                }
            );
            #endregion
            
            #region Log Added to Cart
            FB.LogAppEvent(
                AppEventName.AddedToCart,
                (float)price,
                new Dictionary<string, object> {
                    [AppEventParameterName.ContentID] = contentID,
                    [AppEventParameterName.ContentType] = contentType,
                    [AppEventParameterName.Currency] = currency
                }
            );
            #endregion
            
            #region Log Purchased
            FB.LogPurchase(price, currency);
            #endregion
            
            Debug.Log("Logged purchase event!");
        }
    }
}
*/