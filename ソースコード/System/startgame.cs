using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class startgame : MonoBehaviour
{
    /// タイトル画面用のゲーム開始／ロード管理クラス
    /// ・セーブデータの存在確認と読み込み
    /// ・ロードウィンドウの表示制御
    /// ・新規開始／ロード開始のシーン遷移
    /// ・フェードアウト演出の制御

    public GameObject LoadW;
    public GameObject image;

    public GameObject[] Llevelt = new GameObject[3];


    public GameObject[] LPlaceN = new GameObject[3];

    PlayerData[] Data = new PlayerData[3];
    AudioSource se;
    AudioClip start;
    AudioClip back;
    AudioClip book;

    bool loadopenflag;
    public class PlayerData //
    {
        public int level;
        //public int HP;
        //public int MP;

        public float pos_x;
        public float pos_z;     //セーブ時点での座標を記録

        //public int eventflag;
        public string placeN;
        public string SceneN;
        //public int mapNum;
    }
    // Start is called before the first frame update
    void Start()
    {
        loadopenflag = false;
        Data[0] = new PlayerData();
        Data[1] = new PlayerData();
        Data[2] = new PlayerData();
        for (int slot = 0; slot < 3; slot++)
        {
            string filename = $"save_slot{slot}.json";
            string path = Path.Combine(Application.persistentDataPath, filename);

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                Data[slot] = JsonUtility.FromJson<PlayerData>(json);

            }
        }
        se=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        start = se.gameObject.GetComponent<SEManager>().se[11];
        back = se.gameObject.GetComponent<SEManager>().se[9];
        book= se.gameObject.GetComponent<SEManager>().se[15];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X)&&loadopenflag)
        {
            LoadW.SetActive(false);
            se.PlayOneShot(book);
        }
    }
    public void StartFirst()
    {
        SceneMove(0);
    }
    public void LoadOpen()
    {
        image.SetActive(false);
        LoadW.SetActive(true);
        loadopenflag=true;
        se.PlayOneShot(book);
        for (int i=0; i<Data.Length; i++)
        {
            if (Data[i].level != 0)
            {
                Llevelt[i].GetComponent<Text>().text = "Level : " + Data[i].level.ToString();
                LPlaceN[i].GetComponent<Text>().text = Data[i].placeN;
            }
            else
            {
                Llevelt[i].GetComponent<Text>().text = "";
                LPlaceN[i].GetComponent<Text>().text = "No Data";
            }
        }


    }
    public void LoadB1()
    {
        if(Data[0].level != 0)
        {
            SceneMove(1);
        }
        else
        {
            se.PlayOneShot(back);
        }

    }
    public void LoadB2()
    {
        if (Data[1].level != 0)
        {
            SceneMove(2);
        }
        else
        {
            se.PlayOneShot(back);
        }
    }
    public void LoadB3()
    {
        if (Data[2].level != 0)
        {
            SceneMove(3);
        }
        else
        {
            se.PlayOneShot(back);
        }
    }
    
    void SceneMove(int loadnumber)
    {
        StartCoroutine(SceneMove2(loadnumber));
    }
    IEnumerator SceneMove2(int loadnumber)
    {
        yield return null;
        image.SetActive(true);
        se.PlayOneShot(start);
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
        GameObject canvas = GameObject.Find("Canvas");
        if(canvas != null )
        {
            Destroy(canvas);
            Destroy(GameObject.Find("ItemManager"));
            Destroy(GameObject.Find("EncountManager"));
            Destroy(GameObject.Find("EventManager"));
            Destroy(GameObject.Find("MessageManager"));
            Destroy(GameObject.Find("SaveManager"));
            Destroy(GameObject.Find("AllButtonDark"));

        }
        yield return new WaitForSeconds(0.3f);
        PlayerPrefs.SetInt("LoadDataNumber", loadnumber);
        SceneManager.LoadScene("forest1");

    }
}
