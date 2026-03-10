using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStatusData", menuName = "Status/Data")]
public class StatusData : ScriptableObject
{
    [System.Serializable]
    public struct FriendStatus
    {
        public int level;
        public int maxHP, maxMP, HP, MP;
        public int power, magic, speed, protect, nextexp;

        public string[] mahou;
    }

    public List<FriendStatus> levels = new List<FriendStatus>();
}