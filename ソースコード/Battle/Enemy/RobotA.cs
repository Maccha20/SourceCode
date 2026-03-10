using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotA : EnemyStatus
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

 
    protected override IEnumerator ExecuteAction(EnemyActionType actionType)
    {
        switch (actionType)
        {
            case EnemyActionType.Tossin:
                C.TextChange(this.gameObject.name + "は勢いよく突進してきた！");
                yield return new WaitForSeconds(1.2f);
                GameObject[] friend = GameObject.FindGameObjectsWithTag("Friend");
                int random = Random.Range(0, 10);
                if (random <= 5)//6割成功
                {
                    random = Random.Range(0, friend.Length);
                    friend[random].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power + 3);
                    isPaused = true;
                    while (isPaused) yield return null;
                    BattleManager.isPaused = false;
                }
                else
                {
                    random = Random.Range(0, friend.Length);
                    C.TextChange(friend[random].name + "はひらりと身をかわした");
                    BattleManager.isPaused = false;
                }
                break;
            case EnemyActionType.Heal:
                if (status.MP >= 4)
                {
                    C.TextChange(this.gameObject.name + "は自己再生を行った！");
                    yield return new WaitForSeconds(1f);

                    C.TextChange(name + "のHPが" + status.magic_power * 2 + "回復した！");
                    Cure(status.magic_power * 2, 0);
                    status.MP -= 4;
                    yield return new WaitForSeconds(1f);
                    BattleManager.isPaused = false;
                }
                else
                {
                    C.TextChange(this.gameObject.name + "は自己再生を行った！");
                    yield return new WaitForSeconds(1f);
                    C.TextChange("しかし、MPが足りなかった！");
                    yield return new WaitForSeconds(1f);
                    BattleManager.isPaused = false;
                }
                break;
            default:
                yield return StartCoroutine(base.ExecuteAction(actionType));
                break;

        }

    }
}

