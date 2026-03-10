using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static ItemButtonLight;

public class CommandButton : MonoBehaviour
{
    public GameObject BattleManage;
    public GameObject B_ItemManager;

    public GameObject commandW;
    public GameObject commandB;
    public GameObject friendW;
    public GameObject text;
    Text t;
    public GameObject ItemW;
    public GameObject MahouW1;
    public GameObject MahouW2;
    public string command=null;
    GameObject[] enemies;

    public GameObject Notes;



    public string ActValue2 { get => actvalue2; set => actvalue2 = value; }
    public GameObject GetFriendW() => friendW;
    public GameObject GetItemW() => ItemW;
    public GameObject GetACTChara() => ACTchara;


    public GameObject AllbuttonD;

    public GameObject ACTchara;
    public string ackvalue;//行動内容ex)attack,Item...
    public string actvalue2;//これは、魔法の種類やアイテムの種類。

    public GameObject[] mahoubutton1;
    public GameObject[] mahoubutton2;

    AudioSource se;
    AudioClip click;

    
    // Start is called before the first frame update
    void Start()
    {
        t=text.GetComponent<Text>();
        enemies = GameObject.FindGameObjectsWithTag("Enemy");

        se=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        click = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[12];
        //このスクリプトから、敵キャラの各行動を決める関数を呼び出す(EnamyState)
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (command == "attack")
            {
                AttackB();
                command = null;
            }
            else if (command == "protect")
            {
                ProtectB();
                command = null;
            }
            else if(command == "item")
            {
                ItemB();
                command= null;
            }
            else if (command == "mahou")
            {
                MahouB();
                command = null;
            }
            if (BattleManage.GetComponent<BattleDataManager>().step != 3)
            {
                se.PlayOneShot(click);
            }

            
        }
        //左クリックで行動選択
    }
    public void AttackB()
    {
        ackvalue = "attack";
        AllbuttonD.GetComponent<ALL_ButtonDark>().AllbuttonDark();
        actvalue2 = null;
        //行動中のキャラが誰か取得。
        ACTchara =BattleManage.GetComponent<BattleDataManager>().nowSelectActPlayer;
        //Enemyタグがついているやつのスクリプトの、choosingをtrueにする。
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.GetComponent<EnemyStatus>().choosing = true;
            }
     
        }
        commandB.SetActive(false);
        text.SetActive(true);
        t.text = "だれをこうげきする？";
        Notes.SetActive(true);
        Debug.Log(ACTchara.name);
        BattleManage.GetComponent<BattleDataManager>().step = 2;
    }
    public void ProtectB()
    {
        ackvalue = "protect";
        AllbuttonD.GetComponent<ALL_ButtonDark>().AllbuttonDark();
        actvalue2 = null;
        commandB.SetActive(false);
        text.SetActive(true);
        t.text = "";
        ACTchara = BattleManage.GetComponent<BattleDataManager>().nowSelectActPlayer;
        SetAct(null);
        BattleManage.GetComponent<BattleDataManager>().step = 2;

    }
    public void ItemB()
    {
        ackvalue = "item";
        AllbuttonD.GetComponent<ALL_ButtonDark>().AllbuttonDark();
        commandB.SetActive(false);
        text.SetActive(true);
        ItemW.SetActive(true);
        friendW.SetActive(false);
        ACTchara = BattleManage.GetComponent<BattleDataManager>().nowSelectActPlayer;
        B_ItemManager.GetComponent<BattleItemManage>().OpenBattleItemWindow();
        AllbuttonD.GetComponent<ALL_ButtonDark>().ItemButtonDark();
        BattleManage.GetComponent<BattleDataManager>().step = 2;

    }
    public void MahouB()
    {
        if (BattleManage.GetComponent<BattleDataManager>().MahouBlock.activeSelf)
        {
            TextChange("魔法が封じられている！");
            return;
        }
        AllbuttonD.GetComponent<ALL_ButtonDark>().AllbuttonDark();
        ackvalue = "mahou";
        ACTchara = BattleManage.GetComponent<BattleDataManager>().nowSelectActPlayer;
        commandB.SetActive(false);
        text.SetActive(true);
        t.text = "";
        friendW.SetActive(false);
        if (ACTchara.name == "ねこ")
        {
            MahouW1.SetActive(true);
            AllbuttonD.GetComponent<ALL_ButtonDark>().MahouButtonDark();
            if (ACTchara.GetComponent<PlayerStatus>().level >= 4)
            {
                mahoubutton1[1].SetActive(true);
            }
            else
            {
                mahoubutton1[1].SetActive(false);
            }
        }
        else
        {
            MahouW2.SetActive(true);
            AllbuttonD.GetComponent<ALL_ButtonDark>().MahouButtonDark();
            //以下、女の子の技
            if (ACTchara.GetComponent<GirlStatus>().level >= 2)
            {
                mahoubutton2[1].SetActive(true);
            }
            else
            {
                mahoubutton2[1].SetActive(false);
            }
        }
        
        
        //魔法ウィンドゥのボタンを必要分表示させる関数
        
        BattleManage.GetComponent<BattleDataManager>().step = 2;
    }
    public void OpenMahouWindow1()//この関数つかってないかも
    {
        SaveDataManage svmn =GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        int p_level=svmn.nowdata.level;
        //レベルに関わらず、いかくは表示させる。
        mahoubutton1[0].SetActive(true);

    }
    public void SetAct(GameObject opponent)//行動相手
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.GetComponent<EnemyStatus>().choosing = false;
                enemy.GetComponent<EnemyStatus>().mouseon = false;

            }

        }
        //行動をしたキャラのスクリプトに、行動内容をセット。(関数は止めておく)
        if (ACTchara.name == "ねこ")
        {
            ACTchara.GetComponent<PlayerStatus>().WriteActList(opponent, ackvalue, actvalue2);
        }
        else
        {
            ACTchara.GetComponent<GirlStatus>().WriteActList(opponent, ackvalue, actvalue2);
        }
        //また、BattleDataManagerに戻り、（関数再開)、他の味方キャラがいればそちらの行動に移る。
        BattleManage.GetComponent<BattleDataManager>().isPaused = false;
    }
    public void ResetButton(){
        
        commandW.SetActive(true);
        commandB.SetActive(true);
        text.SetActive(false);
        ItemW.SetActive(false);

    }
    public void TextChange(string Text)
    {
        t.text = Text;
    }
    public void PlayerChosing()
    {
        GameObject[] friends;
        if (actvalue2 == "mezame")
        {
            friends = GameObject.FindGameObjectsWithTag("Friend_defeated");
        }
        else
        {
            friends = GameObject.FindGameObjectsWithTag("Friend");
        }
        
        
        foreach (GameObject obj in friends)
        {
            
            if(obj.GetComponent<PlayerStatus>() != null)
            {
                obj.GetComponent<PlayerStatus>().choosing = true;
                
            }
            else
            {
                obj.GetComponent<GirlStatus>().choosing = true;
            }
        }
        ItemW.SetActive(false);
        commandW.SetActive(true);
        commandB.SetActive(false);
        text.SetActive(true);
        TextChange("だれに使う？？");
        Notes.SetActive(true);


    }
    public void AllchoosingEnd()
    {
        GameObject[] friends;
        friends = GameObject.FindGameObjectsWithTag("Friend");
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Notes.SetActive(false);
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.GetComponent<EnemyStatus>().choosing = false;
                enemy.GetComponent<EnemyStatus>().chooseIcon.SetActive(false);
            }
        }
        foreach (GameObject obj in friends)
        {
            if (obj.GetComponent<PlayerStatus>() != null)
            {
                obj.GetComponent<PlayerStatus>().choosing = false;
                obj.GetComponent<PlayerStatus>().chooseIcon.SetActive(false);
            }
            else
            {
                obj.GetComponent<GirlStatus>().choosing = false;
                obj.GetComponent<GirlStatus>().chooseIcon.SetActive(false);
            }
            
        }
    }
    public string Readtext()
    {
        return t.text;
    }

}
