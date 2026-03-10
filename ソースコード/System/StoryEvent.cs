using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;



public class StoryEvent : MonoBehaviour
{
    public static StoryEvent instance;
    public int step;
    public GameObject mobu1;
    public SaveDataManage svmn;

    public GameObject player;
    public movePlayer movePlayer;
    public talkPlayer talkPlayer;
    public GameObject camera_anime;
    public GameObject mainCamera;
    public GuideText guide;

    public Vector3 goal;

    [System.Serializable]
    public class EventSequence
    {
        public string eventName;
        [SerializeReference]
        public List<EventCommand> commands = new();
    }

    [SerializeField]
    public List<EventSequence> events = new();

    Dictionary<string, List<EventCommand>> eventMap;

    public IEnumerator Run(string name)
    {
        foreach (var cmd in eventMap[name])
            yield return cmd.Execute(this);
    }


    public IEnumerator IzimeHelpRoutine()
    {
        GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[17] = true;
        GameObject girl = movePlayer.girl;
        talkPlayer.Text(2, 251, 5);
        yield return Wait();
        talkPlayer.Text(1, 70, 2);
        yield return Wait();
        //フェードアウト　いじめっ子退散
        yield return fadeout(2);
        GameObject.Find("izime1").SetActive(false);
        GameObject.Find("izime2").SetActive(false);
        GameObject.Find("izime3").SetActive(false);
        mainCamera.SetActive(true);
        camera_anime.SetActive(false);
        yield return fadeback(0.5f);
        movePlayer.talking = 0;
        talkPlayer.UnlockTalking();
        girl.GetComponent<followplayer>().during_anime = false;

    }



    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーン移動のたびに呼ばれる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshReferences();
    }


    private void RefreshReferences()
    {
        // プレイヤー
        player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            movePlayer = player.GetComponent<movePlayer>();
            talkPlayer = player.GetComponent<talkPlayer>();
        }

        // カメラ
        mainCamera = GameObject.FindWithTag("MainCamera");
        if(mainCamera.GetComponent<camera>() != null)
        {
            camera_anime = mainCamera.GetComponent<camera>().camera_anime;
        }

        

        // UI（ガイドテキスト）
        GameObject guideObj = GameObject.Find("Guide");
        if (guideObj != null)
        {
            guide = guideObj.GetComponent<GuideText>();
        }

    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            eventMap = new Dictionary<string, List<EventCommand>>();
            foreach (var evt in events)
            {
                eventMap[evt.eventName] = evt.commands;
            }
        }
        else
        {
            Destroy(gameObject);  // 既にインスタンスがあるなら自分を破棄する
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        step = 0;
        guide = GameObject.Find("Guide").GetComponent<GuideText>();

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void SetupEvent(Vector3 pos, Vector3 rot)
    {
        if (player != null)
        {
            movePlayer.talking = 1;
            talkPlayer.LockTalking();
            player.transform.position = pos;
            player.transform.rotation = Quaternion.Euler(rot);
        }
    }
    public void FirstEvent()//始めの会話
    {
        SetupEvent(new Vector3(501, 0, 49), new Vector3(0f, 180f, 0f));
        StartCoroutine(Run("first"));
    }
    public void RobotEvent()//ロボットを襲うかどうかのイベント
    {
        SetupEvent(new Vector3(47, 0, 54), new Vector3(0f, 180f, 0f));
        svmn.nowdata.SceneN = "1elevator_villageA";
        svmn.nowdata.placeN = "地下1";
        StartCoroutine(Run("robot"));
    }
    public void AfterRobotBattle()//ロボット襲撃後のイベント
    {
        SetupEvent(new Vector3(47, 0, 52), new Vector3(0f, 0f, 0f));
        StartCoroutine(Run("afterrobot"));
    }
    public void ChanekoBattle()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("chanekoBattle"));
    }

    public void AfterChaneko()
    {
        SetupEvent(new Vector3(86.4f, 0, 91.4f), new Vector3(0f, 0f, 0f));
        GameObject Boss = GameObject.Find("Boss");
        Boss.SetActive(false);
        GameObject girl = movePlayer.girl;
        girl.transform.position = new Vector3(87.4f, 0, 90.4f);
        girl.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[8] = true;
        talkPlayer.Text(2, 123, 2);
    }
    public void TyourouTalk()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("tyouroutalk"));
    }
    public void Izime()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("izime"));
    }
    public void IzimeAgain()//町の北でいじめっ子と再会
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("izimeAgain"));
    }
    public void AfterIzimeBattle()
    {
        SetupEvent(new Vector3(-1.5f, 0, 0.1f), new Vector3(0f, 0f, 0f));
        GameObject girl = movePlayer.girl;
        girl.SetActive(true);
        girl.transform.position = new Vector3(1.5f, 0, 0f);
        girl.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        StartCoroutine(Run("afterIzimeBattle"));
    }



    public void Tikavillage2()
    {
        player = GameObject.FindWithTag("Player");
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("tikavillage2"));
    }


    public void Enkai()
    {
        SetupEvent(new Vector3(97, 0, 100.5f), new Vector3(0f, 0f, 0f));
        GameObject.Find("酔っ払い_90").transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        GameObject.Find("酔っ払い_-90").transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        StartCoroutine(Run("enkai"));
    }


    public void Enkai2()
    {
        SetupEvent(new Vector3(107, 0, 121.3f), new Vector3(0f, 0f, 0f));
        StartCoroutine(Run("enkai2"));
    }


    public void Turesari()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("turesari"));
    }

    public void TuresariMinogasi()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(TuresariMinogasi_C());
    }
    IEnumerator TuresariMinogasi_C()
    {
        yield return fadeout(1);
        talkPlayer.Text(1, 124, 2);
        yield return Wait();
        yield return fadeback(0.5f);
        GameObject.Find("eventchara").SetActive(false);
        movePlayer.talking = 0;
        talkPlayer.UnlockTalking();
    }
    public void TuresariHantai()
    {
        SetupEvent(new Vector3(96.4f, 0, 108.8f), new Vector3(0f, 35f, 0f));
        StartCoroutine(Run("turesariHantai"));
    }

    public void Akaneko()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("akaneko"));
    }

    public void END1()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(END1_C());
    }
    IEnumerator END1_C()
    {
        yield return fadeout(2);
        GameObject.Find("Audio Source_BGM").GetComponent<AudioSource>().clip = null;
        GameObject.Find("Canvas_sub").transform.Find("END1").gameObject.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        yield return fadeback(0.2f);
    }
    public void Keibi()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("keibi"));
    }

    public void Nekorobo()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("nekorobo"));
    }

    public void Afternekorobo()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("afternekorobo"));
    }

    public void TizyouE()
    {
        movePlayer.talking = 1;
        talkPlayer.LockTalking();
        StartCoroutine(Run("tizyouE"));
    }
    public IEnumerator TizyouE_Branch()
    {
        if (GameObject.Find("SaveManager").GetComponent<SaveDataManage>().nowdata.money < 200)//お金が足りないとき
        {
            talkPlayer.Text(2, 32, 3);
            yield return Wait();
            yield return fadeout(2);
            player.transform.position = new Vector3(500, 0, 105);
            player.transform.rotation = Quaternion.Euler(0, 180, 0);
            yield return new WaitForSeconds(0.5f);
            yield return fadeback(0.5f);
            if (!GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[5])
            {
                if (GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[0])
                {
                    talkPlayer.Text(2, 67, 2);//お使いを引き受けてはいる場合
                }
                else
                {
                    talkPlayer.Text(2, 64, 3);//そもそもたまばあに話しかけていない
                }

                yield return Wait();
            }

        }
        else//足りるとき
        {
            talkPlayer.Text(2, 35, 1);
            while (step == 0) yield return null;
            if (step == 1)//天井層へ行く
            {
                yield return fadeout(2);
                talkPlayer.Text(1, 30, 4);
                //GameObject.Find("textwindow").GetComponent<TextDisplay>().textstop= true;
            }
            else if (step == 2)//まだやめとく
            {
                yield return fadeout(2);
                player.transform.position = new Vector3(500, 0, 105);
                yield return new WaitForSeconds(0.5f);
                yield return fadeback(0.5f);
            }
        }
        movePlayer.talking = 0;
        talkPlayer.UnlockTalking();
    }

    public IEnumerator fadeout(float speed)
    {
        yield return null;
        Image fadeout = GameObject.Find("blackimage").GetComponent<Image>();
        Color color = fadeout.color;
        float time = 0f;
        while (fadeout.color.a < 1f)
        {
            time += Time.deltaTime*speed;
            float alpha = fadeout.color.a + 3 * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        // 最後に完全な黒で止めておく
        fadeout.color = new Color(color.r, color.g, color.b, 1f);
        yield return new WaitForSeconds(0.3f);

    }
    public IEnumerator fadeback(float speed)
    {
        Image fadein = GameObject.Find("blackimage").GetComponent<Image>();
        Color color = fadein.color;
        float time = 0f;
        float alpha = fadein.color.a;
        while (alpha > 0.01f)
        {
            time += Time.deltaTime * speed;
            alpha = fadein.color.a - 3 * Time.deltaTime;
            fadein.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        // 最後に完全な黒で止めておく
        fadein.color = new Color(color.r, color.g, color.b, 0f);
        yield return new WaitForSeconds(0.3f);

    }

    private IEnumerator Wait()
    {      
        while (step != 1)
        {
            yield return null; 
        }
        step = 0; // 次の会話のためにフラグをリセット
    }

}

