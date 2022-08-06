using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class GiftVendor
{
    public string name;

    public string vendorCode;

    public string vendorLogo;

    public float[] values;

    public string[] categories;

    public string terms;

    public string updated_at;

    public string Timestamp => $"{updated_at}";



    [Serializable]
    public class GiftWrapper
    {
        public List<GiftVendor> GiftList;
    }
}