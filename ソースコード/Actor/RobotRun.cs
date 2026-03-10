using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class RobotRun : MonoBehaviour
{
    // Start is called before the first frame update
    talkPlayer talkPlayer;
    Vector3[] goal;
    int phase = 0;
    [SerializeField]
    float speed;
    void Start()
    {
        talkPlayer=GameObject.FindWithTag("Player").GetComponent<talkPlayer>();
        goal = new Vector3[4];
        goal[0] = new Vector3(70.25f, -0.32f, 102);
        goal[1] = new Vector3(80, -0.32f, 102);
        goal[2] = new Vector3(80, -0.32f, 94);
        goal[3] = new Vector3(70, -0.32f, 94);
    }

    // Update is called once per frame
    void Update()
    {
        if (!talkPlayer.IsTalking)
        {
            Vector3 targetPos = goal[phase];
            if(Vector3.Distance(transform.position, targetPos) > 0.1)
            {
                transform.position = Vector3.MoveTowards(
                   transform.position,
                   targetPos,
                   speed * Time.deltaTime
               );
                transform.LookAt(targetPos);
            }
            else
            {
                if (phase == 3) phase = 0;
                else phase++;
            }

        }
    }
}
