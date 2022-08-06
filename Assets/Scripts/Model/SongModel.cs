using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SongModel
{
    public int id;

    public string title;

    public string album;

    public List<int> categories = new List<int>();

    public string file_name;

    public int popularity;

    public AudioClip downloadedSong;
}
