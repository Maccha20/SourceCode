using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemBuy : MonoBehaviour
{
    public GameObject KakuninnW;
    Message2Manager msmn2;
    ItemManage itmn;
    SaveDataManage svmn;
    public Text kakuninn;
    public string itemname;
    AudioSource sesource;
    AudioClip buy;
    AudioClip fail;
    AudioClip click;
    public GameObject itemguard;

    public bool choosing;

    public Dictionary<string, int> prices;
    // Start is called before the first frame update
    void Start()
    {
        msmn2=GameObject.Find("MessageManager").GetComponent<Message2Manager>();
        itmn=GameObject.Find("ItemManager").GetComponent<ItemManage>();
        svmn=GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        sesource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        buy = sesource.GetComponent<SEManager>().se[14];
        fail = sesource.GetComponent<SEManager>().se[9];
        click= sesource.GetComponent<SEManager>().se[10];
        choosing = false;

        prices = new Dictionary<string, int>()
        {
            { "やくそう", 10 },
            { "爪とぎ石", 15 },
            { "魚のスープ", 25 },
            { "ねこじゃらし", 20 },
            { "ミルク瓶", 50 },
            { "めざめの雫", 200 },
            { "星屑スープ", 100 }
        };
    }

    // Update is called once per frame
    void Update()
    {

    }
    //アイテム購入処理
   
    public void BuyItem(string itemName)
    {
        int price = prices[itemName]; // 価格表から値段を引く

        if (svmn.nowdata.money < price)
        {
            msmn2.textw3_explain.text = "お金が足りないよ";
            sesource.PlayOneShot(fail);
        }
        else
        {
            itemname = itemName; // 買ったアイテム名を保存
            KakuninnItem(price);
        }
    }
    void KakuninnItem(int cost)
    {
        choosing = true;
        msmn2.openflag_message2 = 2;
        KakuninnW.SetActive(true);
        kakuninn.text = cost + "Gで買う？";
        sesource.PlayOneShot(click);
        itemguard.SetActive(true);


    }
    public void Yes()//確認画面ではいを選択
    {
        choosing = false;
        msmn2.openflag_message2 = 1;
        KakuninnW.SetActive(false);
        sesource.PlayOneShot(buy);
        itemguard.SetActive(false);
        string mapname = SceneManager.GetActiveScene().name;
        msmn2.textw3_explain.text = (mapname == "village2") ? "まいどあり" : "まいど！！";

        int price = prices[itemname]; 
        svmn.nowdata.money -= price; 
        itmn.nowitem.items[itemname] += 1; 

        // 画面更新処理
        if (mapname == "village2") msmn2.Setmoney_amount1();
        else if (mapname == "3villageA") msmn2.Setmoney_amount2();

        GameObject.Find("AllButtonDark").GetComponent<MenueButtonDark>().DarkItemShop();

    }
    public void No()
    {
        choosing = false;
        itemguard.SetActive(false);
        msmn2.openflag_message2 = 1;
        KakuninnW.SetActive(false);
        sesource.PlayOneShot(fail);
        GameObject.Find("AllButtonDark").GetComponent<MenueButtonDark>().DarkItemShop();
    }
}
