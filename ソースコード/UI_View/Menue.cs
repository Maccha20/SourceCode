
using UnityEngine;
using UnityEngine.UI;

public class Menue : MonoBehaviour
{
    

    public GameObject MenueImage;
    public GameObject SaveorLoadB;
    public GameObject SaveWindow;
    public GameObject LoadWindow;
    public GameObject SetteiW;
    public GameObject StatusW;
    public GameObject ItemW;
    public GameObject ZukanW;
    public GameObject WhoItemW;
    public GameObject HelpW;
    public GameObject HelpW2;
    public GameObject money;

    //以下装備関連
    public GameObject SoubiW;
    public GameObject SoubiPW;
    public GameObject SoubiGW;


    public Text playerlevel;
    public Text playerhpmp;
    public Text playerST;
    public GameObject girlST;
    public Text girllevel;
    public Text girlhpmp;
    public Text girlSTtext;

    AudioSource SESource;  // SEを鳴らすAudioSource
    public AudioClip openSE;         
    public AudioClip openItemSE;         
    public AudioClip closeSE;         
    public AudioClip opencloseDataSE;         
    AudioClip recover;
 

    public GameObject girlItem;

    SaveDataManage svmn;
    PlayerStatusBase plsb;
    GirlStatusBase glsb;
    public Slider BgmS;
    public Slider SES;
    GameObject ItemManager;
    ItemManage.ItemData Idata;
    MenueButtonDark buttonDark;
    private static Menue instance;

    //アイテム
    public GameObject ItembuttonBlock;
    public GameObject[] Itembutton;
    public Text[] ItemT;
    
    public int stopmenue= 0;
    public string itemname = null;
    public bool battle = false;
    GameObject player;
    string[] Upstatus_Soubi_P=new string[4];
    string[] Upstatus_Soubi_G = new string[4];

    public enum MenuState
    {
        Closed,
        Main,
        SaveLoadSelect,
        SubWindow,
        ItemTargetSelect
    }

    public MenuState state = MenuState.Closed;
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
    public void Start()
    {
        recover = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[5];
        
        plsb =GameObject.Find("PlayerStatusBase").GetComponent<PlayerStatusBase>();
        glsb = GameObject.Find("PlayerStatusBase").GetComponent<GirlStatusBase>();
        ItemManager = GameObject.Find("ItemManager");
        SESource=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (!battle)
        {
            if (Input.GetKeyDown(KeyCode.X) && !player.GetComponent<talkPlayer>().IsTalking)
            {
                switch (state)
                {
                    case MenuState.Closed: 
                        OpenMenue(); 
                        break;
                    case MenuState.Main:
                        CloseMenue();
                        break;
                    case MenuState.SaveLoadSelect:
                        SaveorLoadClose();
                        break;
                    case MenuState.SubWindow:
                        CloseAllSubWindows();
                        break;
                    case MenuState.ItemTargetSelect:
                        CloseItemTargetSelect();

                        break;
                }

            }
        }
    }

    void CloseAllSubWindows()
    {
        SaveClose(); 
        LoadClose();
        SaveorLoadClose();
        SetteiClose();
        StatusClose();
        ItemClose();
        CloseZukan();
        buttonDark.DarkMenue(); 
        HelpClose();
        CloseSoubi();
    }
    void CloseItemTargetSelect()
    {
        WhoItemW.SetActive(false); itemname = null;
        ItembuttonBlock.SetActive(false);
        SESource.PlayOneShot(closeSE);
        state = MenuState.SubWindow;
    }
    public void OpenMenue()
    {
        state = MenuState.Main;
        MenueImage.SetActive(true);
        money.SetActive(true);
        svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        buttonDark=GameObject.Find("AllButtonDark").GetComponent<MenueButtonDark>();
        buttonDark.DarkMenue();
        MoneyDisplay();
        SESource.PlayOneShot(openSE);
        Time.timeScale = 0;
        

    }
    public void CloseMenue()
    {
        state = MenuState.Closed;
        SESource.PlayOneShot(closeSE);
        MenueImage.SetActive(false);
        SaveorLoadB.SetActive(false);
        money.SetActive(false);
        Time.timeScale = 1;
        

    }

