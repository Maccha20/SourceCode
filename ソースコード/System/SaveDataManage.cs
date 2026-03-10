using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;
using static EventManage;
using static ItemManage;
using Unity.VisualScripting;
using System;

// セーブ／ロードに関する一連の処理を一括で管理するクラス。
public class SaveDataManage : MonoBehaviour
{
    public PlayerData nowdata;
    const int SLOT_COUNT = 3;
    public PlayerData[] saveSlot = new PlayerData[SLOT_COUNT];

    //ロードしたかどうかはplayerprefで判定しよう！はじめからなら０
    int startloadint;


    GameObject player;
    ItemManage ItemManager;
    EventManage EventManager;
    GuideText Guide;
    public static SaveDataManage instance;
    bool isLoading = false;


    AudioClip save;
    AudioClip fail;
    AudioSource SESource;


    //[HideInInspector] public PlayerData data;     // json変換するデータのクラス

    // Start is called before the first frame update
    void Awake()
    {
        Application.targetFrameRate = 60;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            ItemManager = ItemManage.instance;
            player = GameObject.FindWithTag("Player");
            EventManager = GameObject.Find("EventManager").GetComponent<EventManage>();
            Guide = GameObject.Find("Guide").GetComponent<GuideText>();
            saveSlot[0] = new PlayerData();
            saveSlot[1] = new PlayerData();
            saveSlot[2] = new PlayerData();



            //ここで、Data1,2,3にデータを入れる(ロードする)
            LoadDataGameFirst();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
            else
            {
                Destroy(gameObject);  // 既にインスタンスがあるなら自分を破棄する
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        
        
    }
    private void Start()
    {
        save = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[7];
        fail = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[9];
        SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();

    }
    public void Attach()
    {
        player = GameObject.FindWithTag("Player");
    }

    


    // Update is called once per frame
    void Update()
    {

    }


    //以下、セーブに関する関数----------------------------------------------------------------------------
    public void SaveData(PlayerData data,int slot)
    {
        string filename = $"save_slot{slot}.json";  // 例: save_slot1.json
        string path = Path.Combine(Application.persistentDataPath, filename);

        string json = JsonUtility.ToJson(data);
        using (StreamWriter wr = new StreamWriter(path, false))
        {
            wr.WriteLine(json);
        }
        //以下でアイテムセーブ
        string filename_I = $"saveItem_slot{slot}.json";  // 例: save_slot1.json
        string path_I = Path.Combine(Application.persistentDataPath, filename_I);

        
        ItemData saveItem = ItemManager.GetComponent<ItemManage>().nowitem;
        string json_I = JsonUtility.ToJson(saveItem);
        using (StreamWriter wr = new StreamWriter(path_I, false))
        {
            wr.WriteLine(json_I);
        }
        //以下でフラグセーブ
        string filename_event = $"saveEvent_slot{slot}.json";  // 例: save_slot1.json
        string path_event = Path.Combine(Application.persistentDataPath, filename_event);


        EventFlag saveevent = EventManager.GetComponent<EventManage>().nowflag;
        string json_event = JsonUtility.ToJson(saveevent);
        using (StreamWriter wr = new StreamWriter(path_event, false))
        {
            wr.WriteLine(json_event);
        }
    }
    public void SaveData1() => SaveDataBySlot(0);
    public void SaveData2() => SaveDataBySlot(1);
    public void SaveData3() => SaveDataBySlot(2);
    public void SaveDataBySlot(int slot)
    {
        //現在位置を保存
        PlayerPosToNowdata();
        //json に書き込み
        SaveData(nowdata, slot);

        //メモリ上の Data[] に反映
        saveSlot[slot] = new PlayerData(nowdata);

        //UI 更新
        GetComponent<SaveLoadtextChange>().SaveOpen();

        //SE
        SESource.PlayOneShot(save);

        //ガイド保存
        Guide.SaveTextN(slot);
    }


    public void PlayerPosToNowdata()
    {
        nowdata.pos_x=player.transform.position.x;
        nowdata.pos_z=player.transform.position.z;
    }




    //以下、ロードに関する関数----------------------------------------------------------------------------



    // ゲーム起動時に必ず最初に呼ばれるロード処理
    // スロット情報の読み込み → 現在データ決定 の順序
    public void LoadDataGameFirst()
    {
        startloadint = PlayerPrefs.GetInt("LoadDataNumber", 0);

        // 3スロットを順番にロード
         LoadSlotPreview();

        // 最後に現在のスロットを nowdata に反映
        if (startloadint > 0)
        {
            LoadPlayerData(startloadint - 1);
            Guide.LoadTextN(startloadint-1);
        }
            

        else
            InitNewGameData();//はじめから　の場合
    }
    void InitNewGameData()
    {
        nowdata = new PlayerData();
        nowdata.level = 1;
        nowdata.HP = 30;
        nowdata.MP = 8;
        nowdata.placeN = "始まりの森";
        nowdata.SceneN = "SampleScene";
        nowdata.pos_x = 0;
        nowdata.pos_z = -24;
        nowdata.money = 50;
        nowdata.girl = false;
        nowdata.girl_fight = false;
        nowdata.G_level = 1;
        nowdata.G_HP = 25;
        nowdata.G_MP = 10;

        //アイテム
        ItemManager.nowitem = new ItemData();
        ItemManager.SetItem();
        //イベント
        EventManager.nowflag = new EventFlag();
        EventManager.nowflag.itemflag = new bool[1];
        EventManager.nowflag.eventflag1 = new bool[50];
    }
    void LoadSlotPreview()
    {
        for (int i = 0; i < SLOT_COUNT; i++)
        {
            string path = Path.Combine(
                Application.persistentDataPath,
                $"save_slot{i}.json"
            );

            if (File.Exists(path))
            {
                saveSlot[i] = JsonUtility.FromJson<PlayerData>(
                    File.ReadAllText(path)
                );
            }
            else
            {
                saveSlot[i] = null;
            }
        }
    }
        private void LoadPlayerData(int slot)
    {
        string savePath = Path.Combine(Application.persistentDataPath, $"save_slot{slot}.json");
        string itemPath = Path.Combine(Application.persistentDataPath, $"saveItem_slot{slot}.json");
        string eventPath = Path.Combine(Application.persistentDataPath, $"saveEvent_slot{slot}.json");

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            saveSlot[slot] = JsonUtility.FromJson<PlayerData>(json);
            nowdata = new PlayerData(saveSlot[slot]);
        }
        // アイテム
        if (File.Exists(itemPath))
            ItemManager.nowitem = JsonUtility.FromJson<ItemManage.ItemData>(File.ReadAllText(itemPath));


        // イベントフラグ
        if (File.Exists(eventPath))
            EventManager.nowflag = JsonUtility.FromJson<EventManage.EventFlag>(File.ReadAllText(eventPath));

        SceneManager.LoadScene(nowdata.SceneN);

    }

