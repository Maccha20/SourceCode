using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotB : EnemyStatus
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
            case EnemyActionType.Beam:
                C.TextChange(this.gameObject.name + "はレーザービームを放った！");
                yield return new WaitForSeconds(1.2f);
                GameObject[] friend = GameObject.FindGameObjectsWithTag("Friend");
                bool tmp = false;
                foreach (GameObject obj in friend)
                {
                    isPaused = true;
                    obj.GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 1);
                    if (!tmp) yield return new WaitForSeconds(1.2f);
                    while (isPaused) yield return null;
                    tmp = true;
                }
                BattleManager.isPaused = false;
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
