using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class rotation_icon : MonoBehaviour
{
    //会話相手を示す黄色いアイコンを回転

    float rotation_speed = 40;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, rotation_speed * Time.deltaTime);
    }
}
