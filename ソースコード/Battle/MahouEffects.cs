using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

// ねこ1 . いかく
public class IkakuEffect : IBattleAction
{
    private const int MpCost = 2;
    private const int powerDownAmount = 2;
    public IEnumerator Execute(PlayerStatus user, GameObject target)
    {
        GameObject enemy = target.CompareTag("Enemy") ? target : GameObject.FindWithTag("Enemy");
        if (user.BattleStatus.MP >= MpCost)
        {
            user.CB.TextChange($"{user.name}は{enemy.name}をいかくした！！");
            yield return new WaitForSeconds(1f);
            var enemyStatus = enemy.GetComponent<EnemyStatus>();
            if (enemyStatus.ikaku)
            {
                user.CB.TextChange("しかし、これ以上効果が無いようだ...。");
            }
            else
            {
                user.CB.TextChange($"{enemy.name}の攻撃力が下がった！！");
                user.ConsumeMP(MpCost);
                enemyStatus.Ikaku(powerDownAmount);
            }
        }
        else
        {
            user.CB.TextChange($"{user.name}は{enemy.name}をいかくしようとした！");
            yield return new WaitForSeconds(1f);
            user.CB.TextChange("しかし、MPがたりなかった。");
        }
        yield return new WaitForSeconds(1f);
    }
}

// ねこ2. ひっかく
public class HikkakuEffect : IBattleAction
{
    private const int MpCost = 2;
    private const float DamageMultiplier = 1.5f; // 攻撃力*1.5
    public IEnumerator Execute(PlayerStatus user, GameObject target)
    {
        GameObject enemy = target.CompareTag("Enemy") ? target : GameObject.FindWithTag("Enemy");
        if (user.BattleStatus.MP >= MpCost)
        {
            user.CB.TextChange($"{user.name}は{enemy.name}をひっかいた！！");
            yield return new WaitForSeconds(1f);
            int offset = (user.gankouturn > 0) ? -user.gankou_powerdown : (user.bafutype == "power" ? user.bafuvalue : 0);
            enemy.GetComponent<EnemyStatus>().DamagedByAttack((int)((user.BattleStatus.power + offset) * DamageMultiplier));
            user.ConsumeMP(MpCost);
        }
        else
        {
            user.CB.TextChange($"{user.name}は{enemy.name}をひっかこうとした！");
            yield return new WaitForSeconds(1f);
            user.CB.TextChange("しかし、MPがたりなかった。");
        }
        yield return new WaitForSeconds(1f);
    }
}
// 女の子1. ヒール
public class HealEffect : IBattleAction
{
    private const int MpCost = 4;
    private const int HealAmount = 30;
    public IEnumerator Execute(PlayerStatus user, GameObject target)
    {
        user.CB.TextChange(user.name+"はヒールを唱えた！！");
        yield return new WaitForSeconds(1f);
        if (user.BattleStatus.MP >= MpCost)
        {
            if (target.tag == "Friend")
            {
                user.CB.TextChange($"{target.name}のHPが{HealAmount}回復した！！");
                target.GetComponent<PlayerStatus>().Cure(HealAmount, 0);
                user.ConsumeMP(MpCost);
            }
            else
            {
                user.CB.TextChange("しかし、うまくいかなかった...");
            }          
        }
        else
        {
            user.CB.TextChange("しかし、MPがたりなかった。");
        }
        yield return new WaitForSeconds(1f);
    }
}
// 女の子1. ファイア
public class FireEffect : IBattleAction
{
    private const int MpCost = 4;
    private const float DamageMultiplier = 1.8f; // 魔力*1.8
    public IEnumerator Execute(PlayerStatus user, GameObject target)
    {
        GameObject enemy = target.CompareTag("Enemy") ? target : GameObject.FindWithTag("Enemy");
        user.CB.TextChange(user.name + "はファイアを唱えた！！");
        yield return new WaitForSeconds(1f);
        if (user.BattleStatus.MP >= MpCost)
        {
            enemy.GetComponent<EnemyStatus>().DamagedByAttack((int)(user.BattleStatus.magic * DamageMultiplier));
            user.ConsumeMP(MpCost);
        }
        else
        {
            user.CB.TextChange("しかし、MPがたりなかった。");
        }
        yield return new WaitForSeconds(1f);
    }
}

