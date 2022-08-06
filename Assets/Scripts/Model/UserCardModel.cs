using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class UserCardModel
{
    public string Message;



    // selected card
    public int id;

    public Action<RawImage> CardImageSetter;

    // selfie / photo
    public Action<RawImage> SelfieImageSetter;

    public Texture2D SelfieImage;
}