using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class GirlStatusBase : MonoBehaviour
{

    StatusData girlDataAsset;

    public StatusData.FriendStatus[] StatusOfLevel;

    void Awake()
    {
        girlDataAsset = Resources.Load<StatusData>("Status/Girl");
        StatusOfLevel = girlDataAsset.levels.ToArray();
    }  
  
}