    public void OpenZukan()
    {
        state = MenuState.SubWindow;
        MenueImage.SetActive(false);
        money.SetActive(false);
        ZukanW.SetActive(true);
        ZukanW.GetComponent<picturebook>().UpdateZukan();
        

    }
    public void CloseZukan()
    {
        state = MenuState.Main;
        if (ZukanW.activeSelf)
        {
            SESource.PlayOneShot(opencloseDataSE);
            ZukanW.SetActive(false);
            MenueImage.SetActive(true);
            money.SetActive(true);
        }
    }

    public void OpenSoubi()
    {
        state = MenuState.SubWindow;
        //SESource.PlayOneShot(openSE);
        MenueImage.SetActive(false);
        money.SetActive(false);
        SoubiW.SetActive(true);
        ItemManager.GetComponent<ItemManage>().Soubi_neko();

    }
    public void CloseSoubi()
    {
        state = MenuState.Main;
        if (SoubiW.activeSelf)
        {
            SESource.PlayOneShot(closeSE);
            SoubiW.SetActive(false);
            MenueImage.SetActive(true);
            money.SetActive(true);
        }
    }

    public void OpenItem()
    {
        state = MenuState.SubWindow;
        SESource.PlayOneShot(openItemSE);
        ItemW.SetActive(true);
        MenueImage.SetActive(false);
        money.SetActive(false);
        Text explainItem = GameObject.Find("Textiroiro").GetComponent<Text>();
        explainItem.text = "";
        //持っているアイテムを表示。数も
        Idata = ItemManager.GetComponent<ItemManage>().nowitem;
        for (int i = 0;i<Itembutton.Length;i++)
        {
            Itembutton[i].SetActive(false);
            string itemName = Itembutton[i].name;
            if(Idata.items[itemName] >= 1)
            {
                Itembutton[i].SetActive(true);
                ItemT[i].text = itemName.PadRight(8)+ Idata.items[itemName].ToString();
            }

        }
        buttonDark.DarkItem();

    }

