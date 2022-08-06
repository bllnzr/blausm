
using System;
using System.Collections.Generic;
using RSG;
using UnityEngine;

public interface IDataProvider {

    CacheService<Texture2D> Texture2DCache { get; }
    
    void SendOTP4login( string phone,
        Action onSuccess,
        Action<string> onFailure);        

   
}
