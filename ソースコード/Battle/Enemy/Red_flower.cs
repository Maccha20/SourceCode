using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Red_flower : EnemyStatus
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        PlayerPrefs.SetInt("monster1", 1);
    }

    // Update is called once per frame
    void Update()
    {

    }
  
}

