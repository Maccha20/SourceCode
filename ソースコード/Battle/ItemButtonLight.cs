using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;

public class ItemButtonLight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    // Start is called before the first frame update
    private int Areanumber;
    private int pattern;
    Text explainItem;
    public string ItemExplainT;

    CommandButton CB;




    BattleItemManage BItemM;
    AudioSource SE;
    AudioClip cursor;


    void Start()
    {
        BItemM = GameObject.Find("BattleItemM").GetComponent<BattleItemManage>();

        CB = GameObject.Find("BattleDataManager").GetComponent<CommandButton>();
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        cursor = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[2];

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        SE.PlayOneShot(cursor);
        ShineB();

    }
    public void OnPointerExit(PointerEventData eventData)
    {

        DarkB();
    }
    public void ShineB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.4f;
        b.color = bl;
        explainItem = GameObject.Find("Textiroiro").GetComponent<Text>();
        explainItem.text = ItemExplainT;
        //さらに、アイテムの説明文を表示
    }
    public void DarkB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.0f;
        b.color = bl;
        explainItem = GameObject.Find("Textiroiro").GetComponent<Text>();
        explainItem.text = "";

    }
    public void ItemSelect()
    {
        DarkB();

        string itemName = this.gameObject.name;
        CB.ActValue2 = itemName;
        CB.GetFriendW().SetActive(true);

        if (CB.GetACTChara().GetComponent<PlayerStatus>() != null)
        {
            // reserveitems[アイテム名] = 1 
            if (BItemM.reserveitems.ContainsKey(itemName))
            {
                BItemM.reserveitems[itemName] = 1;
            }
        }

        if (itemName == "ねこじゃらし")
        {
            CB.GetItemW().SetActive(false);
            CB.SetAct(null);
        }
        else
        {
            CB.PlayerChosing();
        }
    }
}

