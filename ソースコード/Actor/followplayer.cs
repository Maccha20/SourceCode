using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class followplayer : MonoBehaviour
{
    public GameObject follow;
    int p_moving;
    Vector3 p_position;
    public string move = "stop";

    float speed = 4f;

    float distance ;

    Vector3 offset;
    public bool during_anime = false;

    private Animator animator;
    // Start is called before the first frame update

    private void Awake()
    {
        during_anime = false;
    }
    void Start()
    {
        offset = new Vector3(
        Random.Range(-1f, 1f), // X方向のズレ
        0,// Y方向のズレ
        Random.Range(-1f, 1f)  // Z方向のズレ
        

    );
      
        animator = GetComponent<Animator>();

        InvokeRepeating(nameof(LogPosition), 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        //主人公が、一秒前までいた位置に移動　しかし、主人公が止まっていたら動かない

        distance = Vector3.Distance(transform.position, follow.transform.position);
        if (!during_anime)
        {
    
            if (distance > 2f)
            {
                move = "move";
                animator.SetBool("walk", true);
            }
            if (distance >= 10)
            {
                transform.position = follow.transform.position + offset;
            }
            else if (distance > 5.5f)
            {
                Vector3 dir = (follow.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
                transform.position += dir * speed * 3.5f * Time.deltaTime;
                animator.speed = 2;
            }
            else if (distance > 3.5f)
            {
                Vector3 dir = (follow.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
                transform.position += dir * speed * 2.3f * Time.deltaTime;
                animator.speed = 1.5f;
            }

            else if (distance > 2f)
            {
                Vector3 dir = (follow.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
                transform.position += dir * speed * Time.deltaTime;
                animator.speed = 1;
            }
            else
            {
                if (move != "stop")
                {
                    animator.SetBool("walk", false);
                    //アニメーションを待機アニメーションに切り替え。
                }
            }
        }
        


    }
    public void Run()
    {
        p_moving = 1;
        speed = 10;
    }
    public void Move1()
    {
        p_moving=1;
    }
    public void Move0()
    {
        p_moving = 0;
    }
    void LogPosition()
    {
        p_position=follow.transform.position;
    }
}
