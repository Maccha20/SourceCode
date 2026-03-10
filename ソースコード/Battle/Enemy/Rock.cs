using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class Rock : EnemyStatus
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
            case EnemyActionType.Isitsubute:
                C.TextChange(this.gameObject.name + "ÇÕêŒÇ¬Ç‘ÇƒÇï˙Ç¡ÇΩÅI");
                yield return new WaitForSeconds(1.2f);
                GameObject[] friend = GameObject.FindGameObjectsWithTag("Friend");
                bool tmp = false;
                for (int i = 0; i < 2; i++)
                {
                    int random = Random.Range(0, friend.Length);
                    isPaused = true;
                    friend[random].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 1);
                    if (!tmp) yield return new WaitForSeconds(1.2f);
                    tmp = true;
                    while (isPaused) yield return null;
                }
                BattleManager.isPaused = false;
                break;
            default:
                yield return StartCoroutine(base.ExecuteAction(actionType));
                break;
        }
    }
}

