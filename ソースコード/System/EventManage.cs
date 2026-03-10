using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class EventManage : MonoBehaviour
{
    GameObject player;
    GameObject canvas;
    public  AudioSource se;
    [SerializeField]
    AudioClip movemap; //マップ移動時SE
    SaveDataManage svmn; //セーブデータ管理
    StoryEvent stev; //ストーリーイベント制御
    GameObject blackimage;
    TextC TextCManager; //マップごとのテキスト切替管理
    public bool next=false;

    [System.Serializable]
    public class EventFlag
    {
        // itemflag   : アイテム取得状況（宝箱・樽など）
        // eventflag1 : ストーリー進行フラグ（インデックスは EventFlagId に準拠）
        public bool[] itemflag;
        public bool[] eventflag1;

    }
    public static class EventFlagId
    {
        public const int StartStorySeen = 6;
        public const int RobotEvent = 7;
        public const int ChanekoBattle = 8;
        public const int ChanekoLose = 9;
        public const int TyourouTalk = 10;
        public const int GetCoal = 11;
        public const int ChoseToCheckSituation = 12;
        public const int ChoseNotToCheckSituation = 13;
        public const int Help = 14;
        public const int NotHelp = 15;
        public const int DeliveredCoalToElder = 16;
        public const int IzimeReunionAtNorthTown = 17;
        public const int ReachVillageB2 = 19;
        public const int FirstEnteredBanquetHall = 20;
        public const int StoppedFight = 21;
        public const int SawBoyAbduction = 22;
        public const int OpposedRobots = 23;
        public const int DefeatedRedCat = 26;
        public const int DefeatedNekoRobot = 28;
        public const int ChasedByRobot = 29;
        public const int BattleKyubere = 32;

    }
    /*eventflag1-----------------------
     0:おつかいイベント進行中
     1:おつかいイベント一人目OK
     2:おつかいイベント二人目OK
     3:おつかいイベント三人目OK
     4:3人全員に話しかけた！
     5:おつかいイベント終了
     6:始めのストーリーを見たかどうか。
     7:ロボット襲撃選択イベント
     8:茶ネコ戦
     9:茶ネコに負けた時
     10:長老が話しかけてくるイベント
     11:石炭獲得！
     12:様子を見に行く
     13:様子を見に行かない
     14:助ける
     15:助けない
     16:長老に石炭を届けた！
     17:町の北で、いじめっ子と再会
     18:町の北で、いじめっ子との戦闘後
     19:地下の町２に初めて到達したときの会話
     20:宴会場に初めていったとき
     21:けんかを止める
     22:宴会場から戻った（男の子連れ去り現場を見た。）
     23:ロボットたちに反対
     24:ロボットに反対しない
     25:赤ネコとはなす。
     26:赤ネコを倒した。
     27:END1を断った。
     28:ネコロボをたおした
     29:天井層で、ロボットから逃げるイベント中
     30:壊れたロボットから花をとった。
     31:壊れたロボットから花をとらなかった。
     32:キュベレと戦った。
     ----------------------------------*/


    public EventFlag nowflag;
    public static EventManage instance;
    // Start is called before the first frame update
    void Start()
    {
        canvas = GameObject.Find("Canvas");
        stev=this.gameObject.GetComponent<StoryEvent>();
        blackimage = GameObject.Find("blackimage");
        se=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        next = false;
        player = GameObject.FindWithTag("Player");

    }
    private void Awake()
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

        svmn=GameObject.Find("SaveManager").GetComponent<SaveDataManage>(); 
    }


    // シーンロード後に呼ばれるイベント分岐処理
    // 現在のシーン名を元に、対応するイベント処理を呼び出す
    public void LoadEvent()
    {
        //マップそれぞれにあるテキストチェンジマネージャを起動！！
        TextCManager = GameObject.Find("TextChangeManager").GetComponent<TextC>();
        string mapname = SceneManager.GetActiveScene().name;
        player = GameObject.FindWithTag("Player");
        switch (mapname)
        {
            case "Doukutu_kari":
                OnDoukutuKari();
                break;
            case "Doukutu_oku":
                OnDoukutu_oku();
                break;

            case "forest1":
                OnForest1();
                break;
            case "forest2":
            case "village1":
            case "village2":
                OnForest2();
                break;

            case "1elevator_villageA":
                OnElevatorVillageA1();
                break;
            case "2elevator_villageA2":
                On2elevator_villageA();
                break;
            case "3villageA":
                On3villageA();
                break;
            case "4villageA_cave":
                On4villageA_cave();
                break;
            case "6villageA2":
                On6villageA2();
                break;
            case "7villageA_B":
                On7villageA_B();
                break;
            case "8villageB":
                On8villageB();
                break;
            case "9villageB_l":
                On9villageB_l();
                break;
            case "10villageB_r":
                On10villageB_r();
                break;
            case "11villageB_forest":
                On11villageB_forest();
                break;
            case "13forest2_glassland":
                TextCManager.Robot_Text();
                break;
            case "Tenzyou_nigeru":
                OnTenzyou_nigeru();
                break;
            case "16villageC_elevator2":
                On16villageC_elevator2();
                break;

        }

        

    }

    void OnDoukutuKari()
    {
        TextCManager.Sekitann();
    }
    void OnDoukutu_oku()
    {
        if (nowflag.eventflag1[EventFlagId.Help] || nowflag.eventflag1[EventFlagId.NotHelp])
        {
            GameObject.Find("izime1").SetActive(false);
            GameObject.Find("izime2").SetActive(false);
            GameObject.Find("izime3").SetActive(false);
        }
        
    }
    void OnTenzyou_nigeru()
    {
        if (!nowflag.eventflag1[EventFlagId.ChasedByRobot])
        {
            player.GetComponent<talkPlayer>().Text(1, 160, 2);
        }
    }
    void OnForest1()
    {
        // スタート直後の森イベント
        stev = this.gameObject.GetComponent<StoryEvent>();
        if (!nowflag.eventflag1[EventFlagId.StartStorySeen])
        {
            nowflag.eventflag1[EventFlagId.StartStorySeen] = true;
            svmn.nowdata.placeN = "花ばたけ";
            svmn.nowdata.SceneN = "forest1";

            stev.FirstEvent();
        }
        else
        {
            GameObject.Find("camera_anime").SetActive(false);
            GameObject chaneko = Instantiate(stev.mobu1, new Vector3(501, 0, 44), Quaternion.Euler(0, 180, 0));
            chaneko.GetComponent<Animator>().SetBool("sit", true);
            //茶ネコをスポーンかつ、座りのアニメーション
        }
    }
    void OnElevatorVillageA1()
    {
        stev = this.gameObject.GetComponent<StoryEvent>();
        if (!nowflag.eventflag1[EventFlagId.RobotEvent])
        {
            nowflag.eventflag1[EventFlagId.RobotEvent] = true;

            stev.RobotEvent();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 2)
        {
            PlayerPrefs.SetInt("battle", 0);
            stev.AfterRobotBattle();
        }
        else
        {
            GameObject.Find("camera_anime").SetActive(false);
            GameObject.Find("Robot1").SetActive(false);
            GameObject.Find("Robot2").SetActive(false);
        }
    }
    void OnForest2()
    {
        TextCManager.Otsukai_Text();
    }
    void On2elevator_villageA()
    {
        if (nowflag.eventflag1[EventFlagId.ChanekoBattle])//茶ネコ関連イベント終了後
        {
            GameObject Boss = GameObject.Find("Boss");
            Boss.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 2)
        {
            PlayerPrefs.SetInt("battle", 0);
            svmn.nowdata.girl_fight = true;
            stev.AfterChaneko();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 3)
        {
            PlayerPrefs.SetInt("battle", 0);
            player.transform.position = new Vector3(86.4f, 0, 80);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            nowflag.eventflag1[EventFlagId.ChanekoLose] = true;
        }
    }
    void On3villageA()
    {
        if (!nowflag.eventflag1[EventFlagId.TyourouTalk])
        {
            //フラグ変更はイベントの最後で
            stev.TyourouTalk();
        }
        else
        {
            GameObject.Find("長老").SetActive(false);
        }
    }
    void On4villageA_cave()
    {
        Vector3 p_pos = player.transform.position;
        if (p_pos.x < 93.4 && p_pos.z > 101)
        {
            GameObject.FindWithTag("MainCamera").GetComponent<camera>().offset = new Vector3(10, 6, 0);
        }
    }
    void On6villageA2()
    {
        TextCManager.Tyourou();
    }
    void On7villageA_B()
    {
        if (PlayerPrefs.GetInt("battle", 0) == 10)
        {
            PlayerPrefs.SetInt("battle", 0);
            player.transform.position = new Vector3(100.5f, 0, 58);
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 4)
        {
            PlayerPrefs.SetInt("battle", 0);
            GameObject.Find("izime1").SetActive(false);
            GameObject.Find("izime2").SetActive(false);
            GameObject.Find("izime3").SetActive(false);
            stev.AfterIzimeBattle();
        }
        else if (nowflag.eventflag1[EventFlagId.IzimeReunionAtNorthTown])
        {
            GameObject.Find("izime1").SetActive(false);
            GameObject.Find("izime2").SetActive(false);
            GameObject.Find("izime3").SetActive(false);
        }
    }
    void On8villageB()
    {
        if (!nowflag.eventflag1[EventFlagId.ReachVillageB2])
        {
            nowflag.eventflag1[EventFlagId.ReachVillageB2] = true;
            player.transform.position = new Vector3(100f, 0, 84);
            player.GetComponent<movePlayer>().girl.transform.position = new Vector3(102.5f, 0, 84);

            stev.Tikavillage2();
            GameObject.Find("eventchara").SetActive(false);
        }
        else if (nowflag.eventflag1[EventFlagId.FirstEnteredBanquetHall] && !nowflag.eventflag1[EventFlagId.SawBoyAbduction])
        {
            nowflag.eventflag1[EventFlagId.SawBoyAbduction] = true;
            stev.Turesari();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 4)
        {
            PlayerPrefs.SetInt("battle", 0);
            nowflag.eventflag1[EventFlagId.OpposedRobots] = true;
            stev.TuresariHantai();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 10)
        {
            PlayerPrefs.SetInt("battle", 0);
            player.transform.position = new Vector3(95.3f, 0, 109);
        }
        else
        {
            GameObject.Find("eventchara").SetActive(false);
        }

    }
    void On9villageB_l()
    {
        if (!nowflag.eventflag1[EventFlagId.FirstEnteredBanquetHall])
        {
            nowflag.eventflag1[EventFlagId.FirstEnteredBanquetHall] = true;
            stev.Enkai();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 4)
        {
            PlayerPrefs.SetInt("battle", 0);
            nowflag.eventflag1[EventFlagId.StoppedFight] = true;
            stev.Enkai2();
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 10)
        {
            PlayerPrefs.SetInt("battle", 0);
            player.transform.position = new Vector3(102.3f, 0, 100.5f);

        }
        TextCManager.Tika9();
    }
    void On10villageB_r()
    {
        if (PlayerPrefs.GetInt("battle", 0) == 3)
        {
            PlayerPrefs.SetInt("battle", 0);
            nowflag.eventflag1[EventFlagId.DefeatedNekoRobot] = true;
            stev.Afternekorobo();
        }
    }
    void On11villageB_forest()
    {
        if (nowflag.eventflag1[EventFlagId.DefeatedRedCat])
        {
            GameObject.Find("赤ネコ").SetActive(false);
        }
        else if (PlayerPrefs.GetInt("battle", 0) == 3)
        {
            PlayerPrefs.SetInt("battle", 0);
            GameObject.Find("赤ネコ").SetActive(false);
            nowflag.eventflag1[EventFlagId.DefeatedRedCat] = true;
            player.GetComponent<talkPlayer>().Text(1, 128, 1);
        }
    }
    void On16villageC_elevator2()
    {
        if (PlayerPrefs.GetInt("battle", 0) == 3)
        {
            PlayerPrefs.SetInt("battle", 0);
            nowflag.eventflag1[EventFlagId.BattleKyubere] = true;
            GameObject.FindWithTag("Player").GetComponent<movePlayer>().talking = 1;
            GameObject.FindWithTag("Player").GetComponent<talkPlayer>().LockTalking();
            StartCoroutine(stev.Run("afterkyubere"));
        }
        else if (nowflag.eventflag1[EventFlagId.BattleKyubere])
        {
            GameObject.Find("キュベレ").SetActive(false);
        }
    }
    
    public void Event1(int number)//イベント実行
    {
        switch (number)
        {
            case 0: //テスト用
                canvas.GetComponent<placeName>().DisplayName("始まりの森", 2.1f);
                break;
            case 1: //テスト用
                svmn.nowdata.placeN = "第二マップ";
                svmn.nowdata.SceneN = "SampleScene2";
                PlayerPrefs.SetFloat("position.x", 0);
                PlayerPrefs.SetFloat("position.z", -30);
                StartCoroutine(Transition("SampleScene2"));
                break;

            
            case 2://テスト用
                svmn.nowdata.placeN = "始まりの森";
                svmn.nowdata.SceneN = "SampleScene";
                PlayerPrefs.SetFloat("position.x", 0);
                PlayerPrefs.SetFloat("position.z", 17);
                PlayerPrefs.SetFloat("rotation", 0);
                StartCoroutine(Transition("SampleScene"));
                break;
            case 3://ねこ村　現時点では南方向には進めない
                player.GetComponent<talkPlayer>().Text(1,11,1);
                break;
            case 4: //ボス戦　茶ネコ
                if (nowflag.eventflag1[EventFlagId.ChanekoBattle] == false)//ボスに勝利したらtrueにする
                {
                    GetComponent<StoryEvent>().ChanekoBattle();
                }
                break;

            case 5:
                if (nowflag.eventflag1[EventFlagId.ChoseToCheckSituation] && !nowflag.eventflag1[EventFlagId.Help] && !nowflag.eventflag1[EventFlagId.NotHelp])
                {
                    player.GetComponent<talkPlayer>().Text(2, 156, 1);
                }
                else
                {
                    svmn.nowdata.placeN = "洞窟へ...";    //洞窟→洞窟道へ
                    svmn.nowdata.SceneN = "4villageA_cave";
                    PlayerPrefs.SetFloat("position.x", 71.4f);
                    PlayerPrefs.SetFloat("position.z", 106);
                    PlayerPrefs.SetFloat("rotation", 90);
                    StartCoroutine(Transition("4villageA_cave"));

                }
                break;
            case 6:
                if (nowflag.eventflag1[EventFlagId.ChoseNotToCheckSituation] && !nowflag.eventflag1[EventFlagId.NotHelp])//助けない&&見に行かない
                {
                    player.GetComponent<talkPlayer>().Text(2, 157, 1);
                }
                else if (!nowflag.eventflag1[EventFlagId.GetCoal])
                {//石炭まだ獲得していない
                        player.GetComponent<talkPlayer>().Text(2, 159, 1);
                }
                else
                {
                    svmn.nowdata.placeN = "洞窟の奥";    //
                    svmn.nowdata.SceneN = "Doukutu_oku";
                    PlayerPrefs.SetFloat("position.x", 0f);
                    PlayerPrefs.SetFloat("position.z", -23);
                    PlayerPrefs.SetFloat("rotation", 0);
                    StartCoroutine(Transition("Doukutu_oku"));
                }
                break;
            case 7:  //洞窟の奥⇒石炭のところへ
                if (!nowflag.eventflag1[EventFlagId.Help] && !nowflag.eventflag1[EventFlagId.NotHelp])
                {
                    player.GetComponent<talkPlayer>().Text(2, 158, 1);
                }
                else
                {
                    svmn.nowdata.placeN = "洞窟(仮)";
                    svmn.nowdata.SceneN = "Doukutu_kari";
                    PlayerPrefs.SetFloat("position.x", 0);
                    PlayerPrefs.SetFloat("position.z", 21);
                    PlayerPrefs.SetFloat("rotation", 180);
                    StartCoroutine(Transition("Doukutu_kari"));
                }
                break;
            case 8:
                if (!nowflag.eventflag1[EventFlagId.Help] && !nowflag.eventflag1[EventFlagId.NotHelp])
                {
                    GetComponent<StoryEvent>().Izime();
                }
                break;

            case 9://洞窟へと続く道でカメラ回転
                Vector3 target = new Vector3(10, 6, 0);
                if (GameObject.FindWithTag("MainCamera").GetComponent<camera>().offset.x == 0)
                {
                    GameObject.FindWithTag("MainCamera").GetComponent<camera>().RotateCamera(target);
                }

                break;
            case 10://洞窟へと続く道でカメラ回転 戻す
                Vector3 target2 = new Vector3(0, 6, -10);
                if (GameObject.FindWithTag("MainCamera").GetComponent<camera>().offset.x == 10)
                {
                    GameObject.FindWithTag("MainCamera").GetComponent<camera>().RotateCamera(target2);
                }
                break;
            case 11: //いじめっ子たちがいるところへ(町の北)
                if (nowflag.eventflag1[EventFlagId.DeliveredCoalToElder])
                {
                    svmn.nowdata.placeN = "地下の町";
                    svmn.nowdata.SceneN = "7villageA_B";
                    PlayerPrefs.SetFloat("position.x", 100.3f);
                    PlayerPrefs.SetFloat("position.z", 57f);
                    PlayerPrefs.SetFloat("rotation", 0);
                    StartCoroutine(Transition("7villageA_B")); 
                }
                else if (nowflag.eventflag1[EventFlagId.GetCoal])
                {
                    player.GetComponent<talkPlayer>().Text(2, 170, 1);
                }
                else
                {
                    player.GetComponent<talkPlayer>().Text(2, 169, 1);
                }
                break;

            case 12: //町の北でいじめっ子再会
                if (!nowflag.eventflag1[EventFlagId.IzimeReunionAtNorthTown])
                {
                    stev.IzimeAgain();
                }
                break;
            case 13:
                if (!nowflag.eventflag1[EventFlagId.StoppedFight] && !nowflag.eventflag1[EventFlagId.SawBoyAbduction])
                {
                    player.GetComponent<talkPlayer>().Text(2, 321, 3);
                }
                break;
            case 14:
                if (!nowflag.eventflag1[EventFlagId.DefeatedRedCat])
                {
                    stev.Akaneko();
                }
                break;
            case 15:
                stev.Keibi();
                break;
            case 16:
                if (!nowflag.eventflag1[EventFlagId.DefeatedNekoRobot]) {
                    stev.Nekorobo();
                }
                break;
            case 17://  地上層エレベータ
                stev.TizyouE();
                break;
            case 18://キュベレ戦
                if (!nowflag.eventflag1[EventFlagId.BattleKyubere])
                {
                    GameObject.FindWithTag("Player").GetComponent<movePlayer>().talking = 1;
                    GameObject.FindWithTag("Player").GetComponent<talkPlayer>().LockTalking();
                    StartCoroutine(stev.Run("kyubere"));
                }
                break;
        }
    }



    // フェードアウト → シーン遷移 → フェードイン
    private IEnumerator Transition(string scenename)
    {

        Image fadeout = blackimage.GetComponent<Image>();
        Color color = fadeout.color;
        while (fadeout.color.a<1)
        {
            float alpha = fadeout.color.a + 3 * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        se.PlayOneShot(movemap);
        SceneManager.LoadScene(scenename);
        yield return new WaitForSeconds(0.4f);
        while (fadeout.color.a > 0)
        {
            float alpha = fadeout.color.a - 3 * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

    }
}
