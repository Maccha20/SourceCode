using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EncountManage : MonoBehaviour
{
    // Start is called before the first frame update

    private int e_point=0;
    private int Encount=100;
    GameObject savemanager;
  

    public GameObject EncountAnime;
    public static EncountManage instance;

    AudioSource SEsource;
    AudioClip EncountSE;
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
        savemanager = GameObject.Find("SaveManager");
        SEsource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        EncountSE = SEsource.GetComponent<SEManager>().se[16];

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void E_pointPlus(int AreaN)
    {
        int rand = Random.Range(0, 8);
        e_point += rand;
        if (e_point >= Encount)
        {

            Encounting(AreaN);
        }
    }
    public void Encounting(int AreaN)
    {
        GameObject.FindWithTag("Player").GetComponent<talkPlayer>().LockTalking();
        //エンカウントのため、シーンセーブをする。また、現在のステータスをゲット。
        savemanager.GetComponent<SaveDataManage>().PlayerPosToNowdata();//現在位置だけとりあえずセット
        PlayerPrefs.SetInt("Areanumber", AreaN);
        //PlayerPrefs.SetInt("battle", 1);//戻ってきたときに、データを更新するためのフラグ
        Debug.Log("エンカウントした！");
        e_point = 0;
        //ここで、エンカウントの演出を入れる
        StartCoroutine(EN_effect());
    }
    public void ChangeEncount(int tmp)
    {
        Encount = tmp;
    }
    private IEnumerator EN_effect()
    {
        EncountAnime.SetActive(true);
        SEsource.PlayOneShot(EncountSE);
        yield return new WaitForSeconds(0.5f);
        GameObject.Find("guidetext").SetActive(false);
        SceneManager.LoadScene("Battle");//ここでシーン移動
        yield return new WaitForSeconds(0.2f);
        EncountAnime.SetActive(false);

    }
    public void Boss1()
    {
        savemanager.GetComponent<SaveDataManage>().PlayerPosToNowdata();//現在位置だけとりあえずセット
        GameObject.Find("guidetext").SetActive(false);
        StartCoroutine(EN_effect_Boss(1));
    }
    public void Boss2()
    {
        savemanager.GetComponent<SaveDataManage>().PlayerPosToNowdata();//現在位置だけとりあえずセット
        GameObject.Find("guidetext").SetActive(false);
        StartCoroutine(EN_effect_Boss(2));
    }
    public void Boss3()
    {
        savemanager.GetComponent<SaveDataManage>().PlayerPosToNowdata();//現在位置だけとりあえずセット
        GameObject.Find("guidetext").SetActive(false);
        StartCoroutine(EN_effect_Boss(3));
    }
    public void Boss4()
    {
        savemanager.GetComponent<SaveDataManage>().PlayerPosToNowdata();//現在位置だけとりあえずセット
        GameObject.Find("guidetext").SetActive(false);
        StartCoroutine(EN_effect_Boss(4));
    }
    private IEnumerator EN_effect_Boss(int number)
    {
        EncountAnime.SetActive(true);
        SEsource.PlayOneShot(EncountSE);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("Boss"+number);//ここでシーン移動
        yield return new WaitForSeconds(0.2f);
        EncountAnime.SetActive(false);
    }
}
