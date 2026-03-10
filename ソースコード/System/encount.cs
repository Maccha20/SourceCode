using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class encount : MonoBehaviour
{
    public int areanumber;
    public int Count;
    EncountManage EN_Manage;
    movePlayer m_p;
    GameObject player;

    float nextActionTime = 0f;
    float cooldown = 0.2f; 
    // Start is called before the first frame update
    void Start()
    {
        EN_Manage=GameObject.Find("EncountManager").GetComponent<EncountManage>();
        m_p = GameObject.FindWithTag("Player").GetComponent<movePlayer>();
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        

    }
    void OnTriggerStay(Collider other)
    {
       
        int p_move = m_p.moving;
        if(p_move == 1&&other.gameObject == player) {
             
            if (Time.time >= nextActionTime)
            {
                EN_Manage.E_pointPlus(areanumber);
                nextActionTime = Time.time + cooldown;
                
            }
        }
        
        

    }
    private void OnTriggerEnter(Collider other)
    {
        EN_Manage.ChangeEncount(Count);
    }
}
