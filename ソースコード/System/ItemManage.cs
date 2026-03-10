using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;


public class ItemManage : MonoBehaviour
{
    public ItemData nowitem;
    public  static ItemManage instance;
    AudioSource SESource;  // SEを鳴らすAudioSource
    public AudioClip openSE;         // 鳴らしたいSE
    public AudioClip soubiSE;
    public AudioClip removeSE;

    public GameObject SoubiPW;
    public GameObject SoubiGW;

    public Text BukiT_P;
    public Text BouguT_P;
    public Text BukiT_G;
    public Text BouguT_G;

    public Text girlT;

    //以下、装備品選択のボタン
    public GameObject[] nekobuki;
    public GameObject[] nekobougu;
    public GameObject[] girlbuki;
    public GameObject[] girlbougu;

    SaveDataManage svmn;

    [System.Serializable]
    public class ItemData:ISerializationCallbackReceiver
    {
        //アイテム名&個数
        public Dictionary<string, int> items = new Dictionary<string, int>(); 

        //装備名&所持しているか否か
        public Dictionary<string, bool> equipments = new Dictionary<string, bool>();
        // --- セーブ・ロード用---
        [SerializeField] private List<string> itemKeys = new List<string>();
        [SerializeField] private List<int> itemValues = new List<int>();

        [SerializeField] private List<string> equipKeys = new List<string>();
        [SerializeField] private List<bool> equipValues = new List<bool>();

        // セーブされる時に自動で呼ばれる
        public void OnBeforeSerialize()
        {
            // アイテム辞書をリストに変換
            itemKeys.Clear(); itemValues.Clear();
            foreach (var p in items) { itemKeys.Add(p.Key); itemValues.Add(p.Value); }

            // 装備辞書をリストに変換
            equipKeys.Clear(); equipValues.Clear();
            foreach (var p in equipments) { equipKeys.Add(p.Key); equipValues.Add(p.Value); }
        }

