using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.UI;

public class BattleDataManager : MonoBehaviour
{
    /// 戦闘シーン全体を制御するマネージャ
    /// 戦闘開始時の敵／背景／BGM設定
    /// 味方の行動選択フェーズ管理
    /// 行動順（素早さ）ソートと実行
    /// 勝利／敗北処理とシーン遷移
    string chara1name = "ねこ";
    string chara2name = "女の子";

    // Start is called before the first frame update
    private int Areanumber;//エンカウントエリア識別番号
    private int pattern; // 敵編成パターン番号
    PatternManager1 patternM;
    public int friendamount;//味方の人数
    public int friendcount;// 現在コマンド選択中の味方番号
    public bool isPaused = true;// コマンド選択や行動終了待ち用フラグ
    public bool waitskip;
   
    public GameObject chara1;//主人公
    public GameObject chara2;//女の子

    public int enemyamount;//敵の数。
    private Coroutine currentCoroutine;
    private Coroutine deleteCoroutine;

    public GameObject nowSelectActPlayer; // 現在行動選択中のキャラ
    public GameObject outline1; // 主人公のアウトライン
    public GameObject outline2;//女の子の
    public CommandButton CB;
    public GameObject AllbuttonD;
    public int step;
    public Button_Light3 AttackButton;
    GameObject canvas;
    SceneBGM bgm;
    public Renderer plane;
    public GameObject[] Background;//背景
    public Material[] Plane;//　地面

    public AudioSource BGMsource;
    public AudioClip[] BGMClip;

    AudioSource se;
    AudioClip back; //前の選択に戻る際のSE

    bool isPausedG;

    public GameObject GameOverFade; 

    public GameObject MahouBlock;//ボス4にて使用(魔法禁止の際)

    bool girlfight;
   
    GuideText GuideText;
    void Start()
    {

        canvas = GameObject.Find("Canvas");
        canvas.GetComponent<Menue>().battle = true;
        waitskip = false;
        CB=this.GetComponent<CommandButton>();
        patternM = GameObject.Find("PatternManage_1").GetComponent<PatternManager1>();
        GuideText = GameObject.Find("Guide").GetComponent<GuideText>();

        //BGM設定
        bgm = GameObject.Find("Audio Source_BGM").GetComponent<SceneBGM>();
        bgm.SetAudio();
        BGMsource.volume= PlayerPrefs.GetFloat("bgmV", 0.7f);
        //SE設定
        se = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        back = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[9];

        if(SceneManager.GetActiveScene().name == "Battle")
        {
            Areanumber = PlayerPrefs.GetInt("Areanumber", 0);
            Debug.Log("エリア番号は: " + Areanumber);
            /*----------------------------------
             1: 地上層
             2: 地下層（茶ネコ戦前）
             ---------------------------------*/

            switch (Areanumber)
            {
                case 1: //地上層
                    pattern = UnityEngine.Random.Range(1, 6); //1から5の5通り
                    SetupArea(0, 0, 0, () => patternM.Setenemy1(pattern));
                    break;
                case 2://地下層１
                    pattern = UnityEngine.Random.Range(1, 4); //1から3の3通り
                    SetupArea(1, 1, 1, () => patternM.Setenemy3(pattern));
                    break;
                case 3://天上層
                    pattern = UnityEngine.Random.Range(1, 5); //6から9の4通り
                    SetupArea(0, 2, 2, () => patternM.Setenemy2(pattern));
                    break;
                case 4://地下層2
                    pattern = UnityEngine.Random.Range(1, 3); //1から2の2通り
                    SetupArea(1, 1, 1, () => patternM.Setenemy4(pattern));
                    break;

                case 19:
                    SetupArea(1, 1, 1, () => patternM.Setenemy19());
                    break;
                case 20:
                    SetupArea(1, 1, 1, () => patternM.Setenemy20());
                    break;
                case 21:
                    SetupArea(1, 1, 1, () => patternM.Setenemy21());
                    break;
                case 22:
                    SetupArea(1, 1, 1, () => patternM.Setenemy22());
                    break;
                case 23://ロボットから逃げて、追いつかれた時の戦闘。
                    SetupArea(0,2,2, () => patternM.Set7());
                    break;
            }

        }
        else if(SceneManager.GetActiveScene().name == "Boss4")
        {
            StartCoroutine(FirstAttack());
        }
        else
        {
            StartCoroutine(FirstText());
        }

    }
    void SetupArea(int bgIndex, int planeIndex, int bgmIndex, System.Action setEnemyAction)
    {
        // 背景と床の設定
        Background[bgIndex].SetActive(true);
        plane.material = Plane[planeIndex];

        // BGMの設定と再生
        BGMsource.clip = BGMClip[bgmIndex];
        BGMsource.Play();

        // 敵のセット
        setEnemyAction?.Invoke();

    }
    // Update is called once per frame
    void Update()
    {
        //Xキーもしくは右クリックで戻る
        if (Input.GetKeyDown(KeyCode.X)|| Input.GetMouseButtonDown(1))
        {
            if (step == 1 && friendcount >= 2)
            {
                friendcount -= 2;
                CB.ResetButton();
                CB.AllchoosingEnd();
                CB.B_ItemManager.GetComponent<BattleItemManage>().ResetReserve();
                deleteCoroutine = currentCoroutine;
                currentCoroutine = StartCoroutine(Battle_SelectAct());
                se.PlayOneShot(back);
                StopCoroutine(deleteCoroutine);
            }
            else if(step == 2)
            {
                friendcount -= 1;
                CB.friendW.SetActive(true);
                CB.MahouW1.SetActive(false);
                CB.MahouW2.SetActive(false);
                CB.ResetButton();
                CB.AllchoosingEnd();
                se.PlayOneShot(back);
                if (friendcount == 0)
                {
                    CB.B_ItemManager.GetComponent<BattleItemManage>().ResetReserve();
                }

                deleteCoroutine = currentCoroutine;
                currentCoroutine = StartCoroutine(Battle_SelectAct());
                StopCoroutine(deleteCoroutine);
            }

        }
        if (Input.GetMouseButtonDown(0))
        {
            isPausedG = false;
        }
    }

