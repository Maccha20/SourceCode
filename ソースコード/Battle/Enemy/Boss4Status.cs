using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Boss4Status : EnemyStatus
{

    public string act;


    int turncount=0;


    protected override void Start()
    {
        base.Start();

    }

    public override void Act()
    {
        protecting = false;
        StartCoroutine(Acting());
    }
    protected override IEnumerator Acting()
    {
        isPaused = true;
        turncount += 1;
        if (act == "審判の一閃")
        {
            act = "審判の一閃2";
        }
        else if(act == "migamae")
        {
            while (isPaused) yield return null;
            C.TextChange(this.gameObject.name + "は構えを解いた。");
            act = null;
            status.speed = data.speed;
            BattleManager.isPaused = false;
        }
        else if (turncount % 12 == 2)
        {
            act = "attack2";
        }
        else if (turncount % 6 == 0)
        {
            act = "審判の一閃";
        }
        else if (turncount % 6 == 3)
        {
            act= "kaunnta-";
            status.speed = 1;
        }
        else if (turncount % 6 == 5)
        {
            act = "支配の眼光";
        }
        else
        {
            act = "attack";
        }
    
        if (act == "attack")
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
                C.TextChange(this.gameObject.name + "は腕を大きくあげ、叩き潰してきた！");

                yield return new WaitForSeconds(1f);

                int power = status.power;
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                isPaused = true;
                GameObject friend = friends[UnityEngine.Random.Range(0, friends.Length)];
                friend.GetComponent<PlayerStatus>().DamagedByAttack(this,power+2);
                                
                while (isPaused) yield return null;

                BattleManager.isPaused = false;
            }

        }
        else if (act == "kaunnta-")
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

        else if (act == "審判の一閃")
        {
            while (isPaused) yield return null;
            C.TextChange(this.gameObject.name + "は力をためている...");
            BattleManager.isPaused = false;
        }
        else if (act == "審判の一閃2")
        {
            while (isPaused) yield return null;
            C.TextChange(this.gameObject.name + "の審判の一閃！！.");

            yield return new WaitForSeconds(0.7f);
            GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
            int power = status.power;
            foreach (GameObject friend in friends)
            {
                isPaused = true;
                friend.GetComponent<PlayerStatus>().DamagedByAttack(this, power + 1);
                while (isPaused) yield return null;
            }

            BattleManager.isPaused = false;
        }
        else if (act == "支配の眼光")
        {
            while (isPaused) yield return null;
            C.TextChange("キュベレの『支配の眼光』!");
            yield return new WaitForSeconds(0.5f);
            GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");

            foreach (GameObject friend in friends)
            {               
                isPaused = true;
                friend.GetComponent<PlayerStatus>().ShihainoGannkou();   
            }
            yield return new WaitForSeconds(1f);
            C.TextChange("味方全員の攻撃力が低下！！");
            yield return new WaitForSeconds(1.5f);
            C.TextChange("さらに、仲間は魔法が使えなくなった。");
            yield return new WaitForSeconds(1.5f);
            BattleManager.isPaused = false;
        }



    }


    public  void DamagedByAttack(int power, GameObject g)
    {
        if (act == "migamae")
        {
            StartCoroutine(Kaunnta(g));
        }
        else
        {
            float random = UnityEngine.Random.Range(0.85f, 1.15f);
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
                StartCoroutine(base.D_A());
            }


        }

    }
    IEnumerator Kaunnta(GameObject g)
    {
        C.TextChange(this.gameObject.name + "は攻撃を躱し反撃した！");
        yield return new WaitForSeconds(0.8f);
        int power = status.power;
        g.GetComponent<PlayerStatus>().DamagedByAttack(this, power);

        yield return null;
    }

}
