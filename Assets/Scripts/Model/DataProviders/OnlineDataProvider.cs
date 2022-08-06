using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DG.Tweening;
using EasyMobile.MiniJSON;
using Firebase.Crashlytics;
using FullSerializer;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;
using Proyecto26;
using RSG;
using TinyMessenger;
using Firebase.Auth;

public class OnlineDataProvider : IDataProvider {

    [Inject]
    protected void Inject()
    {
      //  CancelPayment();
      //  SetIsWaitingForPaymentConfirmation(null);
    }
    public static string Address => $"{BuildConfig.Instance.Server}{BuildConfig.Instance.Version}";
    
    public static string GetEndpoint(string api) {        
      return $"{"https://kiui8tq53c.execute-api.eu-west-2.amazonaws.com/prod"}/{api}";
       //return $"{"https://cgbalv7l6h.execute-api.eu-west-2.amazonaws.com/dev"}/{api}";
    }

    public CacheService<Texture2D> Texture2DCache => _CachedTextures;

    public struct ImageResult {
        public Sprite Sprite;
        public Color MainColor;
    }
    
    private static string USER_DATA = "user_data";
    private static string PAYMENT_CONF = "IsWaitingForPaymentConfirmation";

    private CacheService<AudioClip> _CachedClips;

    private CacheService<Texture2D> _CachedTextures;

    private JivebirdUser _LoggedInUser;

    private string _PersistentDataPath;

    private CustomCertificateHandler _CustomCertHandler = new CustomCertificateHandler();
    
    private IEnumerator _LoopingForConfirmation = null;

    private String _PendingPaymentID;
    
    private bool _CancellPayment;

    [Serializable]
    private class PaypalTransactionTokenResponse {
        public string link;

        public string id;
    }

    #region Injected Fields

    #endregion
  

    public OnlineDataProvider() {
       

    }

    #region IDataProvider Implementation

    public void SendOTP4login( string phone,
            Action onSuccess, 
            Action<string> onFailure) {

       
    }       
    
 
        
    #region User Data
    public bool IsUserLoggedIn() {
        return GetLoggedInUser() != null;
    }

    public JivebirdUser GetLoggedInUser() {
        return _LoggedInUser; }

