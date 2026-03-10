using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//このスクリプトでは、イベントの呼び出しだけやる
//イベントは、EventManagerで管理
public class EventT : MonoBehaviour
{
    GameObject player;
    GameObject EventManager;

    public int eventnumber;
    public string explain;
    EventManage e;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        EventManager = GameObject.Find("EventManager");
        e = EventManager.GetComponent<EventManage>();
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
           e.Event1(eventnumber); 
        }

        
    }
}