    public void SetImage() 
    {
        
        SaveDataManage svmn=GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        girlfight = svmn.nowdata.girl_fight;
        if(svmn.nowdata.girl == true){
            friendamount = 2;
            chara2.SetActive(true);
        }
        else
        {
            friendamount = 1;
            chara2.tag = "Untagged";
        }
        friendcount = 0;
        currentCoroutine = StartCoroutine(Battle_SelectAct());

    }

    /// 味方の行動選択フェーズ
    /// friendcount を進めながら順にコマンド選択
    /// 選択が終わると Battle_SelectAct2 に遷移
    IEnumerator Battle_SelectAct()
    {
       
        isPaused = true;
        int tmp=0;
        if (!girlfight&&friendcount==1&&friendamount==2)
        {
            tmp = 1;
        }

        friendcount++;
        if (friendcount > friendamount-tmp)
        {
            StartCoroutine(Battle_SelectAct2());
            Debug.Log("コマンド決定！");
            yield break;
        }
        else
        {
            step = 1;
            outline1.SetActive(false);
            outline2.SetActive(false);
            switch (friendcount)
            {
                case 1: nowSelectActPlayer = GameObject.Find(chara1name); outline1.SetActive(true); break;
                case 2: nowSelectActPlayer = GameObject.Find(chara2name); outline2.SetActive(true); break;
            }
            if (nowSelectActPlayer.tag != "Friend")
            {
                outline1.SetActive(false);
                outline2.SetActive(false);
                CB.commandB.SetActive(false);
                CB.text.SetActive(true);
                CB.TextChange("");
    
                currentCoroutine = StartCoroutine(Battle_SelectAct());
                yield break;
            }

            CB.text.SetActive(false);
            CB.commandB.SetActive(true);


            //たたかうボタンを光らせる。            
            AttackButton.ShineB();
            CB.command = "attack";

            //ボス戦4で、魔法を封じられているかチェック
            if (SceneManager.GetActiveScene().name == "Boss4")
            {
                if (nowSelectActPlayer.GetComponent<PlayerStatus>().gankouturn > 0)
                {
                    MahouBlock.SetActive(true);
                }
                else
                {
                    MahouBlock.SetActive(false);
                }
            }
                

            while (isPaused) yield return null; // 行動が選択されるまで待機
            outline1.SetActive(false);
            outline2.SetActive(false);

            
            currentCoroutine=StartCoroutine(Battle_SelectAct());
            yield break;
        }
        
    }

