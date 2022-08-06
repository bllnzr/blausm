using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

[Serializable]
public class JivebirdCreationModel
{

    #region Data
    public SongCategoryModel SongCategory;

    public SongModel Song;

    public AudioClip RecordedMessage;

    public bool CardStageDecided;

    public UserCardModel SelectedCardModel;

    public bool GiftStageDecided;

    public GiftVendor GiftModel;

    public int GiftValue;

    public RecipientModel Recipient;

    public bool DeliveryDateSelected;

    public DateTime DeliveryDate;

    public string card_image_url;

    public string card_video_url;
    #endregion

  
}
