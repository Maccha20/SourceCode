using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static StatusData;


public class PlayerStatusBase : MonoBehaviour
{

    StatusData dataAsset; 

    public StatusData.FriendStatus[] StatusOfLevel;

    void Awake()
    {
        dataAsset = Resources.Load<StatusData>("Status/Player");
        StatusOfLevel = dataAsset.levels.ToArray();
    }
}
