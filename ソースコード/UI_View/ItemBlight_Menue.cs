using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemBlight_Menue : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    // Start is called before the first frame update
    private int Areanumber;
    private int pattern;
    Text explainItem;
    [TextArea]
    public string ItemExplainT;
    GameObject ItemManager;
    Menue M;
    AudioSource SE;
    AudioClip cursor;

    void Start()
    {
        ItemManager = GameObject.Find("ItemManager");

        M =GameObject.Find("Canvas").GetComponent<Menue>();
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


    }
    public void ItemSelect()
    {
        //使用相手を選ぶ画面を表示。
        DarkB();
        string itemname = this.gameObject.name;
        if (itemname == "爪とぎ石"||itemname=="ねこじゃらし"||itemname=="めざめの雫")
        {
            explainItem.text = "今は使えない";
        }
        else
        {
            M.OpenWhoUseItem(itemname);
        }
        
    }
    public void BukiSelect()
    {
        DarkB();
        ItemManager.GetComponent<ItemManage>().BukiDecision(name);
        
    }
    public void BouguSelect()
    {
        DarkB();
        ItemManager.GetComponent<ItemManage>().BouguDecision(name);
    }

}

