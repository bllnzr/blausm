using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;


public class upload : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Upload());
    }
    IEnumerator Upload()
    {
        List<IMultipartFormSection> formData = new List<IMultipartFormSection>();
        formData.Add(new MultipartFormDataSection("device_id", "test@test"));
        formData.Add(new MultipartFormDataSection("first_name", "test@test"));
        formData.Add(new MultipartFormDataSection("last_name", "test@test"));
        formData.Add(new MultipartFormDataSection("email", "test@test"));
        formData.Add(new MultipartFormDataSection("mobile", "98987575"));

        Debug.Log("Starting_Upload");

        using (UnityWebRequest www = UnityWebRequest.Post("https://cgbalv7l6h.execute-api.eu-west-2.amazonaws.com/dev/user-accounts/create-guest-user", formData))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log("Form upload complete!");
            }
        }
    }
}
