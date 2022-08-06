
using System;
using UnityEngine;

public class AppSettings : Singleton<AppSettings> {

    public string KeepThisUserLogged {
        get => PlayerPrefs.GetString("logged_in_player");
        set {
            PlayerPrefs.SetString("logged_in_player", value);
            SaveData();
        }
    }
    
    public string KeepThisUserLoggedPassword {
        get => PlayerPrefs.GetString("logged_in_player_password");
        set {
            PlayerPrefs.SetString("logged_in_player_password", value);
            SaveData();
        }
    }

    private void SaveData() {
        PlayerPrefs.Save();
    }
}
