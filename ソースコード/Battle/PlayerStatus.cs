using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static ItemButtonLight;
using static Unity.Burst.Intrinsics.X86.Avx;

public class PlayerStatus : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{//まずレベル、現在HP.MPをマネージャーから。
 //レベルに基づき、各ステータスをベースから。
    public class PlayerCommand
    {
        public string  acttype;
        public string itemName;
        public GameObject target;
    }
    public PlayerCommand commandBuffer=new PlayerCommand();
    public int level;
    public StatusData.FriendStatus BattleStatus=new StatusData.FriendStatus();

 

    public GameObject P_StatusBase;
    public GameObject SaveDataManager;
    
    public GameObject chooseIcon;
    public Slider hpslider;
    public Slider mpslider;//とりあえず、主人公の分だけ
    public Text hpT;
    public Text mpT;

    public bool isPaused = true;
    public bool protecting = false;
    public bool choosing = false;
    bool mouseon = false;
    string tmp;

    protected GameObject FriendW;
    public float duration = 0.3f;    // 揺れる時間
    public float magnitude = 10f;    // 揺れる幅

    public BattleDataManager BattleManager;
    public GameObject ItemManager;
    public CommandButton CB;

    protected AudioSource SE;
    protected AudioClip hit;
    protected AudioClip recover;

    public string bafutype = null;
    public int bafuvalue;
    public int bafuturn =0;

    //ボス3 混乱フラグ
    public bool konnrann = false;
    public int konnrannturn = 0;

    public int gankouturn = 0;       // 支配の眼光ターン数(Boss4)
    public int gankou_powerdown = 3;

    #region 各種定数
    // ダメージ計算の乱数幅
    private const float DmgMin = 0.85f;
    private const float DmgMax = 1.15f;

    // 防御・軽減の計算
    private const float DefDiv = 2.0f;     // 防御力を何分の一にするか
    private const float GuardMul = 1.5f;   // 「ぼうぎょ」コマンドの軽減倍率

    // 状態異常の確率と持続
    private const int KonranRate = 5;      // 成功率（5/10)
    private const int KonranTurn = 4;      // 混乱持続ターン
    private const int GankouTurn = 3;      // 支配の眼光の持続ターン
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        hit = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[3];
        recover = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[5];
        CB =GameObject.Find("BattleDataManager").GetComponent<CommandButton>();
        BattleManager = GameObject.Find("BattleDataManager").GetComponent<BattleDataManager>();
        ItemManager = GameObject.Find("ItemManager");
        SaveDataManager = GameObject.Find("SaveManager");
        level=SaveDataManager.GetComponent<SaveDataManage>().nowdata.level;
        P_StatusBase = GameObject.Find("PlayerStatusBase");
        BattleStatus = P_StatusBase.GetComponent<PlayerStatusBase>().StatusOfLevel[level];

        BattleStatus.HP= SaveDataManager.GetComponent<SaveDataManage>().nowdata.HP;
        BattleStatus.MP = SaveDataManager.GetComponent<SaveDataManage>().nowdata.MP;

