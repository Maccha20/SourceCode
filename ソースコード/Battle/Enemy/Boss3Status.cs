using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class Boss3Status : EnemyStatus
{
    public string act;




    public GameObject moburobo;
    Vector3 position1 = new Vector3(-2.5f, 0.5f, -6.04f);
    Vector3 position2 = new Vector3(2.5f, 0.5f, -6.04f);

    bool mobu = false; // 手下のロボットを既に召還したか否か
    bool isChild = false;　//このオブジェクトは手下か

    public void restart()
    {
        isChild = true;
    }
 
    public override void Act()
    {
        protecting = false;
        StartCoroutine(Acting());
    }
    protected override IEnumerator Acting()
    {
        isPaused = true;
        string beforeact = act;
        string[] actions = { "attack", "attack", "attack2", "地響き", "混乱付与" };
        act = actions[UnityEngine.Random.Range(0, actions.Length)];
        while (beforeact=="混乱付与"&&act=="混乱付与"&&!isChild)
        {
            act = actions[UnityEngine.Random.Range(0, actions.Length)];
        }

        if ((status.HP <= (data.HP) * 7 / 10) && !mobu&&!isChild)
        {
            act = "モブ召喚";
            mobu = true;
        }

        if (act == "attack")
        {

            while (isPaused) yield return null;
            if (defeated == true)
            {
                BattleManager.waitskip = true;
                BattleManager.isPaused = false;
            }
            else if (cannotact == true)
            {
                C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
                cannotact = false;
                BattleManager.isPaused = false;
            }
            else
            {
                isPaused = true;
                int power = status.power;
                BattleManager.EnemyAttack(power, this.gameObject);

                while (isPaused) yield return null;
                BattleManager.isPaused = false;
            }


        }
       
        else if (act == "attack2")
        {
            while (isPaused) yield return null;
            if (cannotact == true)
            {
                C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
                cannotact = false;
                BattleManager.isPaused = false;
            }
            else
            {
                C.TextChange(this.gameObject.name + "のビーム攻撃！！");

                yield return new WaitForSeconds(1f);

                int power = status.power;
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                isPaused = true;
                GameObject friend = friends[Random.Range(0, friends.Length)];
                friend.GetComponent<PlayerStatus>().DamagedByAttack(this,power + 2);
                while (isPaused) yield return null;

                BattleManager.isPaused = false;
            }

        }
        else if (act == "地響き")
        {
            while (isPaused) yield return null;
            if (cannotact == true)
            {
                C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
                cannotact = false;
                BattleManager.isPaused = false;
            }
            else
            {
                C.TextChange(this.gameObject.name + "は地響きを放った！");
                yield return new WaitForSeconds(0.7f);
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                int power = status.power;
                bool isLast = false;
                foreach (GameObject friend in friends)
                {
                    isPaused = true;
                    friend.GetComponent<PlayerStatus>().DamagedByAttack(this,power - 1);
                    if (!isLast)
                    {
                        isLast = true;
                        yield return new WaitForSeconds(1f);
                    }
                    while (isPaused) yield return null;
                }
                BattleManager.isPaused = false;
            }

        }
        
        else if (act == "混乱付与")
        {
            while (isPaused) yield return null;

            if (cannotact == true)
            {
                C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
                cannotact = false;
                BattleManager.isPaused = false;
            }
            else
            {
                C.TextChange(this.gameObject.name + "は怪しげな音波を発した！！");
                yield return new WaitForSeconds(1f);
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                bool isLast = false; 
                foreach (GameObject friend in friends)
                {
                    friend.GetComponent<PlayerStatus>().Konnrann();
                    if (!isLast)
                    {
                        isLast = true;
                        yield return new WaitForSeconds(1f);
                    }
                }
            }

            BattleManager.isPaused = false;
        }
        else if (act == "モブ召喚")
        {
            while (isPaused) yield return null;

            if (cannotact == true)
            {
                C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
                cannotact = false;
                BattleManager.isPaused = false;
            }
            else
            {
                C.TextChange(this.gameObject.name + "は仲間を呼び寄せた！！");
                yield return new WaitForSeconds(1f);
                C.TextChange("ロボA,ロボBが現れた！");
                GameObject newEnemy = Instantiate(moburobo, position1-new Vector3(0,0.5f,0), moburobo.transform.rotation);
                newEnemy.name = "ロボA";
                GameObject newEnemy2 = Instantiate(moburobo, position2 - new Vector3(0, 0.5f, 0), moburobo.transform.rotation);
                newEnemy2.name = "ロボB";

            }

            BattleManager.isPaused = false;
        }


    }

    public void DamagedByAttack(int power, GameObject g)
    {
        if (act == "migamae")
        {
            StartCoroutine(Kaunnta(g));
        }
        else
        {
            float random = Random.Range(0.85f, 1.15f);
            int damage = Mathf.Max(1, (int)((power - status.protect / 2) * random));
            if (protecting == true)
            {
                damage = Mathf.Max(1, (int)((power - status.protect * 1.5 / 2) * random));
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

    }
    IEnumerator Kaunnta(GameObject g)
    {
        C.TextChange(this.gameObject.name + "は攻撃を躱し反撃した！");
        yield return new WaitForSeconds(0.8f);
        int power = status.power;
        g.GetComponent<PlayerStatus>().DamagedByAttack(this,power);
        yield return null;
    }


    public override void Defeated()
    {
        gameObject.tag = "Enemy_defeated";
        for (int i = 0; i < rend.Length; i++)
        {
            rend[i].enabled = false;
        }

        defeated = true;
        if (!isChild)
        {
            gameendflag = true;
            GameObject[] childRobot = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject obj in childRobot)
            {
                obj.GetComponent<EnemyStatus>().Defeated();
            }
        }
      

    }
    public override void Ikaku(int i)
    {
        debafutype = "ikaku";
        debafuturn = 3;
    }


}
