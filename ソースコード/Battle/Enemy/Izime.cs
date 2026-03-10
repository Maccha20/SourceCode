using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Izime : EnemyStatus
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        GetComponent<Animator>().speed = 0.01f;
    }

    // Update is called once per frame
    void Update()
    {

    }
   
}

