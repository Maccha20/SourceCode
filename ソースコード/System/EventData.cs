using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


[CreateAssetMenu(menuName = "Game/Event")]
public class EventData : ScriptableObject
{
    public int id;

    public string placeName;
    public string sceneName;
    public Vector3 position;
    public float rotation_y;

    public bool placeN;
    public int length;


}