    public Action RegisterNewUser(
            JivebirdUser.JiveBirdUserProfileData data,
            Action onSuccess,
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        
        var dataObjectJson = JsonUtility.ToJson(data.GetDataObject(), true);

        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/register/"),
            Method = "POST",
            BodyString = dataObjectJson,

            ContentType = "application/json",
            RetryCallback = (err, retries) => {
                Debug.Log("Retry error : " + err +" m: "+err.Message + " try(" + retries + ")");
            }
        });

        RestClient
            .Post(request)
            .Then(res => {
                if (HandleResponseError(res, onFailure)) return;
                
                UnityWebRequest.ClearCookieCache();
                onSuccess();
            })
            .Catch(HandleError(onFailure));

        return () => { request.Abort(); };
    }









    public Action RegisterGuestUser(
            JivebirdUser.JiveBirdGuestUserProfileData data,
            Action onSuccess,
            Action<string> onFailure)
    {
        UnityWebRequest.ClearCookieCache();

        var dataObjectJson = JsonUtility.ToJson(data.GetDataObject(), true);

     
        var request = RequestDecorator(new RequestHelper
        {
            Uri = GetEndpoint("user-accounts/activateuser"),
            Method = "POST",
            BodyString = dataObjectJson,

            ContentType = "application/json",
            
            RetryCallback = (err, retries) => {
                Debug.Log("Retry error : " + err + " m: " + err.Message + " try(" + retries + ")");
            }
        });

        RestClient
            .Post(request)
            .Then(res => {
                Debug.Log(res.StatusCode);
                Debug.Log(res.Request);
                Debug.Log(res.Data);
                Debug.Log(res.Text);
                Debug.Log(res.ToString());
                if (HandleResponseError(res, onFailure)) return;

                UnityWebRequest.ClearCookieCache();
                onSuccess();
            })
            .Catch(HandleError(onFailure));

        return () => { request.Abort(); };
    }





    public Action SendFcmToken(
       string registration_id,

  string device_id,

     string cloud_message_type,

     string name,

    string user_id,

    string device_type)
    {
        UnityWebRequest.ClearCookieCache();

        JivebirdUser.TokenRegisterationData data = new JivebirdUser.TokenRegisterationData();

        var dataObjectJson = JsonUtility.ToJson(data.GetDataObject(registration_id,device_id,cloud_message_type,name,user_id,device_type), true);


        var request = RequestDecorator(new RequestHelper
        {
            Uri = GetEndpoint("/notification/register/fcm"),
            Method = "POST",
            BodyString = dataObjectJson,

            ContentType = "application/json",

            RetryCallback = (err, retries) => {
                Debug.Log("Retry error : " + err + " m: " + err.Message + " try(" + retries + ")");
            }
        });

        RestClient
            .Post(request)
            .Then(res =>
            {
                Debug.Log(res.Error);
                Debug.Log(res.StatusCode);
                Debug.Log(res.Request);
                Debug.Log(res.Data);
                Debug.Log(res.Text);
                Debug.Log(res.ToString());

            
                UnityWebRequest.ClearCookieCache();


            });
          

        return () => { request.Abort(); };
    }







    string GuestToken;
    string Guestemail;
    public Action GuestLoginUser(
           string email,
           string mobile,
           string device_id,
           string first_name,
           string last_name,
           Action<string> onSuccess,
           Action<string> onFailure)
    {
        UnityWebRequest.ClearCookieCache();
        Debug.Log("Logging in as guest");

       


        JivebirdUser.Guest data = new JivebirdUser.Guest() ;
        var dataObjectJson = JsonUtility.ToJson(data.GetDataObject(email,mobile,device_id,first_name,last_name), true);
        Debug.Log(dataObjectJson);


      






        var request = RequestDecorator(new RequestHelper
        {
            // Uri = GetEndpoint("user-accounts/create-guest-user"),
            Uri = GetEndpoint("user-accounts/create-guest-user"),
            Method = "POST",
            BodyString = dataObjectJson,

            ContentType = "application/json"
           });

       



        RestClient
            .Post(request)
            .Then((response) => {
                Debug.Log(response.Text.ToString());
                Debug.Log(response.Error);
                if (HandleResponseError(response, onFailure))
                {
                  
                    Debug.Log($"error{response.Error}");
                    return;
                }
              
                UnityWebRequest.ClearCookieCache();

               

                var loginResp = JsonUtility.FromJson<JivebirdUser.GuestResponse>(response.Text);

                Guestemail = email;
                GuestToken = loginResp.token;

                PlayerPrefs.SetString("GuestName", first_name);
                PlayerPrefs.SetString("GuestLoginToken", GuestToken);
              

                onSuccess(loginResp.status_code.ToString());
                // no token returned
                if (string.IsNullOrEmpty(loginResp.token))
                {
                    onFailure(loginResp.token);
                    return;
                }

                Debug.Log(loginResp.ToString());
            
              
            })
            .Catch(HandleError(onFailure));

        return () => request.Abort();
       
    }

    
   

    public Action LoginUser(
            string email,
            string password,
            Action onSuccess,
            Action<string> onFailure) {

       
        UnityWebRequest.ClearCookieCache();
       
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/login/"),
    
           
            Method = "POST",
            BodyString = "{\n\"login\":\""+email+"\",\n\"password\":\""+password+"\"\n}", ContentType = "application/json"

        });
        
        RestClient
            .Post(request)
            .Then((response) => {
                Debug.Log(response.Error);
                Debug.Log(response.Text);
               
                if(response.Text.ToLower().Contains( "login or password invalid" ))
                {
                    onFailure(response.Text);
                }

                if (HandleResponseError(response, onFailure)) {
                    onFailure(response.Text);
                    return;
                }
                
                UnityWebRequest.ClearCookieCache();
                
                var loginResp = JsonUtility.FromJson<JivebirdUser.LoginDetailResponse>(response.Text);



                PlayerPrefs.SetString("logintoken", loginResp.token);

                // no token returned
                if (string.IsNullOrEmpty(loginResp.token)) {
                    onFailure(response.Text);
                    return;
                }

                _LoggedInUser = LoadUserDataFromPersistent(email);
                
                Crashlytics.SetUserId(email);

                if (_LoggedInUser == null) {
                    Debug.Log("User logged in first time, creating new record");
                    _LoggedInUser = JivebirdUser.GetNewRecord(
                        "",
                        "",
                        email,
                        password);
                } else {
                    Debug.Log("User logged in already, record loaded");
                }

                _LoggedInUser.Token = loginResp.token;
                GuestToken = null;
                
                SaveUserDataToPersistent(_LoggedInUser);
                
                onSuccess();
            })
            .Catch(HandleError(onFailure));

        return () => request.Abort();
    }

    public Action LogOut(
            Action onSuccess,
            Action<string> onFailure) {
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/logout/"),
            Method = "POST",
        });
        UnityWebRequest.ClearCookieCache();
        
        Crashlytics.SetUserId("");
        
        RestClient
            .Request(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) {
                    return;
                }
                
                UnityWebRequest.ClearCookieCache();
                
                _LoggedInUser = null;
                AppSettings
                    .Instance
                    .KeepThisUserLogged = null;
                AppSettings
                    .Instance
                    .KeepThisUserLoggedPassword = null;
                
                onSuccess();
            })
            .Catch(HandleError(onFailure));

        return () => request.Abort();
    }
    
    //TODO: implement
    /*
     
      {"id": 234, 
         "user_id": 20, 
         "gift_id": "", 
         "song_id": 12, 
         "card_id": null, 
         "photocard_id": null,
          "message": "", 
          "photo": "", 
          "photo_id": "w5srz9qkh4", 
          "recording": "music/jbs/q914cfjnlu.mp3", 
          "recording_id": "q914cfjnlu", 
          "receipt_email": null, 
          "receipt_phone": "+48600109339", 
          "sender": "+48732085706", 
          "delivery_date": null, 
          "created_date": "2020-06-17T20:42:10.775Z", 
          "notification_was_sent": true, 
          "paid": false, 
          "was_used": false}, 
     
     */
    public Action GetHistory(Action<List<SentJBHistory>> onSuccess, Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("history/"),
            Method = "GET",
        });
        
        RestClient
            .Request(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) {
                    return;
                }

                var data = "{\"List\":" + response.Text + "}";
                var history = JsonUtility.FromJson<HistoryWrapper>(data);
                
                onSuccess(history.List);
            })
            .Catch(HandleError(onFailure));

        return () => request.Abort();
    }

    public void ForceLogOut() {
        _LoggedInUser = null;
    }

    public Action GetLoggedInUserData(
            Action<JivebirdUser.JiveBirdOnlineUserProfileData> onSuccess, 
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("credits/"),
            Method = "GET",
        });

        RestClient
            .Get(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) return;
                
                try {
                    var userData = JsonUtility.FromJson<JivebirdUser.JiveBirdOnlineUserProfileData>(response.Text);

                    if (userData == null) {
                        onFailure("Error: could not load user data");
                        return;
                    }

                    onSuccess(userData);
                }
                catch (Exception e) {
                    onFailure("Error: " + e);
                    return;
                }
            })
            .Catch(HandleError(onFailure));
        
        return () => request.Abort();
    }

    public Action UpdateLoggedInUserData(
            JivebirdUser.JiveBirdOnlineUserProfileData newData, 
            Action onSuccess, 
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();

        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/profile/"),
            BodyString = JsonUtility.ToJson(newData),
            ContentType = "application/json"
        });
        
        RestClient
            .Put(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) return;
                
                Debug.Log("Data updated: "+response.Text);
                onSuccess();
            })
            .Catch(HandleError(onFailure));
        
        return () => request.Abort();
    }

    public Action ResetPassword(
            string login, 
            Action<string> onSuccess, 
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/send-reset-password-link/"),
            BodyString = "{\"login\":\"" + login + "\"}",
            ContentType = "application/json"
        });

        RestClient
            .Post(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) return;
                
                var data = JsonUtility.FromJson<JivebirdUser.LoginDetailResponse>(response.Text);
                
                onSuccess(data.detail);
            })
            .Catch(HandleError(onFailure));
        
        return () => request.Abort();
    }

    public Action ResendVerificationEmail(
            string email,
            Action<string> onSuccess,
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();

        var bodyString = "{\"email\":\"" + email + "\"}";
        var formData = new WWWForm();
        formData.AddField("email", email);
        
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("resend-verification-email/"),
            //BodyString = bodyString,
            //ContentType = "application/json",
            FormData = formData,
            DefaultContentType = false
        });

        RestClient
            .Post(request)
            .Then((response) => {
                //Debug.Log($"Response: '{response.Text}' code: {response.StatusCode}");

                if (response.StatusCode == 200 ||
                        response.StatusCode == 201 ||
                        response.StatusCode == 202) {
                    onSuccess(response.Text);   
                } else {
                    onFailure(response.Text);
                }
            })
            .Catch(HandleError(onFailure));
        
        return () => request.Abort();
    }
    
    public Action ChangePassword(
            string oldPassword, 
            string newPassword, 
            Action onSuccess, 
            Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("accounts/change-password/"),
            BodyString = JsonUtility.ToJson(new JivebirdUser.JiveBirdUserPasswordUpdate {
                old_password = oldPassword,
                password = newPassword,
                password_confirm = newPassword
            }),
            ContentType = "application/json"
        });
        
        RestClient
            .Post(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) {
                    return;
                }
                
                Debug.Log("SUCCES: " + response.Text);
                
                onSuccess();
            })
            .Catch(HandleError(onFailure));

        return () => request.Abort();
    }

    private JivebirdUser LoadUserDataFromPersistent(string userId) {
        var dirpath = $"{_PersistentDataPath}/UserData/";
        if (!Directory.Exists(dirpath)) Directory.CreateDirectory(dirpath);
        var path = $"{dirpath}{userId}";
        string readData;
        var content = new StringBuilder();
        
        try {
            var fs = File.Open(path, FileMode.Open);

            using (var read = new StreamReader(fs, true))
                content.Append(read.ReadToEnd());

            fs.Close();
        } catch (Exception ex) {
            Debug.LogWarning("Erorr deserializing data! Returning null");
            return null;
        }
        
        readData = content.ToString();
        if (string.IsNullOrEmpty(readData)) return null;
        
        
        object dObj = null;
        var succes = true;

        try {
            _Serializer
                .TryDeserialize(fsJsonParser.Parse(readData), typeof(JivebirdUser), ref dObj)
                .AssertSuccessWithoutWarnings();
        } catch (Exception ex) {
            Debug.LogWarning("Erorr deserializing data! Returning null");
            succes = false;
        }

        if (!succes) return null;
        
        return (JivebirdUser) dObj;
    }

    private void SaveUserDataToPersistent(JivebirdUser userData = null) {
        if (userData == null) {
            if (!IsUserLoggedIn()) {
                Debug.LogWarning("Could not save, user not logged in!");
                return;
            }
            userData = _LoggedInUser;
        }

        var userId = userData.ProfileData.Email;
        var dirpath = $"{_PersistentDataPath}/UserData/";
        if (!Directory.Exists(dirpath)) Directory.CreateDirectory(dirpath);
        var path = $"{dirpath}{userId}";
        
        fsData data;

        _Serializer
            .TrySerialize(typeof(JivebirdUser), userData, out data)
            .AssertSuccessWithoutWarnings();
        
        var stream = new StreamWriter(path);
        fsJsonPrinter.PrettyJson(data, stream);
        stream.Close();
    }

    public void RememberUsedContact(RecipientModel contact) {
        if (!IsUserLoggedIn()) {
            Debug.LogWarning("User must be logged in to register used contact");
            return;
        }

        _LoggedInUser.RecentlyUsedContacts.RemoveAll((x) => x.Equals(contact));
        
        _LoggedInUser.RecentlyUsedContacts.Add(contact);

        SaveUserDataToPersistent();
    }
    #endregion
    #endregion

    #region Workers
    private fsSerializer _Serializer = new fsSerializer();

  

    private void GetPhotoImage_Worker(
            string endpointId,
            string cardId,
            String timestamp,
            Action<ImageResult> onSuccess,
            Action<string> onFailure) {
        Debug.Log(GetEndpoint(endpointId + cardId));
        PlayerPrefs.SetString("cardurl", GetEndpoint(endpointId + cardId));
      
        GetImage_Worker(
            GetEndpoint(endpointId + cardId),
            
            BuildConfig
                .Instance
                .PlaceholderImageDownload,
            timestamp,
            onSuccess,
            onFailure) ;
    }

    private void GetImage_Worker(
            string url,
            Sprite placeholder,
            String timestamp,
            Action<ImageResult> onSuccess,
            Action<string> onFailure) {
    

        
        void AcceptTexture(Texture2D tex) {
            
            // seems like an error image...
            if (tex.width < 10) {
                onFailure("Missing image! Skipping...");
                return;




            }

          



        
          

            var sprite = Sprite.Create(
                (Texture2D)tex, 
                new Rect(0, 0, tex.width, tex.height), 
                Vector2.one * 0.5f);

            
            

            onSuccess(new ImageResult() {
                Sprite = sprite,
                MainColor = ((Texture2D) tex).GetPixel(5, 5)
            }); 
        };
        
        // setting placeholder
        onSuccess(
            new ImageResult() {
                Sprite = placeholder,
                MainColor = placeholder.texture.isReadable ? 
                    placeholder.texture.GetPixel(5, 5) : 
                    Color.white
            });
        
        foreach (var cache in BuildConfig.Instance.CachedImages) {
            if (url.Contains(cache.KeyID)){


                Debug.Log("caching");


                AcceptTexture(cache.Image);
                return;
            }
        }
       
        _CachedTextures
            .Get(
                new CacheResource() {
                    ID = url,
                    Timestamp = timestamp
                },
                AcceptTexture,
                onFailure);


       
    }

    public T LoadFromPersistent<T>(string path) where T : class {
        var fullPath = Path.Combine(_PersistentDataPath, $"{path}.json");
        
        if (!File.Exists(fullPath)) {
            return null;
        }        
        
        var fs = File.Open(fullPath, FileMode.Open);
        var content = new StringBuilder();

        using (var read = new StreamReader(fs, true)) 
            content.Append(read.ReadToEnd());        
        
        fs.Close();

        var data = fsJsonParser.Parse(content.ToString());
        object deserialisedObject = null;

        _Serializer
            .TryDeserialize(data, typeof(T), ref deserialisedObject)
            .AssertSuccessWithoutWarnings();

        return (T)deserialisedObject;
    }

    public void SaveToPersistent<T>(string path, T obj) where T : class {
        var fullPath = Path.Combine(_PersistentDataPath, $"{path}.json");
        var file = File.Create(fullPath);        

        fsData data;
        var stream = new StreamWriter(file);

        _Serializer
            .TrySerialize(typeof(T), obj, out data)
            .AssertSuccessWithoutWarnings();
        fsJsonPrinter.PrettyJson(data, stream);
        stream.Close();

        file.Close();
    }

    private void GetAudioClip(
            string fileUrl, 
            Action<AudioClip> onSuccess, 
            Action<string> onFailure) {
        var request = RequestDecorator(new RequestHelper {
            Uri = fileUrl,
            DownloadHandler = new DownloadHandlerAudioClip(fileUrl, AudioType.MPEG)
        });
        
        // don't timeout texture download
        request.Timeout = null;
        
        RestClient
            .Get(request)
            .Then(res => {
                if (HandleResponseError(res, onFailure)) {
                    return;
                }
                
                var audioClip = ((DownloadHandlerAudioClip)res.Request.downloadHandler).audioClip;
                onSuccess(audioClip);
            })
            .Catch(err => {
                onFailure(err.Message);
            });
    }
    
    private void GetTexture2D(
            string fileUrl,
            Action<Texture2D> onSuccess,
            Action<string> onFailure) {
        var request = RequestDecorator(new RequestHelper {
            Uri = fileUrl,
            DownloadHandler = new DownloadHandlerTexture()
        });

        // don't timeout texture download
        request.Timeout = 30;
        //request.ChunkedTransfer = false;
        request.Retries = 0;
        //request.UseHttpContinue = false;
        request.EnableDebug = false;
        request.DefaultContentType = false;
        request.ParseResponseBody = false;

        RestClient
            .Get(request)
            .Then(res => {
                if (HandleResponseError(res, onFailure)) {
                    return;
                }

                var handler = ((DownloadHandlerTexture) res.Request.downloadHandler);
                var texture = handler.texture;

                onSuccess(texture);
            })
            .Catch(err => {
                var reqErr = err as RequestException;
                
                if (reqErr != null) {
                    Debug.LogWarning($"Texture download error resp: {reqErr.Response} Body: {request.BodyRaw}");   
                }
                else {
                    Debug.LogWarning($"Textire download error: {reqErr.Response} is not RequestExcepton!");
                }

                onFailure(err.Message);
            });
    }

    private void SaveTexture2D(
            string id,
            CacheService<Texture2D>.CachedFile cachedFile) {
        id = PreparePath(id);
        
        var filePath = Path.Combine(_PersistentDataPath, id);

        File.WriteAllBytes (filePath, cachedFile.File.EncodeToJPG());

        PlayerPrefs.SetString(
            filePath, 
            cachedFile.Timestamp);
        PlayerPrefs.Save();
    }

    private CacheService<Texture2D>.CachedFile? LoadTexture2D(string id, bool loadOnlyTimestamp = false) {
        id = PreparePath(id);
        
        var filePath = Path.Combine(_PersistentDataPath, id);

        if (!File.Exists(filePath)) {
            return null;
        }
        
        #region Load image data
        Texture2D tex = null;

        if (!loadOnlyTimestamp) {
            var bytes = File.ReadAllBytes(filePath);
            tex = new Texture2D(1, 1);
            tex.LoadImage(bytes);   
        }
        #endregion

        #region Load update data
        var updateDateString = PlayerPrefs.GetString(filePath);
        #endregion

        var result = new CacheService<Texture2D>.CachedFile() {
            File = tex,
            Timestamp = updateDateString
        };
        
        return result;
    }

    private long GetTextureSize(Texture2D tex) {
        if (tex == null) return 0;
        return tex.width * tex.height;
    }

    private string PreparePath(string path) {
        var idSplit = path.Split('/');
        path = String.Join("_", idSplit.Skip(Math.Max(0, idSplit.Length - 3)));
        return $"{path}.png";
    }
    
    private void DisplayNoInternetPopup(Action<Action> retry) {
       
    }
    #endregion

    private Action<Exception> HandleError(Action<string> onFailure) {
        return error => {
            var reqErr = error as RequestException;

            if (error == null) {
                onFailure("NULL error");
                return;
            }
            
            Debug.Log($"Error: {error} - {error.Message}");

            if (error.ToString().Contains("UnityEngine")) {
                Crashlytics.Log($"ODP UnityEngine error: {error} - {error.Message}");
                Debug.LogWarning($"Don't present unity errors to the user: {error} - {error.Message}");
                
                onFailure(null);
                return;
            }

            if (error.ToString().Contains("NullReference")) {
                Crashlytics.Log($"ODP NullReference error: {error} - {error.Message}");
                Debug.LogWarning("Don't present cryptic errors to the user'");
                
                onFailure(null);
                return;
            }

            // but since we add IgnoreHttpException it'll be only no internet errors
            if (reqErr != null) {
                Crashlytics.Log($"ODP RequestException: {reqErr.Response}");

                onFailure(reqErr.Response);
            }
            else {
                Crashlytics.Log($"ODP error: {error.Message}");
                
                onFailure(error.Message);   
            }
        };
    }

    private RequestHelper RequestDecorator(RequestHelper helper) {
        helper.Retries = BuildConfig.Instance.NumberOfRetries;
        helper.ChunkedTransfer = false;
        helper.IgnoreHttpException = true;
        
        if(BuildConfig.Instance.RequestTimeout > 0)
            helper.Timeout = BuildConfig.Instance.RequestTimeout;
        
        helper.RetryCallback = (err, retries) => {
            Debug.Log("Retry error : " + err + " try(" + retries + ")" + " errValue: "+err.Response+" "+err.Message);
        };

        if (IsUserLoggedIn()) {
            helper.Headers.Add("Authorization", $"Token {GetLoggedInUser().Token}");
        }

        helper.EnableDebug = BuildConfig.Instance.RequestDebug;
        helper.CertificateHandler = _CustomCertHandler;
        
        return helper;
    }

    private bool HandleResponseError(ResponseHelper res, Action<string> onFailure) {
        // all these codes are valid codes
        if (res.StatusCode == 200 ||
            res.StatusCode == 201 ||
            res.StatusCode == 202)
            return false;
        
        TinyMessengerHub
            .Instance
            .Publish(Msg
                .LogEventWithParam
                .Get("Internet error", 
                    $"{res.StatusCode}", 
                    $"{res.Error}: {res.Text}"));
        
        var resultText = res.Text;


        if (Json.Deserialize(res.Text) is Dictionary<string, object> dict) {
            resultText = "";
                    
            foreach (var key in dict.Keys){
                if (!(dict[key] is List<object> stringList)) continue;
                
                stringList.ForEach(x => resultText += $"{x} ");
            }
        }
    
        onFailure(resultText);
        return true;
    }

    public String IsWaitingForPaymentConfirmation() {
        return PlayerPrefs.HasKey(PAYMENT_CONF) ? 
            PlayerPrefs.GetString(PAYMENT_CONF) : 
            null;
    }

    public void SetIsWaitingForPaymentConfirmation(string stripeSecret) {
        if (string.IsNullOrEmpty(stripeSecret))
            PlayerPrefs.DeleteKey(PAYMENT_CONF);
        else
            PlayerPrefs.SetString(PAYMENT_CONF, stripeSecret);

        PlayerPrefs.Save();
        
        Debug.Log($"Is waiting for conf: {IsWaitingForPaymentConfirmation() != null}");
    }

    public void GetFAQ(Action<string> onSuccess, Action<string> onFailure) {
        UnityWebRequest.ClearCookieCache();
        
        var request = RequestDecorator(new RequestHelper {
            Uri = GetEndpoint("faqs/")
        });

        RestClient
            .Get(request)
            .Then((response) => {
                if (HandleResponseError(response, onFailure)) return;

                var data = JsonUtility.FromJson<FAQModel>($"{{ \"List\": {response.Text} }}");
                
                onSuccess(string.Join(
                    "\n\n", 
                    data.List.Select(x => $"<color=#412D6A><b>{x.question}</b></color>\n\n{x.answer}")));
            })
            .Catch(HandleError(onFailure));
    }
}
