using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Yellow_flower : EnemyStatus
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        PlayerPrefs.SetInt("monster3", 1);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public override void Act()
    {
        protecting = false;
        StartCoroutine(Acting());
    }

    protected override IEnumerator ExecuteAction(EnemyActionType actionType)
    {
        switch (actionType)
        {
            case EnemyActionType.Smell:
                C.TextChange(this.gameObject.name + "ÇÕä√Ç¢çÅÇËÇïYÇÌÇπÇΩ");
                yield return new WaitForSeconds(1.2f);

                GameObject friend = GameObject.FindWithTag("Friend");
                C.TextChange(friend.name + "ÇÃéÁîıóÕÇ™è≠Çµâ∫Ç™Ç¡ÇΩ");
                friend.GetComponent<PlayerStatus>().BattleStatus.protect -= 1;

                // ãZÉäÉXÉgÇ©ÇÁ"smell"Çè¡Ç∑
                status.actions.RemoveAll(x => x.actionType == EnemyActionType.Smell);

                yield return new WaitForSeconds(1.2f);
                BattleManager.isPaused = false;
                break;

            default:
                yield return StartCoroutine(base.ExecuteAction(actionType));
                break;
        }
      
    }
}

