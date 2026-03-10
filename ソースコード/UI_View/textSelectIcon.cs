using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;

public class textSelectIcon : MonoBehaviour
{
    //ここでは、黄色い選択アイコンを上下に動かします！
    //enterを押したとき、TextDisplayに、flagを返す。
    public string flag = "up";
    GameObject TextDisplay;
    GameObject TextDisplay2;
    GameObject selectW;
    AudioSource sesource;
    AudioClip select;

    // Start is called before the first frame update
    void Start()
    {

        selectW = GameObject.Find("ButtonUP");
        sesource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        select = sesource.GetComponent<SEManager>().se[10];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (flag == "up")
            {
                transform.position = new Vector3(
                transform.position.x,
                transform.position.y - 95f,
                transform.position.z);

                flag = "down";

            }
            else
            {
                transform.position = new Vector3(
                transform.position.x,
                transform.position.y + 95f,
                transform.position.z);

                flag = "up";
            }
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            talkPlayer talkp = GameObject.FindWithTag("Player").GetComponent<talkPlayer>();
            TextDisplay = GameObject.Find("textwindow");
            TextDisplay2 = GameObject.Find("textwindow2");
            sesource.PlayOneShot(select);
            if (talkp.textwindownumber == 1)
            {
                TextDisplay.GetComponent<TextDisplay>().TalkContinue(flag);
            }
            else if(talkp.textwindownumber == 2)
            {

                TextDisplay2.GetComponent<Text2Display>().TalkContinue(flag);
            }
            
            selectW.SetActive(false);
        }
    }
}