    /// 行動実行フェーズ
    /// 味方と敵の素早さ順に行動
    /// 全行動終了後、再び選択フェーズへ戻る
    IEnumerator Battle_SelectAct2()
    {
        step = 3;
        isPaused = true;
        GameObject[] friends;
        friends = GameObject.FindGameObjectsWithTag("Friend");
        foreach (GameObject obj in friends)
        {
            if (obj.name == chara1name)
            {
                obj.GetComponent<PlayerStatus>().Moving();
            }
            else 
            {
                if (girlfight)
                {
                    obj.GetComponent<GirlStatus>().Moving();
                }
                
            }
        }
        GameObject[] enemies;
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        //敵のスクリプトに行動設定
        foreach (GameObject obj in enemies)
        {
            obj.GetComponent<EnemyStatus>().Act();
        }
        //敵味方の素早さをソート
        List<Tuple<GameObject, float>> objectList = new List<Tuple<GameObject, float>>();
        chara1 = GameObject.Find(chara1name);
        float value = chara1.GetComponent<PlayerStatus>().BattleStatus.speed;
        if (chara1.tag == "Friend")
        {
            objectList.Add(new Tuple<GameObject, float>(chara1, value));
        }
        
        if (chara2.tag=="Friend")
        {
            
            value = chara2.GetComponent<GirlStatus>().BattleStatus.speed;
            objectList.Add(new Tuple<GameObject, float>(chara2, value));
        }

        foreach (GameObject obj in enemies)
        {

            value = obj.GetComponent<EnemyStatus>().status.speed;
            objectList.Add(new Tuple<GameObject, float>(obj, value));
        }

        objectList.Sort((a, b) => b.Item2.CompareTo(a.Item2));
        foreach (var item in objectList)
        {
            Debug.Log(item.Item1.name + "のターン");
            waitskip = false;
            //ここで順次行動関数呼び出し
            if (item.Item1==chara1)//プレイヤー側のキャラなら
            {
                item.Item1.GetComponent<PlayerStatus>().isPaused = false;
                isPaused = true;//プレイヤーの行動終わるまで待機
                while (isPaused) yield return null;
                if (waitskip == false)
                {
                    yield return new WaitForSeconds(1.2f);
                }

            }
            else if (item.Item1==chara2)
            {
                if (girlfight)
                {
                    item.Item1.GetComponent<PlayerStatus>().isPaused = false;
                    isPaused = true;//プレイヤーの行動終わるまで待機
                    while (isPaused) yield return null;
                    if (waitskip == false)
                    {
                        yield return new WaitForSeconds(1.2f);
                    }
                }
                else
                {
                    if (chara2.tag != "Friend_defeated")
                    {
                        CB.TextChange("女の子は、体がすくんでうごけない...!");
                        yield return new WaitForSeconds(1.2f);
                    }
                 
                }
           
            }
            else
            {
                item.Item1.GetComponent<EnemyStatus>().isPaused = false;
                isPaused = true;
                while (isPaused) yield return null;
                if (waitskip == false)
                {
                    yield return new WaitForSeconds(1f);
                }


            }
        }
        //味方のバフデバフ終了判定
        friends = GameObject.FindGameObjectsWithTag("Friend");
        if (friends == null)
        {
            Debug.Log("全滅してます");
            yield break;
        }
        foreach (GameObject obj in friends)
        {

            obj.GetComponent<PlayerStatus>().bafuturn -= 1;
            obj.GetComponent<PlayerStatus>().gankouturn -= 1;
            obj.GetComponent<PlayerStatus>().konnrannturn -= 1;
            if (obj.GetComponent<PlayerStatus>().bafuturn == 0)
            {
                if (obj.GetComponent<PlayerStatus>().bafutype == "power")
                {
                    CB.TextChange(obj.name + "の攻撃力がもとに戻った！");
                    yield return new WaitForSeconds(1f);

                }

                obj.GetComponent<PlayerStatus>().bafutype = null;


            }
            else if (obj.GetComponent<PlayerStatus>().gankouturn == 0)
            {
                CB.TextChange(obj.name + "は眼光の支配から逃れた！");
                yield return new WaitForSeconds(1f);

            }
            else if (obj.GetComponent<PlayerStatus>().konnrannturn == 0)
            {
                CB.TextChange(obj.name + "は正気を取り戻した！");
                obj.GetComponent<PlayerStatus>().konnrann = false;
                yield return new WaitForSeconds(1f);

            }


        }
        //敵(ボス1,2)のバフデバフ判定
        string SceneName= SceneManager.GetActiveScene().name;
        if(SceneName!="Battle")
        {
             EnemyStatus enemy = GameObject.FindWithTag("Enemy").GetComponent<EnemyStatus>();
            if (SceneName == "Boss2")
            {
                if (enemy.bafuturn > 0)
                {
                    enemy.bafuturn -= 1;

                }
                if (enemy.bafuturn == 0 && enemy.bafu != 0)
                {

                    CB.TextChange(enemy.name + "の精神統一の効果が切れた");
                    yield return new WaitForSeconds(0.8f);

                    enemy.bafu = 0;

                }
            }

            if (enemy.debafuturn > 0)
            {
                enemy.debafuturn -= 1;
                if (enemy.debafuturn == 0)
                {
                    if (enemy.ikaku)
                    {
                        CB.TextChange(enemy.name + "の攻撃力がもとに戻った！");
                        enemy.ikaku = false;
                        enemy.status.power = enemy.data.power;
                        yield return new WaitForSeconds(0.8f);
                    }

                }
            }

        }
      

        friendcount = 0;
        CB.ResetButton();
        CB.B_ItemManager.GetComponent<BattleItemManage>().ResetReserve();
        AllbuttonD.GetComponent<ALL_ButtonDark>().AllbuttonDark();
        
        currentCoroutine = StartCoroutine(Battle_SelectAct());
        yield break;

    }