    public void LoadButton1() => StartLoad(0);
    public void LoadButton2() => StartLoad(1);
    public void LoadButton3() => StartLoad(2);

    // ロード開始のエントリポイント
    public void StartLoad(int number)
    {
        if (saveSlot[number] == null)
        {
            SESource.PlayOneShot(fail);
            return;
        }

        PlayerPrefs.SetInt("LoadDataNumber", number + 1);
        Time.timeScale = 1;

        isLoading = true;

        StartCoroutine(Load_sceneChange());
    }
    public void Load_sceneReset()
    {

        
        LoadDataGameFirst();
        SceneManager.LoadScene(nowdata.SceneN);
        

    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!isLoading)
        {
           
            return; // ロード以外のシーン遷移は無視
            
        }

        isLoading = false; // フラグ解除

        Attach();
        SetPlayerPos();

        int num = PlayerPrefs.GetInt("LoadDataNumber", 0) - 1;
        if (num >= 0)
        {
            Guide.LoadTextN(num);
        }

        StartCoroutine(Back());
    }

    // ロード時のフェード演出
    // フェード完了後に Load_sceneReset を呼ぶ前提
    IEnumerator Load_sceneChange()
    {
        GetComponent<SaveLoadtextChange>().BlackImageOn();
        yield return null;
        GameObject image = GameObject.Find("blackimage");
        image.SetActive(true);
        SESource.PlayOneShot(SESource.gameObject.GetComponent<SEManager>().se[13]);
        Image fadeout = image.GetComponent<Image>();
        Color color = fadeout.color;
        float time = 0f;
        while (time < 1)
        {
            time += Time.deltaTime;
            float alpha = fadeout.color.a + 2 * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // 最後に完全な黒で止めておく
        fadeout.color = new Color(color.r, color.g, color.b, 1f);
        yield return new WaitForSeconds(0.3f);
        GameObject.Find("Audio Source_BGM").GetComponent<AudioSource>().clip = null;
        Load_sceneReset();
    }

    public void FadeIn()
    {
        StartCoroutine(Back());
        Debug.Log("フェードイン");
    }
  
    IEnumerator Back()
    {
        GameObject image = GameObject.Find("blackimage");
        Image fadeout = image.GetComponent<Image>();
        Color color = fadeout.color;
        fadeout.color = new Color(color.r, color.g, color.b, 1f);
        yield return new WaitForSeconds(0.2f);
        float time = 0f;
        while (time < 1)
        {
            time += Time.deltaTime;
            float alpha = fadeout.color.a - 1.5f * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        fadeout.color = new Color(color.r, color.g, color.b, 0f);
    }
    

    public void SetPlayerPos()
    {
        player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("プレイヤーが見つかりませんでした");
            return;
        }
        Vector3 newPos = new Vector3(nowdata.pos_x, 0.1f, nowdata.pos_z);
        Debug.Log($"SetPlayerPos: 設定する位置 = {newPos}");
        player.transform.position = newPos;
    }

}
