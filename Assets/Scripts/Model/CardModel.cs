using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class CardModel
{
    public int id;

    public int[] categories;

    public int popularity;



    public string updated_at;



    [Serializable]
    public class CardCategory
    {
        public int id;

        public string name;

        public int popularity;

        public List<CardModel> Cards;
    }
}