    //敵の通常攻撃処理
    IEnumerator E_Attack(int power,GameObject E)
    {
        
        GameObject[] friends;
        friends = GameObject.FindGameObjectsWithTag("Friend");
        int index = UnityEngine.Random.Range(0, friends.Length); // 0以上 friends.Length 未満
        GameObject randomFriend = friends[index];
        switch (SceneManager.GetActiveScene().name)
        {
            case "Boss1":
                CB.TextChange(E.name + "が" + randomFriend.name + "をひっかいた！");
                break;
            case "Boss2":
                CB.TextChange(E.name + "のハンマー攻撃！！");
                break;
            case "Boss3":
                CB.TextChange(E.name + "は鋭い爪で攻撃してきた！");
                break;
            case "Boss4":
                CB.TextChange(E.name + "は鋭い爪で攻撃してきた！");
                break;
            default:
                CB.TextChange(E.name + "が" + randomFriend.name + "にこうげき！！");
                break;

        }
       
        yield return new WaitForSeconds(1f);
        randomFriend.GetComponent<PlayerStatus>().DamagedByAttack(E.GetComponent<EnemyStatus>(),(power));
    }
    public void EnemyAttack(int power,GameObject E)
    {
        StartCoroutine(E_Attack(power, E));        
    }

    /// プレイヤー勝利時の処理
    /// ・経験値／お金獲得
    /// ・レベルアップ処理
    /// ・フェードアウト後、元のシーンへ戻る
    public void PlayerWin()
    {
        StartCoroutine(PlayerWin2());
        AudioClip win = GameObject.Find("Audio Source_BGM").GetComponent<SceneBGM>().bgm[4];
        BGMsource.clip = win;
        BGMsource.Play();


    }
    IEnumerator PlayerWin2()
    {
        string name;
        switch (SceneManager.GetActiveScene().name) {
            case "Boss1":
                name = "茶ネコ";
                break;
            case "Boss2":
                name = "赤ネコ";
                break;
            case "Boss3":
                name = "ネコロボ";
                break;
            case "Boss4":
                name = "キュベレ";
                break;
            default:
                name = "モンスター";
                break;
        
        }
        CB.TextChange(name+"に勝利した！！");
        yield return new WaitForSeconds(1.5f);
        GameObject[] enemies;
        enemies = GameObject.FindGameObjectsWithTag("Enemy_defeated");
        int exp = 0;
        int money = 0;
        foreach (GameObject obj in enemies)
        {
            exp += obj.GetComponent<EnemyStatus>().status.dropExp;
            money+= obj.GetComponent<EnemyStatus>().status.dropMoney;
        }
 
        CB.TextChange("それぞれ"+exp+"の経験値を獲得！！");
        //とりあえず主人公だけ！！
        int charalevel=chara1.GetComponent<PlayerStatus>().Win(exp,money);
        int girllevel=0;
        if (chara2.tag == "Friend"||chara2.tag=="Friend_defeated")
        {
            girllevel = chara2.GetComponent<GirlStatus>().Win(exp, money);
        }
        
        yield return new WaitForSeconds(1f);
        CB.TextChange(money+"G手に入れた！！");
        yield return new WaitForSeconds(1f);
        if (charalevel !=0) { //0なら、レベルは上がってない。
            CB.TextChange(chara1.name+"はレベルが" + charalevel+ "に上がった！！");
            yield return new WaitForSeconds(1.2f);
            if (charalevel == 4)
            {
                CB.TextChange(chara1.name + "は\"ひっかく\"を覚えた！！");
                yield return new WaitForSeconds(1.2f);
            }
        }
        if (girllevel != 0)
        { //0なら、レベルは上がってない。
            CB.TextChange(chara2.name + "はレベルが" + girllevel + "に上がった！！");
            yield return new WaitForSeconds(1.2f);
            if (girllevel == 2)
            {
                CB.TextChange(chara2.name + "は\"ファイア\"を覚えた！！");
                yield return new WaitForSeconds(1.2f);
            }

        }
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
        Image fadeout = GameOverFade.GetComponent<Image>();
        Color color = fadeout.color;
        color.a = 0;
        fadeout.color = color;
        float time = 0;
        GameOverFade.SetActive(true);
        while (time < 1)
        {
            time += Time.deltaTime;
            color.a += Time.deltaTime;
            fadeout.color = color;

            yield return null;
        }
        color.a = 1;
        fadeout.color = color;

        //戦闘後、自然にフェードインするために共通Canvasも黒くしておく
        Color color2 = GameObject.Find("blackimage").GetComponent<Image>().color;
        color2.a = 1;

        canvas.GetComponent<Menue>().battle = false;
        Areanumber = PlayerPrefs.GetInt("Areanumber", 0);
        SaveDataManage svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        if (Areanumber== 19)
        {
            PlayerPrefs.SetInt("battle", 2);
        }
        else  if(Areanumber== 20|| Areanumber == 21||Areanumber==22)
        {
            PlayerPrefs.SetInt("battle", 4);
        }
        else if (Areanumber == 23)
        {
            PlayerPrefs.SetInt("chaserobot_fight", 1);
            PlayerPrefs.SetInt("battle", 1);
        }
        else if (SceneManager.GetActiveScene().name == "Boss4")
        {
            PlayerPrefs.SetInt("battle", 3); // ボス撃破フラグ
            svmn.FadeIn();
            GuideText.Guidetext.gameObject.SetActive(true);
            SceneManager.LoadScene("16villageC_elevator2");
            yield break;
        }
        else if (SceneManager.GetActiveScene().name == "Boss2")
        {
            svmn.FadeIn();
            PlayerPrefs.SetInt("battle", 3);//ボス戦2終了後のイベントを呼ぶようにする。
            GuideText.Guidetext.gameObject.SetActive(true);
            SceneManager.LoadScene("11villageB_forest");//移動先シーンは固定
        }
        else if (SceneManager.GetActiveScene().name == "Boss2")
        {
            svmn.FadeIn();
            PlayerPrefs.SetInt("battle", 3);//ボス戦2終了後のイベントを呼ぶようにする。
            GuideText.Guidetext.gameObject.SetActive(true);
            SceneManager.LoadScene("10villageB_r");
        }
     
        else if (SceneManager.GetActiveScene().name == "Boss1")
        {
            PlayerPrefs.SetInt("battle", 2);//ボス戦1終了後のイベントを呼ぶようにする。
            svmn.FadeIn();
            GuideText.Guidetext.gameObject.SetActive(true);
            SceneManager.LoadScene("2elevator_villageA2");//移動先シーンは固定
            yield break;
        }
        else
        {
            PlayerPrefs.SetInt("battle", 1);
            GuideText.Guidetext.gameObject.SetActive(true);
        }

        
        svmn.FadeIn();
        SceneManager.LoadScene(svmn.nowdata.SceneN);

    }
    public void GameOver()
    {
        StartCoroutine(GameOver2());
    }
    IEnumerator GameOver2()
    {
        CB.TextChange("全滅した...");
        yield return new WaitForSeconds(0.8f);
        isPausedG = true;
        while (isPausedG) yield return null;
        Image fadeout= GameOverFade.GetComponent<Image>();
        Color color = fadeout.color;
        color.a = 0;
        fadeout.color = color;
        float time = 0;
        GameOverFade.SetActive(true);
        while (time < 1)
        {
            time += Time.deltaTime;
            color.a += Time.deltaTime ;
            fadeout.color=color;
            
            yield return null;
        }
        color.a = 1;
        fadeout.color = color;
        //ここでシーン移動
        SaveDataManage svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        if (SceneManager.GetActiveScene().name == "Boss4")
        {   
            svmn.nowdata.pos_x = 100.13f;
            svmn.nowdata.pos_z = 47.93f;
        }
        else if (SceneManager.GetActiveScene().name == "Boss3")
        {
            svmn.nowdata.pos_x = 102f;
            svmn.nowdata.pos_z = 50f;
        }
        else if (SceneManager.GetActiveScene().name == "Boss2")
        {
            svmn.nowdata.pos_x = 100f;
            svmn.nowdata.pos_z = 60f;
        }
        else if (SceneManager.GetActiveScene().name == "Boss1")
        {
            PlayerPrefs.SetInt("battle", 3);//一度負けた後の処理する
            SceneManager.LoadScene("2elevator_villageA2");
            yield break;
        }
        SceneManager.LoadScene("GameOver");
        
    }

