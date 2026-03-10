using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1Status : EnemyStatus
{

    EnemyActionType act;


    public int debafuturn = 0;
    // Start is called before the first frame update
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
        // データから技を決定
        if (act != EnemyActionType.Noshikakaru2)
        {
            act = status.actions[UnityEngine.Random.Range(0, status.actions.Count)].actionType;
        }
            
        while (isPaused) yield return null;

        if (defeated)
        {
            BattleManager.waitskip = true;
            BattleManager.isPaused = false;
            yield break;
        }

        // データを見て、必要ならここでチェック
        if (cannotact)
        {
            C.TextChange(this.gameObject.name + "はねこじゃらしに夢中だ！！");
            yield return new WaitForSeconds(1f);
            cannotact = false;
            BattleManager.isPaused = false;
            yield break; // 技の中身を実行せずに終了
        }

        // チェックが不要な技、またはチェックをパスした技だけがここに来る
        yield return StartCoroutine(ExecuteAction(act));
    }
    protected override IEnumerator ExecuteAction(EnemyActionType actionType)
    {
        switch (actionType)
        {
            case EnemyActionType.Nagiharau:
                C.TextChange(this.gameObject.name + "のなぎはらい！");

                yield return new WaitForSeconds(0.7f);
                GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
                bool isFirst = false;
                for (int i = 0; i < friends.Length; i++)
                {
                    isPaused = true;
                    friends[i].GetComponent<PlayerStatus>().DamagedByAttack(GetComponent<EnemyStatus>(), status.power - 1);
                    if (!isFirst) yield return new WaitForSeconds(1.2f);
                    isFirst = true;
                    while (isPaused) yield return null;
                }
                BattleManager.isPaused = false;
                break;
            case EnemyActionType.Noshikakaru:
                C.TextChange(this.gameObject.name + "は大きく息を吸い込んだ。");
                act = EnemyActionType.Noshikakaru2;
                BattleManager.isPaused = false;
                break;
            case EnemyActionType.Noshikakaru2:
                C.TextChange(this.gameObject.name + "は勢い良くのしかかってきた！");
                act = EnemyActionType.Noshikakaru;
                isPaused = true;
                yield return new WaitForSeconds(0.8f);
                friends = GameObject.FindGameObjectsWithTag("Friend");
                int index = UnityEngine.Random.Range(0, friends.Length); // 0以上 friends.Length 未満
                GameObject randomFriend = friends[index];
                randomFriend.GetComponent<PlayerStatus>().DamagedByAttack(this, status.power + 3);
                while (isPaused) yield return null;
                BattleManager.isPaused = false;
                break;
            case EnemyActionType.Rest:
                int tmp = UnityEngine.Random.Range(0, 2);
                switch (tmp)
                {
                    case 0:
                        C.TextChange(this.gameObject.name + "はぼーっとどこかを見ている");
                        break;

                    case 1:
                        C.TextChange(this.gameObject.name + "は毛並みを整えている");
                        break;
                }
                BattleManager.isPaused = false;
                break;

            default:
                yield return StartCoroutine(base.ExecuteAction(actionType));
                break;
        }

    }
    public override void Ikaku(int i)
    {
        this.status.power -= 2;
        ikaku = true;
        debafuturn = 3;
    }
 
}
