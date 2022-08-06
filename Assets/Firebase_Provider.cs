using System;

using UnityEngine;

using Firebase.Auth;
using UnityEngine.Networking;
using System.Collections;
using Firebase.Firestore;
using Firebase.Extensions;
using Firebase.Storage;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

public class Firebase_Provider : MonoBehaviour
{


   public FirebaseAuth auth = FirebaseAuth.DefaultInstance;
   FirebaseFirestore db = FirebaseFirestore.DefaultInstance;
    FirebaseStorage storage = FirebaseStorage.DefaultInstance;

    StorageReference storageRef; 
    
    void Start()
    {
        InitializeFirebase();

        StartCoroutine(GetAccessToken());

       // makedefaulttheme(true);// uncomment to add theme slot in firebase
    }

    void InitializeFirebase()
    {
      auth = FirebaseAuth.GetAuth(Firebase.FirebaseApp.DefaultInstance);
        db = FirebaseFirestore.GetInstance(Firebase.FirebaseApp.DefaultInstance);
        storage = FirebaseStorage.DefaultInstance;
        storageRef = storage.GetReferenceFromUrl("gs://blossom-bubble-co.appspot.com");
    }

    [System.Serializable]
    public class GoogleData
    {
        public string access_token;
        public string token_type;
        public int expires_in;
        public string refresh_token;
    }


    public void upoad_resourceedata(string namee , string details, float rating , float lat, float lon, string image_url , Action success, Action<string> error)
    {

      

        Debug.Log("Uploadig resources data");


        Dictionary<string, string> resourcess = new Dictionary<string, string>();

        resourcess.Add("latitude", lat.ToString());
        resourcess.Add("longitude", lon.ToString());
        resourcess.Add("name", namee);
        resourcess.Add("details", details);
        resourcess.Add("rating", rating.ToString());
        resourcess.Add("ImageLink", image_url);

        

        DocumentReference docRef = db.Collection("Resources_Data").Document(auth.CurrentUser.UserId.ToString());

        docRef.SetAsync(resourcess).ContinueWithOnMainThread(task => {
            success();
        });

    }

