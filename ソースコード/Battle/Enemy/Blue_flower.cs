using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blue_flower : EnemyStatus
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        PlayerPrefs.SetInt("monster2", 1);
    }

 
}

