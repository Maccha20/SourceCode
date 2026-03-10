using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PatternManager1 : MonoBehaviour
{
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;
    public GameObject enemy4;

    [SerializeField]
    GameObject[] Izime;
    [SerializeField]
    GameObject[] Yopparai;
    [SerializeField]
    GameObject[] enemy_tenzyou;
    [SerializeField]
    GameObject[] enemy_tika;

    Vector3 position1 = new Vector3(-2.7f, 0f, -6.04f);
    Vector3 position2 = new Vector3(0,0,-6.04f);
    Vector3 position3 = new Vector3(2.7f, 0, -6.04f);

    Vector3 position4 = new Vector3(-2, 0, -6.04f);
    Vector3 position5 = new Vector3(2f, 0, -6.04f);

    public GameObject commandW;
    public GameObject friendW;
    public GameObject firsttextw;
    public GameObject BattleDataManager;
    public Text firstT;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Setenemy1(int pattern)
    {
        
        switch (pattern)
        {
            case 1: Set1(); break;
            case 2: Set2(); break;
            case 3: Set3(); break;
            case 4: Set4(); break;
            case 5: Set5();break;
        }

    }
    public void Setenemy2(int pattern)//天上層
    {

        switch (pattern)
        {
            case 1: Set6(); break;
            case 2: Set7(); break;
            case 3: Set7(); break;
            case 4: Set7(); break;
        }

    }
    public void Setenemy3(int pattern)//地上層 1
    {

        switch (pattern)
        {
            case 1: Set10(); break;
            case 2: Set11(); break;
            case 3: Set11(); break;
        }

    }
    public void Setenemy4(int pattern)//地上層 2
    {

        switch (pattern)
        {
            case 1: Set12(); break;
            case 2: Set12(); break;
            
        }

    }
    public void Setenemy19()
    {
        GameObject newEnemy = Instantiate(enemy4, position4 ,enemy4.transform.rotation);
        newEnemy.name = "ロボット1";
        newEnemy = Instantiate(enemy4, position5 , enemy4.transform.rotation);
        newEnemy.name = "ロボット2";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("enemy1の群れ"));
    }
    public void Setenemy20()
    {
        GameObject newEnemy = Instantiate(Izime[0], position1 + new Vector3(0, 0f, 0), Izime[0].transform.rotation);
        newEnemy.name = "いじめっ子1";
        newEnemy = Instantiate(Izime[1], position2 + new Vector3(0, 0f, 0), Izime[1].transform.rotation);
        newEnemy.name = "いじめっ子2";
        newEnemy = Instantiate(Izime[2], position3 + new Vector3(0, 0f, 0), Izime[2].transform.rotation);
        newEnemy.name = "いじめっ子3";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 3;
        StartCoroutine(FirstText("いじめっ子たち"));
    }
    public void Setenemy21()
    {
        GameObject newEnemy = Instantiate(Yopparai[0], position4 , Yopparai[0].transform.rotation);
        newEnemy.name = "酔っ払い1";
        newEnemy = Instantiate(Yopparai[1], position5 , Yopparai[1].transform.rotation);
        newEnemy.name = "酔っ払い2";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("酔っ払いたち"));
    }
    public void Setenemy22()
    {
        GameObject newEnemy = Instantiate(enemy1, position2 + new Vector3(0, 0.5f, 0), Quaternion.identity);
        newEnemy.name = "ロボット";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 1;
        StartCoroutine(FirstText("ロボット"));

    }
    void Set1()
    {
        GameObject newEnemy = Instantiate(enemy1, position1, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)A";
        newEnemy = Instantiate(enemy1, position2, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)B";
        newEnemy=Instantiate(enemy1, position3, enemy1.transform.rotation);
        newEnemy.name= "フェルフラワ(赤)C";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 3;
        StartCoroutine(FirstText("フェルフラワ(赤)の群れ"));
    }
    void Set2()
    {
        GameObject newEnemy=Instantiate(enemy1, position4, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)A";
        newEnemy = Instantiate(enemy1, position5, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)B";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("フェルフラワ(赤)の群れ"));
    }
    void Set3()
    {
        GameObject newEnemy = Instantiate(enemy2, position4, enemy2.transform.rotation);
        newEnemy.name = "フェルフラワ(青)A";
        newEnemy = Instantiate(enemy2, position5, enemy2.transform.rotation);
        newEnemy.name = "フェルフラワ(青)B";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("フェルフラワ(青)の群れ"));
    }
    void Set4()
    {
        GameObject newEnemy = Instantiate(enemy1, position1, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)A";
        newEnemy = Instantiate(enemy2, position2, enemy2.transform.rotation);
        newEnemy.name = "フェルフラワ(青)";
        newEnemy = Instantiate(enemy1, position3, enemy1.transform.rotation);
        newEnemy.name = "フェルフラワ(赤)B";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 3;
        StartCoroutine(FirstText("フェルフラワ(赤)たち"));
    }
    void Set5()
    {
        GameObject newEnemy = Instantiate(enemy3, position2, enemy3.transform.rotation);
        newEnemy.name = "フェルフラワ(黄)";
        StartCoroutine(FirstText("フェルフラワ(黄)"));
    }
    //---------------以下天上
    void Set6()
    {
        GameObject newEnemy = Instantiate(enemy_tenzyou[0], position1, enemy_tenzyou[0].transform.rotation);
        newEnemy.name = "ロボット1号A";
        newEnemy = Instantiate(enemy_tenzyou[0], position2, enemy_tenzyou[0].transform.rotation);
        newEnemy.name = "ロボット1号B";
        newEnemy = Instantiate(enemy_tenzyou[0], position3, enemy_tenzyou[0].transform.rotation);
        newEnemy.name = "ロボット1号C";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 3;
        StartCoroutine(FirstText("ロボット1号の群れ"));
    }
    public void Set7()
    {
        GameObject newEnemy = Instantiate(enemy_tenzyou[1], position4, enemy_tenzyou[1].transform.rotation);
        newEnemy.name = "ロボット2号A";
        newEnemy = Instantiate(enemy_tenzyou[1], position5, enemy_tenzyou[1].transform.rotation);
        newEnemy.name = "ロボット2号B";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("ロボット2号の群れ"));
    }
    void Set8()
    {

    }
    void Set9()
    {

    }
    void Set10()
    {
        GameObject newEnemy = Instantiate(enemy_tika[0], position4, enemy_tika[0].transform.rotation);
        newEnemy.name = "ロックン";
        newEnemy = Instantiate(enemy_tika[0], position5, enemy_tika[0].transform.rotation);
        newEnemy.name = "ロックン";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("ロックンの群れ"));
    }
    void Set11()
    {
        GameObject newEnemy = Instantiate(enemy_tika[0], position2, enemy_tika[0].transform.rotation);
        newEnemy.name = "ロックン";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 1;
        StartCoroutine(FirstText("ロックン"));
    }
    void Set12()
    {
        GameObject newEnemy = Instantiate(enemy_tika[1], position4 + new Vector3(0, 0.75f, 0), enemy_tika[1].transform.rotation);
        newEnemy.name = "ねこどらA";
        newEnemy = Instantiate(enemy_tika[1], position5 + new Vector3(0, 0.75f, 0), enemy_tika[1].transform.rotation);
        newEnemy.name = "ねこどらB";
        BattleDataManager.GetComponent<BattleDataManager>().enemyamount = 2;
        StartCoroutine(FirstText("ねこどらの群れ"));
    }
    private IEnumerator FirstText(string monster)
    {
        yield return new WaitForSeconds(0.5f);
        firsttextw.SetActive(true);
        if(PlayerPrefs.GetInt("Areanumber", 0) == 19)
        {
            firstT.GetComponent<Text>().text = "ロボットたちはこちらの動きに気づいていない。";
        }
        else
        {
            firstT.GetComponent<Text>().text = monster + "が現れた！！";
        }

        yield return new WaitForSeconds(1.5f); 
        firsttextw.SetActive(false);
        commandW.SetActive(true);
        friendW.SetActive(true);
        //ここで、BattleDataManagerの、今いる味方のimageセットの関数を呼ぶ。
        BattleDataManager.GetComponent<BattleDataManager>().SetImage();
    }
}
