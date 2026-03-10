using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;
using static UnityEngine.Rendering.DebugUI;

public class Boss2Status : EnemyStatus
{
    public string act;


    bool heal=false;//HP 40%以下の時、一度だけ回復できる。


    public override void Act()
    {
        protecting = false;
        StartCoroutine(Acting());
    }
    protected override IEnumerator Acting()
    {
        isPaused = true;

        if (act != "migamae")
        {
            if ((status.HP <= (data.HP / 10) * 4)&&!heal)
            {
                heal = true;
                act = "heal";
            }
            else
            {
                while (true)
                {
                    var actiontype = status.actions[UnityEngine.Random.Range(0, status.actions.Count)].actionType;
                    switch (actiontype)
                    {
                        case EnemyActionType.Attack:
                            act = "attack";
                            break;
                        case EnemyActionType.Hurimawasu:
                            act = "hurimawasu";
                            break;
                        case EnemyActionType.Counter:
                            act = "counter";
                            break;
                        case EnemyActionType.Bafu:
                            act = "huruitataseru";
                            break;
                    }
                    if(!(act == "huruitataseru" && coolturn > 0))
                    {
                        break;
                    }
                }
               
            }
            
        }
        coolturn -= 1;
        if (act == "migamae")
        {
            while (isPaused) yield return null;
            C.TextChange(this.gameObject.name + "は構えを解いた。");
            act = "kaunnta-";
            BattleManager.isPaused = false;
        }
        else if (act == "attack")
        {

            while (isPaused) yield return null;

            //ここでは、味方キャラ取得してないし、BattleManagerに、EnemyAttackみたいな関数を作ろう！！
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
                BattleManager.EnemyAttack(status.power+bafu, this.gameObject);

                while (isPaused) yield return null;
                BattleManager.isPaused = false;
            }


        }
      
        else if (act == "hurimawasu")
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
                C.TextChange(this.gameObject.name + "がハンマーを振り回す！！");

                yield return new WaitForSeconds(1f);
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                bool LastHit = false;

                for (int i = 0; i < 3; i++)
                {
                    if(i==2) LastHit = true;
                    int random = Random.Range(0, friends.Length);
                    isPaused = true;
                    friends[random].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 1+bafu);
                    if (!LastHit) yield return new WaitForSeconds(1f);
                    while (isPaused) yield return null;
                }
                BattleManager.isPaused = false;
            }

        }
        else if (act == "counter")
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
                C.TextChange(this.gameObject.name + "は身構え、隙をうかがっている...");
                act = "migamae";
                BattleManager.isPaused = false;
            }

        }
        else if (act == "huruitataseru")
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
                C.TextChange(this.gameObject.name + "は自らを奮い立たせた！");
                coolturn = 2;
                bafu = 2;
                bafuturn = 4;
                yield return new WaitForSeconds(1f);
                C.TextChange(this.gameObject.name + "の攻撃力・守備力が上昇！");
                isPaused = true;
                debafutype = null;
                debafuturn = 0;
                BattleManager.isPaused = false;
            }

        }
        else if (act == "heal")
        {
            while (isPaused) yield return null;
            C.TextChange(this.gameObject.name + "は薬草を使った");
            yield return new WaitForSeconds(1f);
            C.TextChange(this.gameObject.name + "の体力が50回復！！");//回復量は仮
            status.HP += 50;
            BattleManager.isPaused = false;
        }



    }
    
    public void DamagedByAttack(int power,GameObject g)
    {
        if(act=="migamae")
        {
            StartCoroutine(Counter(g));
        }
        else
        {
            float random = Random.Range(0.85f, 1.15f);
            int damage = Mathf.Max(1, (int)((power - status.protect + bafu / 2) * random));
            if (protecting == true)
            {
                damage = Mathf.Max(1, (int)((power - (status.protect + bafu) * 1.5 / 2) * random));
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
    IEnumerator Counter(GameObject g)
    {
        C.TextChange(this.gameObject.name + "は攻撃を躱し反撃した！");
        yield return new WaitForSeconds(0.8f);
        int power = status.power;
        g.GetComponent<PlayerStatus>().DamagedByAttack(this,power + bafu);

        yield return null;
    }

    public override void Ikaku(int i)
    {
        //いかくの効果 3ターンで切れる
        debafutype = "ikaku";
        debafuturn = 3;
    }

}
