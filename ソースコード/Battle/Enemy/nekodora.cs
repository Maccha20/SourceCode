using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class nekodora : EnemyStatus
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
            case EnemyActionType.MarumariAttack:
                C.TextChange(this.gameObject.name + "ÇÕä€Ç‹Ç¡ÇƒìÀêiÇµÇƒÇ´ÇΩÅI");
                yield return new WaitForSeconds(1.2f);
                GameObject[] friend = GameObject.FindGameObjectsWithTag("Friend");
                int random = Random.Range(0, friend.Length);
                isPaused = true;
                friend[random].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 2);
                while (isPaused) yield return null;
                BattleManager.isPaused = false;
                break;
            case EnemyActionType.FireBreath:
                C.TextChange(this.gameObject.name + "ÇÕâŒÇÃëßÇìfÇ¢ÇΩÅI");
                yield return new WaitForSeconds(1.2f);
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                bool tmp = false;
                for (int i = 0; i < friends.Length; i++)
                {
                    isPaused = true;
                    friends[i].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 1);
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