    public void ItemClose()
    {
        state = MenuState.Main;
        if (ItemW.activeSelf)
        {
            SESource.PlayOneShot(openItemSE);
            itemname = null;
            ItemW.SetActive(false);
            MenueImage.SetActive(true);
            money.SetActive(true);
        }

    }
    public void StatusOpen()
    {
        state = MenuState.SubWindow;
        CheckUpstatus();
        SESource.PlayOneShot(openSE);
        MenueImage.SetActive(false);
        money.SetActive(false);
        StatusW.SetActive(true);
        playerlevel.text = "Level : " +svmn.nowdata.level;
        playerhpmp.text = "HP : " + svmn.nowdata.HP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxHP
                            + "　　MP : "+ svmn.nowdata.MP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxMP;
        playerST.text = "攻 : " + plsb.StatusOfLevel[svmn.nowdata.level].power +Upstatus_Soubi_P[0]+ "守 : "+
                        plsb.StatusOfLevel[svmn.nowdata.level].protect+ Upstatus_Soubi_P[1] + "魔 : " +
                        plsb.StatusOfLevel[svmn.nowdata.level].magic+ Upstatus_Soubi_P[2] + "素早 : " +
                        plsb.StatusOfLevel[svmn.nowdata.level].speed+ Upstatus_Soubi_P[3];
        
        //味方の数を判定とりあえず主人公だけがいる前提
        if (svmn.nowdata.girl)
        {
            girlST.SetActive(true); 
        }
        else
        {
            girlST.SetActive(false);
        }
        girllevel.text = "Level : " + svmn.nowdata.G_level;
        girlhpmp.text = "HP : " + svmn.nowdata.G_HP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP
                            + "　　MP : " + svmn.nowdata.G_MP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP;
        girlSTtext.text = "攻 : " + glsb.StatusOfLevel[svmn.nowdata.G_level].power + Upstatus_Soubi_G[0] + "守 : " +
                        glsb.StatusOfLevel[svmn.nowdata.G_level].protect + Upstatus_Soubi_G[1] + "魔 : " +
                        glsb.StatusOfLevel[svmn.nowdata.G_level].magic + Upstatus_Soubi_G[2] + "素早 : " +
                        glsb.StatusOfLevel[svmn.nowdata.G_level].speed+Upstatus_Soubi_G[3] ;

    }
    public void StatusClose()
    {
        state = MenuState.Main;
        if (StatusW.activeSelf)
        {
            SESource.PlayOneShot(closeSE);
            StatusW.SetActive(false);
            MenueImage.SetActive(true);
            money.SetActive(true);
        }

    }
    public void SaveorLoadOpen()
    {
        state = MenuState.SaveLoadSelect;
        SESource.PlayOneShot(openSE);
        SaveorLoadB.SetActive(true);
    }
    public void SaveorLoadClose()
    {
        state = MenuState.Main;
        SESource.PlayOneShot(closeSE);
        buttonDark.DarkMenue();
        SaveorLoadB.SetActive(false);
    }
    public void SaveOpen()
    {
        state = MenuState.SubWindow;
        SESource.PlayOneShot(opencloseDataSE);
        MenueImage.SetActive(false);
        money.SetActive(false);
        SaveWindow.SetActive(true) ;
        buttonDark.DarkSave();
        //以下で、データをテキストに反映(SaveManagerから関数よぼう！）
        GameObject.Find("SaveManager").GetComponent<SaveLoadtextChange>().SaveOpen();

    }
    public void SaveClose()
    {
        state = MenuState.SaveLoadSelect;
        if (SaveWindow.activeSelf)
        {
            SESource.PlayOneShot(opencloseDataSE);
            MenueImage.SetActive(true);
            money.SetActive(true);
            SaveWindow.SetActive(false);
        }

    }
    public void LoadOpen()
    {
        state = MenuState.SubWindow;
        SESource.PlayOneShot(opencloseDataSE);
        MenueImage.SetActive(false);
        money.SetActive(false);
        LoadWindow.SetActive(true);
        buttonDark.DarkLoad();
        //以下で、データをテキストに反映
        GameObject.Find("SaveManager").GetComponent<SaveLoadtextChange>().LoadOpen();
    }
    public void LoadClose()
    {
        state = MenuState.SaveLoadSelect;
        if (LoadWindow.activeSelf)
        {
            SESource.PlayOneShot(opencloseDataSE);
            MenueImage.SetActive(true);
            money.SetActive(true);
            LoadWindow.SetActive(false);
        }

    }
    public void SetteiOpen()
    {
        state = MenuState.SubWindow;
        SetteiW.SetActive(true);
        SESource.GetComponent<SEManager>().SetSlider();
        SESource.PlayOneShot(openSE);
        MenueImage.SetActive(false);
        money.SetActive(false);

        
        BgmS.value = PlayerPrefs.GetFloat("bgmV", 0.7f);
        SES.value = PlayerPrefs.GetFloat("seV", 0.7f);

    }
    public void SetteiClose()
    {
        state = MenuState.Main;
        if (SetteiW.activeSelf)
        {
            SESource.PlayOneShot(closeSE);
            MenueImage.SetActive(true);
            money.SetActive(true);
            SetteiW.SetActive(false);
        }

        
    }
    public void HelpOpen()
    {
        state = MenuState.SubWindow;
        SESource.PlayOneShot(openSE);
        MenueImage.SetActive(false);
        HelpW.SetActive(true);
        HelpW2.SetActive(false);
    }
    public void Help2()
    {
        SESource.PlayOneShot(openSE);
        HelpW2.SetActive(true);
        HelpW.SetActive(false);
    }
    public void HelpClose()
    {
        state = MenuState.SaveLoadSelect;
        SESource.PlayOneShot(closeSE);
        MenueImage.SetActive(true);
        HelpW.SetActive(false);
        HelpW2.SetActive(false);
    }
    public void OpenWhoUseItem(string item)
    {
        state = MenuState.ItemTargetSelect;
        SESource.PlayOneShot(openSE);
        WhoItemW.SetActive(true);
        buttonDark.DarkWho();
        itemname = item;
        //味方のHPMP反映
        Text t=GameObject.Find("chara1Itemt").GetComponent<Text>();
        t.text= "ねこ  HP: " + svmn.nowdata.HP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxHP +
                    " MP: " + svmn.nowdata.MP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxMP;
        //アイテムボタンの上から透明imageかぶせて他のボタンを押せないように
        if (svmn.nowdata.girl)
        {
            girlItem.SetActive(true);
            t = GameObject.Find("chara2Itemt").GetComponent<Text>();
            t.text = "girl  HP: " + svmn.nowdata.G_HP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP +
                        " MP: " + svmn.nowdata.G_MP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP;
        }
        else
        {
            girlItem.SetActive(false);
        }
        
        ItembuttonBlock.SetActive(true);
    }
    public void UseItem(string chara)
    {
        Idata.items[itemname] -= 1;

        switch (itemname)
        {
            case "やくそう":
                if (chara =="chara1") svmn.nowdata.HP += 30;
                else svmn.nowdata.G_HP += 30;
                break;

            case "魚のスープ":
                if (chara == "chara1")
                {
                    svmn.nowdata.HP += (plsb.StatusOfLevel[svmn.nowdata.level].maxHP) * 15 / 100;
                    svmn.nowdata.MP += (plsb.StatusOfLevel[svmn.nowdata.level].maxMP) * 15 / 100;
                }
                else
                {
                    svmn.nowdata.G_HP += (glsb.StatusOfLevel[svmn.nowdata.level].maxHP) * 15 / 100;
                    svmn.nowdata.G_MP += (glsb.StatusOfLevel[svmn.nowdata.level].maxMP) * 15 / 100;
                }
                break;

            case "ミルク瓶":
                if (chara == "chara1") svmn.nowdata.HP += 60;
                else svmn.nowdata.G_HP += 60;
                break;

            case "星屑スープ":
                if (chara == "chara1") svmn.nowdata.MP += (plsb.StatusOfLevel[svmn.nowdata.level].maxMP) * 25 / 100;
                else svmn.nowdata.G_MP += (glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP) * 25 / 100;
                break;
        }
        OpenItem();
        checkHP_MP(chara);
        SESource.PlayOneShot(recover);

        if (Idata.items[itemname] <= 0)
        {
            WhoItemW.SetActive(false);
            ItembuttonBlock.SetActive(false);
            state = MenuState.SubWindow;
        }
      

    }
    