        // ロード
        public void OnAfterDeserialize()
        {
            // リストから辞書を復元
            items = new Dictionary<string, int>();
            for (int i = 0; i < itemKeys.Count; i++) items[itemKeys[i]] = itemValues[i];

            equipments = new Dictionary<string, bool>();
            for (int i = 0; i < equipKeys.Count; i++) equipments[equipKeys[i]] = equipValues[i];
        }
  
    }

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
        // Start is called before the fpublic PlayerData nowdata;irst frame update
        void Start()
    {
        //nowitem= new ItemData();
        SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetItem()
    {
        nowitem.items["やくそう"] = 3;
        nowitem.items["爪とぎ石"] = 0;
        nowitem.items["ねこじゃらし"] = 0;
        nowitem.items["魚のスープ"] = 0;
        nowitem.items["ミルク瓶"] = 0;
        nowitem.items["めざめの雫"] = 0;
        nowitem.items["星屑スープ"] = 0;


        nowitem.equipments["鉄の爪"] = false; //鉄の爪　攻+2
        nowitem.equipments["不思議な花"] = false; //不思議な花　攻+10
        nowitem.equipments["鈴のチョーカー"] = false;//鈴のチョーカー　防+1 早+1
        nowitem.equipments["古びた杖"] = false; //　魔+2
        nowitem.equipments["絹のローブ"] = false; //絹のローブ　防+2 魔+1 早-3
    }
    public void Soubi_neko()
    {
        SESource.PlayOneShot(openSE);
        SoubiPW.SetActive(true);
        SoubiGW.SetActive(false);
        BukiT_P.text = "武器 : "+svmn.nowdata.P_buki;
        BouguT_P.text = "防具 : " + svmn.nowdata.P_bougu;
        ResetSoubiButton();
        if (!svmn.nowdata.girl)
        {
            girlT.text = "？？？";
        }
        else
        {
            girlT.text = "女の子";
        }
    }
    public void Soubi_girl()
    {
        if (svmn.nowdata.girl)
        {
            SESource.PlayOneShot(openSE);
            SoubiPW.SetActive(false);
            SoubiGW.SetActive(true);
            BukiT_G.text = "武器 : " + svmn.nowdata.G_buki;
            BouguT_G.text = "防具 : " + svmn.nowdata.G_bougu;
            ResetSoubiButton();
        }
        else
        {
            SESource.PlayOneShot(removeSE);
        }
      
    }
    public void BukiChangeOpen()
    {
        ResetSoubiButton();
        SESource.PlayOneShot(openSE);
        bool noitem = true;

        GameObject[] targetButtons = SoubiPW.activeSelf ? nekobuki : girlbuki;

        foreach(GameObject button in targetButtons)
        {
            string itemName = button.name;

            if (nowitem.equipments[itemName])
            {
                button.SetActive(true);
                noitem = false;
            }
        }

        if (noitem)
        {
            GameObject.Find("Textiroiro").GetComponent<Text>().text = "武器を持っていない";
        }
    }
    public void BouguChangeOpen()
    {
        ResetSoubiButton();
        SESource.PlayOneShot(openSE);
        bool noitem = true;
        GameObject[] targetButtons = SoubiPW.activeSelf ? nekobougu : girlbougu;

        foreach (GameObject button in targetButtons)
        {
            string itemName = button.name;

            if (nowitem.equipments[itemName])
            {
                button.SetActive(true);
                noitem = false;
            }
        }
        if (noitem)
        {
            GameObject.Find("Textiroiro").GetComponent<Text>().text = "防具を持っていない";
        }
    }
    public void BukiRemove()
    {
        SESource.PlayOneShot(removeSE);
        GameObject.Find("Textiroiro").GetComponent<Text>().text = "";
        if (SoubiPW.activeSelf)
        {
            BukiT_P.text = "武器 : なし";
            svmn.nowdata.P_buki = "なし";
        }
        else
        {
            BukiT_G.text = "武器 : なし";
            svmn.nowdata.G_buki = "なし";
        }

    }
    public void BouguRemove()
    {
        SESource.PlayOneShot(removeSE);
        GameObject.Find("Textiroiro").GetComponent<Text>().text = "";
        if (SoubiPW.activeSelf)
        {
            BouguT_P.text = "防具 : なし";
            svmn.nowdata.P_bougu = "なし";
        }
        else
        {
            BouguT_G.text = "防具 : なし";
            svmn.nowdata.G_bougu = "なし";
        }
    }
    public void BukiDecision(string name)
    {
        SESource.PlayOneShot(soubiSE);
        if (SoubiPW.activeSelf)
        {
            BukiT_P.text = "武器 : " + name;
            svmn.nowdata.P_buki = name;
        }
        else
        {
            BukiT_G.text = "武器 : " + name;
            svmn.nowdata.G_buki = name;
        }

    }

    public void BouguDecision(string name)
    {
        SESource.PlayOneShot(soubiSE);
        if (SoubiPW.activeSelf)
        {
            BukiT_P.text = "防具 : " + name;
            svmn.nowdata.P_bougu = name;
        }
        else
        {
            BukiT_G.text = "防具 : " + name;
            svmn.nowdata.G_bougu = name;
        }

    }
    void ResetSoubiButton()
    {
        for (int i = 0; i < nekobuki.Length; i++)
        {
            nekobuki[i].SetActive(false);    
        }
        for (int i = 0; i < nekobougu.Length; i++)
        {
            nekobougu[i].SetActive(false);
        }
        for (int i = 0; i < girlbuki.Length; i++)
        {
            girlbuki[i].SetActive(false);
        }
        for (int i = 0; i < girlbougu.Length; i++)
        {
            girlbougu[i].SetActive(false);
        }
        GameObject.Find("Textiroiro").GetComponent<Text>().text = "";
    }
    
}
