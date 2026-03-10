using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

public class GirlStatus : PlayerStatus, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{


    public bool fight;

    GameObject G_StatusBase;

    // Start is called before the first frame update
    void Start()
    {
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        hit = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[3];
        recover = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[5];
        CB = GameObject.Find("BattleDataManager").GetComponent<CommandButton>();
        BattleManager = GameObject.Find("BattleDataManager").GetComponent<BattleDataManager>();
        ItemManager = GameObject.Find("ItemManager");
        SaveDataManager = GameObject.Find("SaveManager");
        level = SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_level;
        G_StatusBase = GameObject.Find("PlayerStatusBase");
        BattleStatus = G_StatusBase.GetComponent<GirlStatusBase>().StatusOfLevel[level];
        BattleStatus.HP = SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_HP;
        BattleStatus.MP = SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_MP;
        fight = SaveDataManager.GetComponent<SaveDataManage>().nowdata.girl_fight;

        UpStatus_Soubi();
        //スライダーに設定
        hpslider.maxValue = BattleStatus.maxHP;
        hpslider.value = BattleStatus.HP;
        hpT.text = BattleStatus.HP + "/" + BattleStatus.maxHP;
        mpslider.maxValue = BattleStatus.maxMP;
        mpslider.value = BattleStatus.MP;
        mpT.text = BattleStatus.MP + "/" + BattleStatus.maxMP;
        if (BattleStatus.MP <= 0)
        {
            GameObject.Find("Fill_m2").GetComponent<Image>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void Moving()
    {
        protecting = false;
        StartCoroutine(Acting(commandBuffer.target, commandBuffer.acttype, commandBuffer.itemName));
    }
    IEnumerator Acting(GameObject opponent, string ackvalue, string actvalue2)
    {
        int ktmp = Random.Range(1, 11);
        if (ackvalue == "protect")
        {
            protecting = true;
            //ここで守備力をあげる。
        }
        isPaused = true;
        while (isPaused) yield return null; // 主人公の行動が選択されるまで待機。
                                            
        if (gameObject.tag == "Friend_defeated")
        {
            BattleManager.waitskip = true;
            BattleManager.isPaused = false;
            Debug.Log("このキャラは戦闘不能");
            yield break;
        }
        else if (konnrann == true && ktmp >= 7)
        {
            yield return new WaitForSeconds(1f);
            CB.TextChange(gameObject.name + "は混乱している...");
            BattleManager.isPaused = false;
        }
        else if (ackvalue == "attack")
        {

            CB.TextChange(this.gameObject.name + "の攻撃！！");
            int offset;
            offset = 0;
            if (gankouturn > 0)
            {
                offset = -gankou_powerdown;
            }
            else if (bafutype == "power")
            {
                offset = bafuvalue;

            }
            yield return new WaitForSeconds(1f);
            if (opponent.tag != "Enemy")
            {
                GameObject.FindWithTag("Enemy").GetComponent<EnemyStatus>().DamagedByAttack(BattleStatus.power + offset);
            }
            else
            {
                opponent.GetComponent<EnemyStatus>().DamagedByAttack(BattleStatus.power + offset);
            }
        }
        else if (ackvalue == "protect")
        {
            CB.TextChange(this.gameObject.name + "は身を守っている");
            
            BattleManager.isPaused = false;
        }
        else if (ackvalue == "item")
        {
            yield return StartCoroutine(ProcessItemEffect(actvalue2, opponent));
            BattleManager.isPaused = false;
        }
        else if (ackvalue == "mahou")
        {
            yield return StartCoroutine(ProcessMahouEffect(actvalue2, opponent));
            BattleManager.isPaused = false;
        }
    }
    protected override IEnumerator ProcessMahouEffect(string mahouName, GameObject opponent)
    {
        if (BattleActionLibrary.Actions.TryGetValue(mahouName, out IBattleAction action))
        {
            yield return StartCoroutine(action.Execute(this, opponent));
        }
        BattleManager.isPaused = false;

    }
    protected override void Mpver_Erase()
    {
        GameObject.Find("Fill_m2").GetComponent<Image>().enabled = false;
    }
    protected override void Mpver_Recover()
    {
        GameObject.Find("Fill_m2").GetComponent<Image>().enabled = true;
    }
    protected override void Hpver_Erase()
    {
        GameObject.Find("Fill_h2").GetComponent<Image>().enabled = false;
    }
    

    public override int Win(int exp, int money)
    {
        //hp.mp等を保存？statusmanagerに
        if (BattleStatus.HP == 0)
        {
            BattleStatus.HP = 1;
        }
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_HP = BattleStatus.HP;
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_MP = BattleStatus.MP;
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_exp += exp;
        
        if (SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_exp >= BattleStatus.nextexp)
        {
            SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_level += 1;
            return SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_level;
        }
        else
        {
            return 0;
        }


    }
    protected override void UpStatus_Soubi()
    {
        switch (SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_buki)
        {
            case "古びた杖":
                BattleStatus.magic += 2;
                break;
        }
        switch (SaveDataManager.GetComponent<SaveDataManage>().nowdata.G_bougu)
        {
            case "絹のローブ":
                BattleStatus.protect += 2;
                BattleStatus.magic += 1;
                BattleStatus.speed -= 3;
                break;
        }

    }
}
