using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEditor;
using System.IO;
using System.Text;

public class Message2Manager : MonoBehaviour
{
    public class Talk2
    {
        public int number;
        public string text;
        public int select;
        public int imagenumber;
        public string charaname;
        public int functionnumber;//functionが0ではなければ、番号次第で関数を起動(ショップとかフラグ操作とか)

        public Talk2(int number, string text, int flag, int imagenumber, string charaname, int functionnumber)
        {
            this.number = number;
            this.text = text;
            this.select = flag;
            this.imagenumber = imagenumber;
            this.charaname = charaname;
            this.functionnumber = functionnumber;
        }
    }
    public class Select
    {
        public int number;
        public int upnumber;
        public int upL;
        public int downnumber;
        public int downL;
        public string upT;
        public string downT;
        public Select(int number, int upnumber, int upL, int downnumber, int downL, string upT, string downT)
        {
            this.number = number;
            this.upnumber = upnumber;
            this.upL = upL;
            this.downnumber = downnumber;
            this.downL = downL;
            this.upT = upT;
            this.downT = downT;

        }
    }
    public List<Sprite> charaImageList = new List<Sprite>();
    public List<Talk2> m = new List<Talk2>();

    public List<Select> s = new List<Select>();
    public List<string[]>[] Event = new List<string[]>[301];


    public GameObject textwindow1;
    public GameObject textwindow2;
    public GameObject textwindow3;//アイテムショップ用
    public GameObject itemshopwindow1;
    public GameObject itembutton1;
    public GameObject itembutton2;
    public Image textw3image;
    public Text textw3text_charaname;
    public Text textw3_explain;
    public Text textw3_money;

    public GameObject Canvas;
    public GameObject KakuninnW;

    public int openflag_message2 = 0;


    public static Message2Manager instance;


    // Start is called before the first frame update
    void Awake()
    {


        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);  // 既にインスタンスがあるなら自分を破棄する
        }
    }
    void Start()
    {
        while (m.Count <= 500)
        {
            m.Add(null);
        }
        while (s.Count < 15)
        {
            s.Add(null);
        }
        LoadAllData();

    }


    //エクセルからデータを読み込む
    void LoadAllData()
    {
        // --- セリフの読み込み ---
        TextAsset csvM = Resources.Load<TextAsset>("csv/MessageData2");
        if (csvM)
        {
            string[] lines = csvM.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] d = lines[i].Split(',');
                int id = int.Parse(d[0]);
                // Talk2(id, Text, Select, Image, Name, Function)
                m[id] = new Talk2(id, d[1].Replace("\\n", "\n"), int.Parse(d[2]), int.Parse(d[3]), d[4], int.Parse(d[5]));
            }
        }

        // --- 選択肢の読み込み ---
        TextAsset csvS = Resources.Load<TextAsset>("csv/SelectData2");
        if (csvS)
        {
            string[] lines = csvS.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] d = lines[i].Split(',');
                int id = int.Parse(d[0]);
                // Select(number, upnumber, upL, downnumber, downL, upT, downT)
                s[id] = new Select(id, int.Parse(d[1]), int.Parse(d[2]), int.Parse(d[3]), int.Parse(d[4]), d[5], d[6]);
            }
        }
        //イベントファイル読み込み
        TextAsset csvE = Resources.Load<TextAsset>("csv/EventData");
        if (csvE != null)
        {
            string[] lines = csvE.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');
                if (data[0] == "") continue;

                int id = int.Parse(data[0]);
                if (Event[id] == null) Event[id] = new List<string[]>();
                Event[id].Add(data);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X)) {
            switch (openflag_message2)
            {
                case 0: break;
                case 1:
                    openflag_message2 = 0;

                    textwindow2.SetActive(true);
                    itemshopwindow1.SetActive(false);
                    textwindow3.SetActive(false);
                    itembutton1.SetActive(false);
                    if(SceneManager.GetActiveScene().name== "village2")
                    {
                        textwindow2.GetComponent<Text2Display>().StartPlayText(3, 1);
                    }
                    else if(SceneManager.GetActiveScene().name == "3villageA"|| SceneManager.GetActiveScene().name == "8villageB")
                    {
                        textwindow2.GetComponent<Text2Display>().StartPlayText(167, 1);
                    }
                    Time.timeScale = 1;
                    break;
                case 2:
                    itemshopwindow1.GetComponent<ItemBuy>().No();
                    break;
            }

        }
    }

    public void Setmoney_amount1()
    {
        //以下で、お金を取得・テキストに
        ItemManage itmn = GameObject.Find("ItemManager").GetComponent<ItemManage>();
        int money = GameObject.Find("SaveManager").GetComponent<SaveDataManage>().nowdata.money;
        textw3_money.text = money + "G";
        //アイテムの個数を設定
        foreach (var item in itmn.nowitem.items)
        {
            GameObject obj = GameObject.Find(item.Key + "amount");

            //もしオブジェクトが見つかったら、個数を書き換える
            if (obj != null)
            {
                obj.GetComponent<Text>().text = item.Value.ToString();
            }
        }
    }
    public void Setmoney_amount2()
    {
        //以下で、お金を取得・テキストに
        ItemManage itmn = GameObject.Find("ItemManager").GetComponent<ItemManage>();
        int money = GameObject.Find("SaveManager").GetComponent<SaveDataManage>().nowdata.money;
        textw3_money.text = money + "G";
        //アイテムの個数を設定
        foreach (var item in itmn.nowitem.items)
        {
            GameObject obj = GameObject.Find(item.Key + "amount");

            //もしオブジェクトが見つかったら、個数を書き換える
            if (obj != null)
            {
                obj.GetComponent<Text>().text = item.Value.ToString();
            }
        }
    }

}
