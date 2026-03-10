using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneMoveT : MonoBehaviour
{
    GameObject player;
    private EventExecutor executor;
    [SerializeField]
    private EventData data;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        executor = GameObject.Find("EventManager").GetComponent<EventExecutor>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            executor.ExecuteSceneChange(data);
        }



    }
    public EventData ReturnData()
    {
        return data;
    }
}
