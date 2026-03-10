using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextC : MonoBehaviour
{
    public cantalkObj[] cantalkObj;
    /*----------------------------------
    0:おついべ/bunny/壊れたロボット
    1:モブ1
    2:モブ2
    3:その辺の人
    4:石炭 /長老
    -----------------------------------*/

    EventManage.EventFlag eflag;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void Otsukai_Text()
    {

        eflag = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;


        if (eflag.eventflag1[5])
        {
            //イベント完全終了

            if (cantalkObj[0] != null)
            {
                cantalkObj[0].textnumber = 19;
                cantalkObj[0].textlength = 2;
            }

        }
        else if (eflag.eventflag1[4]) 
        {
            //後は依頼主に話すだけ！
            GameObject.Find("Guide").GetComponent<GuideText>().ChangeText(GuideText.GuideState.ReportTama);
            if (cantalkObj[0]!=null)
            {
                cantalkObj[0].textnumber = 15;
                cantalkObj[0].textlength = 4;

            }


        }
        else 
        {
            if (eflag.eventflag1[0])
            {


                //おつかいイベント開始直後
                if (cantalkObj[0] != null)
                {
                    cantalkObj[0].textnumber = 21;
                    cantalkObj[0].textlength = 1;
                }
                if (cantalkObj[1] != null)
                {
                    cantalkObj[1].textnumber = 70;
                    cantalkObj[1].textlength = 2;
                }
                if (cantalkObj[2] != null)
                {
                    cantalkObj[2].textnumber = 72;
                    cantalkObj[2].textlength = 2;
                }
                if (cantalkObj[3] != null)
                {
                    cantalkObj[3].textnumber = 75;
                    cantalkObj[3].textlength = 1;
                }



            }
            if (eflag.eventflag1[3] && cantalkObj[3]!=null) {
                //3人目にはすでに話した。
                cantalkObj[3].textnumber = 4;
                cantalkObj[3].textlength = 1;
            }
            if (eflag.eventflag1[2] && cantalkObj[2]!=null)
            {
                //2人目にはすでに話した。
                cantalkObj[2].textnumber = 7;
                cantalkObj[2].textlength = 1;
            }
            if (eflag.eventflag1[1] && cantalkObj[1] != null)
            {
                //1人目にはすでに話した。
                cantalkObj[1].textnumber = 70;
                cantalkObj[1].textlength = 1;

            }
            if (eflag.eventflag1[2] && eflag.eventflag1[3] && eflag.eventflag1[1])
            {
                eflag.eventflag1[4] = true;
                Otsukai_Text();
            }

        }

    }
    public void Sekitann()
    {
        eflag = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;
        if ((eflag.eventflag1[12] || eflag.eventflag1[13]) && cantalkObj[4] != null)//石炭獲得後
        {
            cantalkObj[4].textnumber = 81;
            cantalkObj[4].textlength = 1;

        }
    }
    public void Tyourou()
    {
        eflag = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;
        if ((eflag.eventflag1[16]&& cantalkObj[4] != null))//石炭イベント終了後
        {
            cantalkObj[4].textnumber = 245;
            cantalkObj[4].textlength = 1;
        }
        else if (eflag.eventflag1[11] && cantalkObj[4] != null)
        {
            cantalkObj[4].textnumber = 236;
            cantalkObj[4].textlength = 3;
        }

    }
    public void Tika9()//本来は箱明けイベントが関わってくるが、いったんなしで
    {
        eflag = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;
        if (eflag.eventflag1[27])
        {
            cantalkObj[0].textnumber = 435;
            cantalkObj[0].textlength = 1;
        }
        else if(eflag.eventflag1[25]&& !eflag.eventflag1[26]&& eflag.eventflag1[21])
        {
            cantalkObj[0].textnumber = 420;
            cantalkObj[0].textlength = 2;
        }

    }
    public void Robot_Text()
    {
        eflag = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;
        if (eflag.eventflag1[30] || eflag.eventflag1[31] )//壊れたロボットとの会話？後
        {
            cantalkObj[0].textnumber = 152;
            cantalkObj[0].textlength = 1;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