    public void get_resourcesdata(Action<Dictionary<string, Dictionary<string, object>>> onSuccess)
    {

        Debug.Log("getting resources");

        db = FirebaseFirestore.GetInstance(Firebase.FirebaseApp.DefaultInstance);
        CollectionReference usersRef = db.Collection("Resources_Data");
        usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            Debug.Log("got locations " + task.Result.Count);

            Dictionary<string, Dictionary<string, object>> resourcesDictionary = new Dictionary<string, Dictionary<string, object>>();

            foreach (var document in task.Result)
            {
                var dict = document.ToDictionary();
                Debug.Log(document.Id);
                resourcesDictionary.Add(document.Id, dict);
                Debug.Log(resourcesDictionary.Count);



            }

            onSuccess(resourcesDictionary);
        });

    }
    public void upoad_location(float lat , float lon, Action success, Action<string> error)
    {
#if UNITY_EDITOR
       

        Debug.Log("Uploadig user data");
        Dictionary<string, float> location = new Dictionary<string, float>();

        location.Add("latitude", lat);
        location.Add("longitude", lon);

        DocumentReference docRef = db.Collection("User_Location").Document("editor_test");

        docRef.SetAsync(location).ContinueWithOnMainThread(task => {
            success();
        });

#else
        if (!islogeedin())
        {
            error("not loggedin");
            return;
        }

        Debug.Log("Uploadig user data");
        Dictionary<string, float> location = new Dictionary<string, float>();

        location.Add("latitude", lat);
        location.Add("longitude", lon);

        DocumentReference docRef = db.Collection("User_Location").Document(auth.CurrentUser.UserId.ToString());

        docRef.SetAsync(location).ContinueWithOnMainThread(task => {
            success();
        });
#endif
    }



    public void getlocations(Action<Dictionary<string, Dictionary<string, object>>> onSuccess)
    {
        Debug.Log("getting locations");
        db = FirebaseFirestore.GetInstance(Firebase.FirebaseApp.DefaultInstance);
        CollectionReference usersRef = db.Collection("User_Location");
        usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            Debug.Log("got locations " + task.Result.Count);

            Dictionary<string, Dictionary<string, object>> locationDictionary = new Dictionary<string, Dictionary<string, object>>();

            foreach (var document in task.Result)
            {
                var dict = document.ToDictionary();
                Debug.Log(document.Id);
                locationDictionary.Add(document.Id, dict);
                Debug.Log(locationDictionary.Count);



            }

            onSuccess(locationDictionary);
        });

    }



    public void upload_user_images_vids( string filepath , Action<string> onSuccess, Action<string> onFaliure)
    {

#if UNITY_EDITOR
        string filename = "2f890sdd_userid" + DateTime.Now.ToLongTimeString();
#else
  if (!islogeedin())
        {
            onFaliure("not loggedin");
            return;
        }
        string filename = auth.CurrentUser.UserId.ToString() + DateTime.Now.ToLongTimeString();
#endif



        StreamReader stream = new StreamReader(filepath);

        
        StorageReference riversRef = storageRef.Child("images&vids/" + auth.CurrentUser.UserId.ToString() + "/" + filename);


        // Upload the file to the path "images/rivers.jpg"
        riversRef.PutStreamAsync(stream.BaseStream)
            .ContinueWith((Task<StorageMetadata> task) => {
                if (task.IsFaulted || task.IsCanceled)
                {

                    Debug.Log(task.Exception.ToString());
                    onFaliure(task.Exception.ToString());

                }

                else
                {
            // Metadata contains file metadata such as size, content-type, and download URL.
            StorageMetadata metadata = task.Result;
                    string md5Hash = metadata.Md5Hash;
                    Debug.Log("Finished uploading...");
                    Debug.Log("md5 hash = " + md5Hash);
                    onSuccess(filename);
                }
            });
    }

    public void upload_user_selfie(string filepath, Action<string> onSuccess, Action<string> onFaliure)
    {


#if UNITY_EDITOR
        string filename = "2f890sdd_userid" + "_selfie";
        string uid = "2f890sdd_userid";
#else
  if (!islogeedin())
        {
            onFaliure("not loggedin");
            return;
        }
        string filename = auth.CurrentUser.UserId.ToString() + "_selfie";
        string uid = auth.CurrentUser.UserId.ToString() ;
#endif

        StreamReader stream = new StreamReader(filepath);

        
        StorageReference riversRef = storageRef.Child("selfie/" + uid + "/" + filename);


        // Upload the file to the path "images/rivers.jpg"
        riversRef.PutStreamAsync(stream.BaseStream)
            .ContinueWith((Task<StorageMetadata> task) => {
                if (task.IsFaulted || task.IsCanceled)
                {

                    Debug.Log(task.Exception.ToString());
                    onFaliure(task.Exception.ToString());

                }

                else
                {
                    // Metadata contains file metadata such as size, content-type, and download URL.
                    StorageMetadata metadata = task.Result;
                    string md5Hash = metadata.Md5Hash;
                    Debug.Log("Finished uploading...");
                    Debug.Log("md5 hash = " + md5Hash);
                    onSuccess(filename);
                }
            });
    }

    public void upload_resource_image(string resource_name ,string filepath, Action onSuccess, Action<string> onFaliure)
    {


 

        StreamReader stream = new StreamReader(filepath);


        StorageReference riversRef = storageRef.Child("resource_images/" + resource_name);


        // Upload the file to the path "images/rivers.jpg"
        riversRef.PutStreamAsync(stream.BaseStream)
            .ContinueWith((Task<StorageMetadata> task) => {
                if (task.IsFaulted || task.IsCanceled)
                {

                    Debug.Log(task.Exception.ToString());
                    onFaliure(task.Exception.ToString());

                }

                else
                {
                    // Metadata contains file metadata such as size, content-type, and download URL.
                    StorageMetadata metadata = task.Result;
                    string md5Hash = metadata.Md5Hash;
                    Debug.Log("Finished uploading...");
                    Debug.Log("md5 hash = " + md5Hash);
                    onSuccess();
                }
            });
    }

    public void get_userselfie(string u_id, Action<string> onSuccess, Action<string> onFaliure)
    {
        string localUrl = Application.persistentDataPath+"/selfie.jpg" ;


        string filename = u_id + "_selfie";





        StorageReference Ref = storageRef.Child("selfie/" + u_id + "/" + filename);

        // Download to the local filesystem
        Ref.GetFileAsync(localUrl).ContinueWithOnMainThread(task => {
            if (!task.IsFaulted && !task.IsCanceled)
            {
                onSuccess(localUrl);
            }
            else
            {
                onFaliure(task.Exception.Message);
            }
        });
    }
    public bool islogeedin()
    {
       // return true;
        Debug.Log(auth.CurrentUser);
        if (auth.CurrentUser!=null)
        {
           // MobileUtils.ShowNativeNotification("Login info", "Userid " + auth.CurrentUser.UserId, "Ok");
            Debug.Log("Userid " + auth.CurrentUser.UserId);
            return true;
        }
        else
        {
          //  MobileUtils.ShowNativeNotification("Login info", "Not logged in" , "Ok");
            return false;
        }
    }
    IEnumerator GetAccessToken()
    {
        WWWForm form = new WWWForm();
        form.AddField("client_id", "323769521871-l5tmrec7rv7qdgmb8b2vmk8t8h41u53r.apps.googleusercontent.com");
        form.AddField("client_secret", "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");
        form.AddField("grant_type", "authorization_code");
        form.AddField("code", "") ;

        UnityWebRequest www = UnityWebRequest.Post("https://oauth2.googleapis.com/token", form);
        yield return www.SendWebRequest();

        Debug.Log("getting token");
        if (www.result == UnityWebRequest.Result.Success)
        {
               GoogleData googleData = JsonUtility.FromJson<GoogleData>(www.downloadHandler.text);
            Debug.Log(googleData.access_token);
        }
        else
        {

            //Access token response
            Debug.Log("Error getting token -" + www.result);

        }
    }



   
    public void getthemes( bool isdarkmode , Action<Dictionary<string, Dictionary<string, object>>> onSuccess)
    {
        Debug.Log("getting themes");
        db = FirebaseFirestore.GetInstance(Firebase.FirebaseApp.DefaultInstance);
        string path = "Themes";
        if (isdarkmode) path = "Dark_Themes";
        CollectionReference usersRef = db.Collection(path);
        usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            Debug.Log("got themes " + task.Result.Count);

            Dictionary<string, Dictionary<string, object>> themesDictionary = new Dictionary<string, Dictionary<string, object>>();

            foreach (var document in task.Result)
            {
                var dict = document.ToDictionary();
                Debug.Log(document.Id);
                themesDictionary.Add( document.Id , dict);
                Debug.Log(themesDictionary.Count);


               
            }

            onSuccess(themesDictionary);
        });
      
    }

    public void upload_userprofile_nuroparent(Dictionary<string,object> data , Action success , Action<string> error)
    {
#if UNITY_EDITOR
        Debug.Log("Uploadig user data");
        foreach (var val in data)
        {
            Debug.Log(val.Value.ToString());
        }
        DocumentReference docRef = db.Collection("User_Profiles").Document("editor_test");

        docRef.SetAsync(data).ContinueWithOnMainThread(task => {
            success();
        });
#else
        if (!islogeedin())
        {
            error("not loggedin");
            return;
        }

        Debug.Log("Uploadig user data");
        foreach(var val in data)
        {
            Debug.Log(val.Value.ToString());
        }
        DocumentReference docRef = db.Collection("User_Profiles").Document(auth.CurrentUser.UserId.ToString());

        docRef.SetAsync(data).ContinueWithOnMainThread(task => {
            success();
        });
#endif

    }

    public void getuserdata( Action<Dictionary<string, object>> success, Action<string> error)
    {
#if UNITY_EDITOR
       

        Debug.Log("getting user data");

        DocumentReference docRef = db.Collection("User_Profiles").Document("editor_test");

        docRef.GetSnapshotAsync().ContinueWith((task) =>
        {
            var snapshot = task.Result;
            if (snapshot.Exists)
            {
                Debug.Log(String.Format("Document data for {0} document:", snapshot.Id));

                success(snapshot.ToDictionary());
            }
            else
            {
                Debug.Log(String.Format("Document {0} does not exist!", snapshot.Id));
                error("User not found");
            }
        });
#else
        if (!islogeedin())
        {
            error("not loggedin");
            return;
        }

        Debug.Log("getting user data");
      
        DocumentReference docRef = db.Collection("User_Profiles").Document(auth.CurrentUser.UserId.ToString());

        docRef.GetSnapshotAsync().ContinueWith((task) =>
        {
            var snapshot = task.Result;
            if (snapshot.Exists)
            {
                Debug.Log(String.Format("Document data for {0} document:", snapshot.Id));

              success(  snapshot.ToDictionary() );
            }
            else
            {
                Debug.Log(String.Format("Document {0} does not exist!", snapshot.Id));
                error("User not found");
            }
        });
#endif

    }

    public void getotheruserdata(string uid,Action<Dictionary<string, object>> success, Action<string> error)
    {
        if (!islogeedin())
        {
            error("not loggedin");
            return;
        }

        Debug.Log("getting user data");

        DocumentReference docRef = db.Collection("User_Profiles").Document(uid);

        docRef.GetSnapshotAsync().ContinueWith((task) =>
        {
            var snapshot = task.Result;
            if (snapshot.Exists)
            {
                Debug.Log(String.Format("Document data for {0} document:", snapshot.Id));

                success(snapshot.ToDictionary());
            }
            else
            {
                Debug.Log(String.Format("Document {0} does not exist!", snapshot.Id));
                error("User not found");
            }
        });

    }

    public void makedefaulttheme(bool make_dark_theme)
    {
        UIData.UIdataParams UIpramas = new UIData.UIdataParams();
        UIData.defaultTheme UIvals = new UIData.defaultTheme();

        string path = "Themes";
        if (make_dark_theme) path = "Dark_Themes";

        DocumentReference docRef = db.Collection(path).Document("1");
        Dictionary<string, object> user = new Dictionary<string, object>() ;

       
        user.Add(UIpramas.Back_Grad_End, UIvals.Back_Grad_End);
        user.Add(UIpramas.Back_Grad_Start, UIvals.Back_Grad_Start);
        user.Add(UIpramas.Button_Color, UIvals.Button_Color);
        user.Add( UIpramas.Button_Text_Color , UIvals.Button_Text_Color );
        user.Add(UIpramas.Textspacing, UIvals.Textspacing);
        user.Add( UIpramas.Text_Color , UIvals.Text_Color );
        

        docRef.SetAsync(user).ContinueWithOnMainThread(task => {
            Debug.Log("Added data to the alovelace document in the users collection.");
        });
    }

    public void SendOTP4login(string phone, Action onverified,
          Action<string> onSuccess,
          Action<string> onFailure)
    {

       
        PhoneAuthProvider provider = PhoneAuthProvider.GetInstance(auth);
        provider.VerifyPhoneNumber(phone, 10000, null  ,
          verificationCompleted: (credential) => {
              onverified();
              Debug.Log("Verified");
          },
          verificationFailed: (error) => {
              onFailure(error);
          },
          codeSent: (id, token) => {
              Debug.Log("Code sent");
              onSuccess(id);
          } , null
    );

    }

    public void createaccount_OTP(string id , string otp ,
          Action<string> onSuccess,
          Action<string> onFailure )
    {
        PhoneAuthProvider provider = PhoneAuthProvider.GetInstance(auth);

        Credential credential = provider.GetCredential(id, otp);
   

        auth.SignInWithCredentialAsync(credential).ContinueWith(task => {
            if (task.IsFaulted)
            {
                Debug.LogError("SignInWithCredentialAsync encountered an error: " +
                               task.Exception);
                onFailure(task.Exception.ToString());
                return;
            }
           

            FirebaseUser newUser = task.Result;
            Debug.Log("User signed in successfully");
            // This should display the phone number.
            Debug.Log("Phone number: " + newUser.PhoneNumber);
            // The phone number providerID is 'phone'.
            Debug.Log("Phone provider ID: " + newUser.ProviderId);
            onSuccess("Your account is created with phone " + newUser.PhoneNumber);
        });
    }
}
