using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    /// 敵キャラクター1体分の状態・行動を管理するクラス
    /// ・敵ステータス（HP / MP / 行動候補）の保持
    /// ・マウス選択（ターゲット選択）処理
    /// ・敵AIによる行動決定と実行
    /// ・被ダメージ／撃破時の処理
    public bool choosing=false;
    public bool isPaused = true;
    public bool gameendflag = false;
    public bool defeated = false;

    public bool cannotact=false;
    public bool mouseon=false;
    private string tmp;

    public GameObject chooseIcon;
    public CommandButton C;
    public EnemyData data;
    public EnemyData status;

    public bool protecting = false;

    public BattleDataManager BattleManager;

    [SerializeField]
    public Renderer[] rend;

    public AudioSource SE;
    public AudioClip hit;
    AudioClip down;

    public bool ikaku;


    public string debafutype = null;
    public int debafuturn = 0;


    //ボス２
    public int coolturn;//精神統一バフの使用クールタイム(3ターン)
    public int bafu = 0;//精神統一中は2に
    public int bafuturn = 0; //バフ残りターン

    protected virtual void Start()
    {
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        hit = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[4];
        down = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[17];
        gameendflag = false;
        defeated = false;
        BattleManager = GameObject.Find("BattleDataManager").GetComponent<BattleDataManager>();
        chooseIcon = transform.Find("会話アイコン").gameObject; 
        C=GameObject.Find("BattleDataManager").GetComponent<CommandButton>();
        mouseon = false;
        ikaku = false;
        status = Instantiate(data);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnMouseOver()
    {
        if (choosing == true&&mouseon==false&&!defeated)
        {
            //ここで選択アイコン出す。
            chooseIcon.SetActive(true);
            tmp=C.Readtext();
            C.TextChange(tmp+" ⇒ "+this.gameObject.name);
            mouseon = true;
            
        }
    }
    void OnMouseExit()
    {
        //ここで、選択アイコン消す。
        if (choosing)
        {
            chooseIcon.SetActive(false);
            mouseon = false;
            C.TextChange(tmp);
        }

    }
    void OnMouseDown()
    {
        //choosing==trueなら、このキャラが対象で決定！
        chooseIcon.SetActive(false);
        //ほかのgameObjectの choosing=falseにするための関数を呼び出す。
        if (defeated == false&&choosing==true)
        {
            C.SetAct(this.gameObject);
        }
        C.Notes.SetActive(false);
        
    }
    public virtual void Act()
    {
        protecting = false;
        StartCoroutine(Acting());
    }
    protected virtual IEnumerator Acting()
    {
        isPaused = true;
        // データから技を決定
        var act = status.actions[UnityEngine.Random.Range(0, status.actions.Count)];

        if (act.actionType == EnemyActionType.Protect|| act.actionType == EnemyActionType.MarumariAttack)
        {
            protecting = true;
        }
        while (isPaused) yield return null;

        if (defeated)
        {
            BattleManager.waitskip = true;
            BattleManager.isPaused = false;
            yield break;
        }

        // データを見て、必要ならここでチェック
        if (act.needCheckAct && cannotact)
        {
            C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
            yield return new WaitForSeconds(1f);
            cannotact = false;
            BattleManager.isPaused = false;
            yield break; // 技の中身を実行せずに終了
        }

        // チェックが不要な技、またはチェックをパスした技だけがここに来る
        yield return StartCoroutine(ExecuteAction(act.actionType));
    }
    protected virtual IEnumerator ExecuteAction(EnemyActionType actionType)
    {
        switch (actionType)
        {
            case EnemyActionType.Wait:
                // 向きによるテキスト変化
                if (this.transform.rotation == Quaternion.Euler(-90f, 180f, 0f))
                {
                    C.TextChange(this.gameObject.name + "はとまどっている");
                }
                else
                {
                    C.TextChange(this.gameObject.name + "はこちらに背を向けている");
                }
                BattleManager.isPaused = false;
                break;

            case EnemyActionType.Attack:
                // 攻撃処理

                BattleManager.EnemyAttack(status.power, this.gameObject);
                isPaused = true;
                while (isPaused) yield return null;
                BattleManager.isPaused = false;
                break;

            case EnemyActionType.Protect:
                // 防御処理
                C.TextChange(this.gameObject.name + "は身を守っている");
                BattleManager.isPaused = false;
                break;

        }
    }
    public  void DamagedByAttack(int power)
    {
        float random = Random.Range(0.85f, 1.15f);
        int damage = Mathf.Max(1, (int)((power - status.protect/ 2) * random));
        if (protecting == true)
        {
            damage = Mathf.Max(1, (int)((power - status.protect*1.5 / 2) * random));
        }
        if (damage <= 0)
        {
            C.TextChange(this.gameObject.name + "にダメージを与えられない！");
            BattleManager.isPaused = false;
        }
        else
        {
            status.HP -= damage;
            C.TextChange(this.gameObject.name + "に" + damage.ToString() + "のダメージ!!");
            SE.PlayOneShot(hit);
            Debug.Log("残りのHPは、" + status.HP.ToString());
            StartCoroutine(D_A());
        }
     
    }
    // 敵を点滅　hp<=0ならそれを示すようなテキストや処理
    public IEnumerator D_A()
    {

        for (int j = 0; j < 2; j++)
        {
            yield return new WaitForSeconds(0.10f);
            for (int i = 0; i < rend.Length; i++)
            {
                rend[i].enabled = false;
            }
            yield return new WaitForSeconds(0.10f);
            for (int i = 0; i < rend.Length; i++)
            {
                rend[i].enabled = true;
            }
        }
        if (status.HP <= 0)
        {
            yield return new WaitForSeconds(0.5f);
            //やられたとき用の関数、敵が残っているかの判定関数
            C.TextChange(this.gameObject.name+"をたおした！！");
            
            if (data.name == "イベントロボ")
            {
                yield return new WaitForSeconds(0.1f);
                GameObject[] enemies;
                enemies = GameObject.FindGameObjectsWithTag("Enemy");
                if( enemies.Length >= 1 ) {
                    StartCoroutine(DissolveEffect());
                    yield return new WaitForSeconds(1f);
                    Defeated();
                }
                else
                {
                    Defeated();
                }
            }
            else
            {
                Defeated();
            }
            if (gameendflag == false)
            {
                BattleManager.isPaused = false;
            }
            else
            {
                yield return new WaitForSeconds(1f);
                BattleManager.PlayerWin();
            }
            
        }
        else
        {
            BattleManager.isPaused = false;
        }

    }
    public virtual void Ikaku(int i)
    {
        this.status.power -= i;
        ikaku = true;
    }
    public virtual void Defeated()
    {
        gameObject.tag = "Enemy_defeated";
        defeated = true;
        SE.PlayOneShot(down);
        StartCoroutine(DissolveEffect());
        GameObject[] enemies;
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (data.name == "イベントロボ")
        {
            foreach(GameObject enemy in enemies)
            {

                enemy.transform.rotation = Quaternion.Euler(-90f, 180f, 0f);
                C.TextChange(enemy.name+"はこちらの動きに気が付いた！");
            }
            
        }
        
        if (enemies.Length == 0)//enemies==nullじゃダメ！！
        {
            Debug.Log("敵を全員倒した！");
            gameendflag = true;
        }
    }
    IEnumerator DissolveEffect()
    {
        float duration = 0.8f; 
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float ratio = Mathf.Clamp01(elapsed / duration); // 0から1へ変化

            // 全てのレンダラーの全マテリアルをチェック
            for (int i = 0; i < rend.Length; i++)
            {
                Material mat = rend[i].material;
                if (mat.HasProperty("_DissolveAmount"))
                {
                    mat.SetFloat("_DissolveAmount", ratio);
                }
            }
            yield return null; // 1フレーム待機
        }

        // 最後に完全に非表示にする
        for (int i = 0; i < rend.Length; i++)
        {
            rend[i].enabled = false;
        }
    }
    public void Cure(int hp,int mp)
    {
        status.HP += hp;
        if (status.HP >= data.HP)
        {
            status.HP = data.HP;
        }
        status.MP += mp;
        if (status.MP >= data.MP)
        {
            status.MP = data.MP;
        }
    }
  

}