        UpStatus_Soubi();
        //スライダーに設定
        hpslider.maxValue = BattleStatus.maxHP;
        hpslider.value = BattleStatus.HP;
        hpT.text = BattleStatus.HP+"/"+ BattleStatus.maxHP;
        mpslider.maxValue = BattleStatus.maxMP;
        mpslider.value = BattleStatus.MP;
        mpT.text = BattleStatus.MP + "/" + BattleStatus.maxMP;
        if (BattleStatus.MP <= 0)
        {
            GameObject.Find("Fill_m1").GetComponent<Image>().enabled = false;
        }
        //friend設定
        if (SaveDataManager.GetComponent<SaveDataManage>().nowdata.girl)
        {
            BattleManager.friendamount = 2;
        }
        else
        {
            BattleManager.friendamount = 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void WriteActList(GameObject opponent, string ackvalue, string actvalue2)
    {
        commandBuffer.acttype = ackvalue;
        commandBuffer.target = opponent;
        commandBuffer.itemName = actvalue2;
    }

    public virtual void Moving()
    {
        protecting = false;
        StartCoroutine(Acting(commandBuffer.target,commandBuffer.acttype,commandBuffer.itemName));
    }
    IEnumerator Acting(GameObject opponent, string ackvalue,string actvalue2)
    {
        int ktmp = Random.Range(1, 11);
        if (ackvalue == "protect")
        {
            protecting = true;
            //ここで守備力をあげる。
        }
        isPaused = true;
        while (isPaused) yield return null; // 主人公の行動が選択されるまで待機。
                                            //このプレイヤーのターンが来た！

        if (gameObject.tag == "Friend_defeated")
        {
            BattleManager.waitskip = true;
            BattleManager.isPaused = false;
            Debug.Log("このキャラは戦闘不能だ");
            yield break;
        }
        else if (konnrann == true && ktmp >= 7)
        {
            yield return new WaitForSeconds(1f);
            CB.TextChange(gameObject.name + "は混乱している...");
            BattleManager.isPaused = false;
        }
        else if (ackvalue =="attack") {

            CB.TextChange(this.gameObject.name+"の攻撃！！");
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
            //敵が既に戦闘不能の場合、代わりに別の敵を攻撃
            if (opponent.tag != "Enemy")
            {
                GameObject.FindWithTag("Enemy").GetComponent<EnemyStatus>().DamagedByAttack(BattleStatus.power + offset);
            }
            else
            {
                opponent.GetComponent<EnemyStatus>().DamagedByAttack(BattleStatus.power + offset);
            }
            
        }
        else if(ackvalue == "protect")
        {
            CB.TextChange(this.gameObject.name+"は身を守っている");
            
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
    protected IEnumerator ProcessItemEffect(string itemName, GameObject opponent)
    {
        if (BattleActionLibrary.Actions.TryGetValue(itemName, out IBattleAction action))
        {
            yield return StartCoroutine(action.Execute(this, opponent));
        }
        BattleManager.isPaused = false;
    }
    protected virtual IEnumerator ProcessMahouEffect(string mahouName, GameObject opponent) {
        if (BattleActionLibrary.Actions.TryGetValue(mahouName, out IBattleAction action))
        {
            yield return StartCoroutine(action.Execute(this, opponent));
        }
        BattleManager.isPaused = false;
    }
    public void Cure(int hpcurepoint,int mpcurepoint)
    {
        BattleStatus.HP = BattleStatus.HP +hpcurepoint;
        BattleStatus.MP = BattleStatus.MP + mpcurepoint;
        if (BattleStatus.HP > BattleStatus.maxHP)
        {
            BattleStatus.HP = BattleStatus.maxHP;
        }
        if (BattleStatus.MP > BattleStatus.maxMP)
        {
            BattleStatus.MP = BattleStatus.maxMP;
        }
        if (BattleStatus.MP > 0)
        {
            Mpver_Recover();
        }
        hpslider.value = BattleStatus.HP;
        hpT.text = BattleStatus.HP + "/" + BattleStatus.maxHP;
        mpslider.value = BattleStatus.MP;
        mpT.text = BattleStatus.MP + "/" + BattleStatus.maxMP;
        SE.PlayOneShot(recover);
    }
    protected virtual void Mpver_Recover()
    {
        GameObject.Find("Fill_m1").GetComponent<Image>().enabled = true;
    }
    protected virtual void Mpver_Erase()
    {
        GameObject.Find("Fill_m1").GetComponent<Image>().enabled = false;
    }
    public void UpPower(int uppower,int turn)
    {
        bafutype = "power";
        bafuturn = turn;
        bafuvalue = uppower;
    }
    public void DamagedByAttack(EnemyStatus enemy ,int power)
    {
        FriendW = GameObject.Find("friendStatusW");
        float random = Random.Range(DmgMin, DmgMax);
        int damage = Mathf.Max(1, (int)((power - BattleStatus.protect / DefDiv)*random));
        if (protecting == true)
        {
            damage = Mathf.Max(1, (int)((power - BattleStatus.protect* GuardMul/ DefDiv) * random));
        }
        //if (damage < 0) damage = 0;

        BattleStatus.HP = BattleStatus.HP - damage;
        hpslider.value=BattleStatus.HP;
        hpT.text = BattleStatus.HP + "/" + BattleStatus.maxHP;
        if (damage != 0)
        {
            SE.PlayOneShot(hit);
            CB.TextChange(this.gameObject.name + "に" + damage.ToString() + "のダメ―ジ!!");
        }
        else
        {
            CB.TextChange(this.gameObject.name + "にダメージを与えられない!!");
        }
        //ここで、friendWを揺らすとかの演出入れたい-----------------------------------
        Shake();
        //----------------------------------------------------------------------------
        //このきゃらのHPが0になったら、Tagをdefeatedに変更。生き残っている味方がいるかチェック
        if(hpslider.value <= 0)
        {
            Defeated(enemy);
            BattleStatus.HP = 0;
            hpslider.value = BattleStatus.HP;
            hpT.text = BattleStatus.HP + "/" + BattleStatus.maxHP;
            //HPばーのfillを消す。復活させる際はtrueに。
            Hpver_Erase();
        }
        else
        {
           enemy.isPaused = false;
        }
        

    }
    protected virtual void Hpver_Erase()
    {
        Debug.Log("Hpバー消す");
          GameObject.Find("Fill_h1").GetComponent<Image>().enabled = false;
    }
    void Defeated(EnemyStatus enemy)
    {
        gameObject.tag = "Friend_defeated";   
        StartCoroutine(Text(gameObject.name + "は倒れた...", enemy));
  
    }
     IEnumerator Text(string t,EnemyStatus enemy)
    {
        yield return new WaitForSeconds(0.6f);
        CB.GetComponent<CommandButton>().TextChange(t);
        yield return new WaitForSeconds(1.2f);
        GameObject[] friends;
        friends = GameObject.FindGameObjectsWithTag("Friend");
        Debug.Log(friends.Length);
        if (friends.Length == 0)//enemies==nullじゃダメ！！
        {
            BattleManager.GetComponent<BattleDataManager>().GameOver();
        }
        else
        {
            enemy.isPaused = false;
        }
        
    }
    public void ConsumeMP(int amount)
    {
        BattleStatus.MP -= amount;
        mpslider.value = BattleStatus.MP;
        mpT.text = $"{BattleStatus.MP}/{BattleStatus.maxMP}";
        if (BattleStatus.MP <= 0) Mpver_Erase();
    }
    public void ShihainoGannkou()
    {
        bafutype = null;
        bafuturn = 0;
        gankouturn = GankouTurn;
    }

    void Shake()
    {
        StartCoroutine(ShakeCoroutine());
    }

    IEnumerator ShakeCoroutine()
    {
        Vector3 originalPos = FriendW.GetComponent<RectTransform>().anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-0.5f, 0.5f) * magnitude;

            FriendW.GetComponent<RectTransform>().anchoredPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        FriendW.GetComponent<RectTransform>().anchoredPosition = originalPos; // 元に戻す
    }
    public virtual int Win(int exp,int money)
    {
        //hp.mp等を保存？statusmanagerに
        if (BattleStatus.HP == 0)
        {
            BattleStatus.HP =1;
        }
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.HP=BattleStatus.HP;
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.MP = BattleStatus.MP;
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.exp +=exp;
        SaveDataManager.GetComponent<SaveDataManage>().nowdata.money += money;
        if (SaveDataManager.GetComponent<SaveDataManage>().nowdata.exp >= BattleStatus.nextexp)
        {
            SaveDataManager.GetComponent<SaveDataManage>().nowdata.level += 1;
            return SaveDataManager.GetComponent<SaveDataManage>().nowdata.level;
        }
        else
        {
            return 0;
        }


    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (choosing&&!mouseon)
        {
            chooseIcon.SetActive(true);
            tmp = CB.Readtext();
            CB.TextChange(tmp + " ⇒ " + this.gameObject.name);
            mouseon = true;
        }
       
        

    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (choosing){
            chooseIcon.SetActive(false);
            mouseon = false;
            if (CB.ackvalue == "mahou")
            {
                tmp = "だれにまほうをつかう？";
            }
            else
            {
                tmp = "だれに使う？？";
            }
            CB.TextChange(tmp);
        }

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (choosing)
        {
            chooseIcon.SetActive(false);//このキャラが選ばれた！！
                                        //他キャラのchoosingをfalseにする。
            GameObject[] friends1 = GameObject.FindGameObjectsWithTag("Friend");

            // Ally タグのオブジェクト
            GameObject[] friends2 = GameObject.FindGameObjectsWithTag("Friend_defeated");

            // 2つをまとめて 1つの配列にする
            GameObject[] friends = new GameObject[friends1.Length + friends2.Length];
            friends1.CopyTo(friends, 0);
            friends2.CopyTo(friends, friends1.Length);
            
            //一旦敵のスクリプトに行動設定
            foreach (GameObject obj in friends)
            {
                if (obj.GetComponent<PlayerStatus>() != null)
                {
                    obj.GetComponent<PlayerStatus>().choosing = false;
                }
                else
                {
                    obj.GetComponent<GirlStatus>().choosing = false;
                }

            }
            CB.SetAct(this.gameObject);
            CB.Notes.SetActive(false);
        }
        
    }
    protected virtual void UpStatus_Soubi()
    {
        switch (SaveDataManager.GetComponent<SaveDataManage>().nowdata.P_buki)
        {
            case "鉄の爪":
                BattleStatus.power += 2;
                break;
            case "不思議な花":
                BattleStatus.power += 10;
                break;
        }
        switch (SaveDataManager.GetComponent<SaveDataManage>().nowdata.P_bougu)
        {
            case "鈴のチョーカー":
                BattleStatus.protect += 1;
                break;
        }

    }

    public void Konnrann()
    {
        int randomInt = Random.Range(1, 11);
        if (randomInt <= KonranRate)
        {
            konnrann = true;
            konnrannturn = KonranTurn;
            CB.TextChange(name + "は混乱した！");

        }
        else
        {
            CB.TextChange(name + "には効かなかった！");

        }
    }
}