    //Boss1-3
    private IEnumerator FirstText()
    {
        yield return new WaitForSeconds(0.2f); // 指定時間待つ
        CB.commandW.SetActive(true);
        CB.commandB.SetActive(false);
        CB.text.SetActive(true);
        string name=null;
        switch (SceneManager.GetActiveScene().name)
        {
            case "Boss1":
                name = "茶ネコ";
                break;
            case "Boss2":
                name = "赤ネコ";
                break;
            case "Boss3":
                name = "ネコロボ";
                break;

        }
        CB.TextChange(name+"が現れた！");
        yield return new WaitForSeconds(1.5f); // 指定時間待つ

        CB.commandB.SetActive(true);
        CB.text.SetActive(false);
        CB.friendW.SetActive(true);
        friendamount = 2;
        SaveDataManage svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        girlfight = svmn.nowdata.girl_fight;
        CB.ResetButton();
        currentCoroutine = StartCoroutine(Battle_SelectAct());
    }
    //以下ボス戦４専用
    IEnumerator FirstAttack()
    {
        yield return null;
        CB.command = null;
        CB.commandW.SetActive(true);
        CB.commandB.SetActive(false);
        CB.text.SetActive(true);
        CB.TextChange("キュベレが立ちふさがった！!");
        yield return new WaitForSeconds(1.8f); // 指定時間待つ
        CB.TextChange("キュベレの『支配の眼光』!");
        yield return new WaitForSeconds(1.5f);
        CB.TextChange(chara1.name + "と" + chara2.name + "の攻撃力が低下！！");
        yield return new WaitForSeconds(1.5f);
        CB.TextChange(chara1.name + "と" + chara2.name + "は魔法が使えなくなった。");
        yield return new WaitForSeconds(1.5f);
        //以下で、デバフ効果を付与。
        chara1.GetComponent<PlayerStatus>().ShihainoGannkou();
        chara2.GetComponent<PlayerStatus>().ShihainoGannkou();

        CB.friendW.SetActive(true);
        friendamount = 2;
        SaveDataManage svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        girlfight = svmn.nowdata.girl_fight;
        CB.ResetButton();
        currentCoroutine = StartCoroutine(Battle_SelectAct());
    }

  
}