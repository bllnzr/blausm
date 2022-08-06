
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class JivebirdUser
{
    /*
     * Request we send when registering new user
     */
    [Serializable]
    public class NewUserCreationDataObject
    {
        public string username;

        public string first_name;

        public string last_name;

        public string email;

        public string password;

        public string password_confirm;
    }

    public class NewGuestUserCreationDataObject
    {


        public string first_name;

        public string last_name;

        public string email;

        public string password;

        public string device_id;
    }

    public class TokendataObject
    {


        public string registration_id;

        public string device_id;

        public string cloud_message_type;

        public string name;

        public string user_id;

        public string device_type;

    }
    public class GuestObject
    {

        public string first_name;

        public string last_name;

        public string email;

        public string mobile;

        public string device_id;
    }
    /*
     * Response we got when logging user in
     */
    [Serializable]
    public class LoginDetailResponse
    {
        public string detail;

        public string token;
    }

    public class GuestResponse
    {
        public int status_code;

        public string message;

        public string token;
    }

    /*
     * Server response with user data
     */
    [Serializable]
    public class JiveBirdOnlineUserProfileData
    {
        public string username;

        public string first_name;

        public string last_name;

        public string email;

        public int credits;
    }

    /*
     * Request to change password
     */
    [Serializable]
    public class JiveBirdUserPasswordUpdate
    {
        public string old_password;

        public string password;

        public string password_confirm;
    }

    /*
     * Internal app representation of user profile data
     */
    [Serializable]

    public class JiveBirdGuestUserProfileData
    {
        public string first_name;

        public string last_name;

        public string email;

        public string password;

        public string device_id;

        public WWWForm GetPostForm()
        {
            var form = new WWWForm();


            form.AddField("first_name", first_name);
            form.AddField("last_name", last_name);
            form.AddField("email", email);
            form.AddField("password", password);
            form.AddField("device_id", device_id);

            return form;
        }

        public NewGuestUserCreationDataObject GetDataObject()
        {
            return new NewGuestUserCreationDataObject()
            {
                email = email,

                first_name = first_name,
                last_name = last_name,
                password = password,
                device_id = device_id
            };
        }
    }

    [Serializable]
    public class TokenRegisterationData
    {

        public TokendataObject GetDataObject(string registration_id,

      string device_id,

         string cloud_message_type,

         string name,

        string user_id,

        string device_type)
        {
            return new TokendataObject()
            {
                registration_id = registration_id,

                device_id = device_id,

                cloud_message_type = cloud_message_type,

                name = name,

                user_id = user_id

                ,
                device_type = device_type
            };
        }
    }
    public class JiveBirdUserProfileData
    {
        public string Name;

        public string Surname;

        public string Email;

        public string Password;

        public WWWForm GetPostForm()
        {
            var form = new WWWForm();

            form.AddField("username", Email);
            form.AddField("first_name", Name);
            form.AddField("last_name", Surname);
            form.AddField("email", Email);
            form.AddField("password", Password);
            form.AddField("password_confirm", Password);

            return form;
        }

        public NewUserCreationDataObject GetDataObject()
        {
            return new NewUserCreationDataObject()
            {
                email = Email,
                username = Email,
                first_name = Name,
                last_name = Surname,
                password = Password,
                password_confirm = Password
            };
        }
    }
    public class Guest
    {
        public string first_name;

        public string last_name;

        public string email;

        public string mobile;

        public string device_id;


        public GuestObject GetDataObject(string email,
           string mobile,
           string device_id,
           string first_name,
           string last_name)
        {
            return new GuestObject()
            {
                email = email,
                first_name = first_name,
                last_name = last_name,
                device_id = device_id,
                mobile = mobile,

            };
        }
    }
    /*
         * Response we got when stripe payment is initiated
         */
    [Serializable]
    public class StripeSecretResponse
    {
        public string client_secret;
        public string access_code;
    }

    public class StripeChecktResponse
    {
        public string remittance_status;
        public string access_code;
    }

    public string Token;

    public JiveBirdUserProfileData ProfileData;

    public List<RecipientModel> RecentlyUsedContacts = new List<RecipientModel>();

    public static JivebirdUser GetNewRecord(
            string name,
            string surname,
            string email,
            string password)
    {
        return new JivebirdUser()
        {
            ProfileData = new JiveBirdUserProfileData()
            {
                Name = name,
                Surname = surname,
                Email = email,
                Password = password
            },
            RecentlyUsedContacts = new List<RecipientModel>()
        };
    }
}
