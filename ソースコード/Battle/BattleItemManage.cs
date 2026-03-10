using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleItemManage : MonoBehaviour
{

    public Dictionary<string, int> reserveitems = new Dictionary<string, int>();

 

    GameObject ItemManager;
    public GameObject[] itemB; 
    public Text[] itemT;
    ItemManage.ItemData Idata;

    // Start is called before the first frame update
    void Start()
    {
        ItemManager = GameObject.Find("ItemManager");
        Idata = ItemManager.GetComponent<ItemManage>().nowitem;
        ResetReserve();
    }
    public void ResetReserve()
    {
        foreach (string key in Idata.items.Keys)
        {
            reserveitems[key] = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenBattleItemWindow()
    {

        for(int i = 0;i< itemB.Length; i++)
        {
            itemB[i].SetActive(false);
        }

        //ボタンを順番に回して、持っていれば表示
        for (int i = 0; i < itemB.Length; i++)
        {
            string itemName = itemB[i].name;

            // 辞書にアイテムが存在&1個以上持っている
            if (Idata.items.ContainsKey(itemName) && Idata.items[itemName] >= 1)
            {
                itemB[i].SetActive(true);

                int count = Idata.items[itemName] - reserveitems[itemName];

                itemT[i].text = string.Format("{0,-10}{1,2}", itemName, count);
            }
        }

    }
}