    public void checkHP_MP(string who)
    {
        if (who == "chara1")
        {
            if (plsb.StatusOfLevel[svmn.nowdata.level].maxHP < svmn.nowdata.HP)
            {
                svmn.nowdata.HP = plsb.StatusOfLevel[svmn.nowdata.level].maxHP;


            }
            if (plsb.StatusOfLevel[svmn.nowdata.level].maxMP < svmn.nowdata.MP)
            {
                svmn.nowdata.MP = plsb.StatusOfLevel[svmn.nowdata.level].maxMP;

            }
            Text t = GameObject.Find("chara1Itemt").GetComponent<Text>();
            t.text = "ねこ  HP: " + svmn.nowdata.HP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxHP +
            " MP: " + svmn.nowdata.MP + "/" + plsb.StatusOfLevel[svmn.nowdata.level].maxMP;
        }
        else
        {
            if (glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP < svmn.nowdata.G_HP)
            {
                svmn.nowdata.G_HP = glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP;


            }
            if (glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP < svmn.nowdata.G_MP)
            {
                svmn.nowdata.G_MP = glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP;

            }
            Text t = GameObject.Find("chara2Itemt").GetComponent<Text>();
            t.text = "girl  HP: " + svmn.nowdata.G_HP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP +
                        " MP: " + svmn.nowdata.G_MP + "/" + glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP;
        }

    }
    void MoneyDisplay()
    {
        money.GetComponent<Text>().text = svmn.nowdata.money+"G";
        Debug.Log("お金を更新！");
    }
    void CheckUpstatus()//装備によって、上がっているステータスをチェック！
    {
        for(int i = 0; i < 4; i++)
        {
            Upstatus_Soubi_P[i] = "       ";
            Upstatus_Soubi_G[i] = "       ";
        }
        switch (svmn.nowdata.P_buki)
        {
            case "鉄の爪":
                Upstatus_Soubi_P[0] = " + 2   ";
                break;
            case "不思議な花":
                Upstatus_Soubi_P[0] = " + 10  ";
                break;
        }
        switch (svmn.nowdata.P_bougu)
        {
            case "鈴のチョーカー":
                Upstatus_Soubi_P[1] = " + 1   ";
                break;
        }
        switch (svmn.nowdata.G_buki)
        {
            case "古びた杖":
                Upstatus_Soubi_G[2] = " + 2   ";
                break;
        }
        switch (svmn.nowdata.G_bougu)
        {
            case "絹のローブ":
                Upstatus_Soubi_G[1] = " + 2   ";
                Upstatus_Soubi_G[2] = " + 1   ";
                Upstatus_Soubi_G[3] = " - 3   ";
                break;
        }

    }
}
