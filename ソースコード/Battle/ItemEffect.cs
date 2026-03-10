using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


// アイテムや魔法など、戦闘中のアクション共通インターフェース
public interface IBattleAction
{
   IEnumerator Execute(PlayerStatus user, GameObject target);
}
public static class BattleActionLibrary
{
    public static readonly Dictionary<string, IBattleAction> Actions = new Dictionary<string, IBattleAction> {
        { "やくそう", new YakusouEffect() },
        { "爪とぎ石", new TumetogiEffect() },
        { "魚のスープ", new FishSoupEffect() },
        { "ねこじゃらし", new NekojyarasiEffect() },
        { "ミルク瓶", new MilkEffect() },
        { "めざめの雫", new MezameEffect() },
        { "星屑スープ", new HoshikuzuEffect() },
        { "ikaku", new IkakuEffect() },
        { "hikkaku", new HikkakuEffect() },
        { "fire", new FireEffect() },
        { "hi-ru", new HealEffect() }
    };
    // 1. やくそう
    public class YakusouEffect : IBattleAction
    {
        private const int HealAmount = 30; // 固定回復量
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}はやくそうを使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["やくそう"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend"))
            {
                user.CB.TextChange($"{target.name}のHPが{HealAmount}回復した！！");
                target.GetComponent<PlayerStatus>().Cure(HealAmount, 0);
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }

    // 2. 爪とぎ石
    public class TumetogiEffect : IBattleAction
    {
        private const int PowerUpValue = 2;
        private const int PowerUpDuration = 3;
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}は爪とぎ石を使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["爪とぎ石"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend"))
            {
                if (user.gankouturn > 0)
                {
                    user.CB.TextChange("しかし、手が震えてうまくいかなかった...");
                }
                else
                {
                    user.CB.TextChange($"{target.name}の攻撃力が上昇！");
                    target.GetComponent<PlayerStatus>().UpPower(PowerUpValue, PowerUpDuration);
                }
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }

    // 3. 魚のスープ
    public class FishSoupEffect : IBattleAction
    {
        private const int HealRate = 15; //15%回復 
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}は魚のスープを使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["魚のスープ"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend"))
            {
                var ts = target.GetComponent<PlayerStatus>();
                user.CB.TextChange($"{target.name}のHP,MPが少し回復した！");
                ts.Cure(ts.BattleStatus.maxHP * HealRate / 100, ts.BattleStatus.maxMP * HealRate / 100);
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }

    // 4. ねこじゃらし
    public class NekojyarasiEffect : IBattleAction
    {
        private const int SuccessChance = 3;//3割りで成功
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}はねこじゃらしを使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["ねこじゃらし"]--;
            yield return new WaitForSeconds(1f);
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject obj in enemies)
            {
                if (obj.name == "キュベレ" || obj.name == "ネコロボ")
                {
                    user.CB.TextChange($"{obj.name}には効果がないようだ...");
                }
                else if (obj.name == "赤ネコ" && (obj.GetComponent<Boss2Status>().act == "counter" || obj.GetComponent<Boss2Status>().act == "migamae"))
                {
                    user.CB.TextChange($"{obj.name}には効果がないようだ...");
                }
                else
                {
                    if (Random.Range(1, 11) <= SuccessChance)
                    {
                        obj.GetComponent<EnemyStatus>().cannotact = true;
                        user.CB.TextChange($"{obj.name}は飛びついた！");
                    }
                    else
                    {
                        user.CB.TextChange($"{obj.name}は興味がないようだ...");
                    }
                }
                yield return new WaitForSeconds(0.8f);
            }
        }
    }

    // 5. ミルク瓶
    public class MilkEffect : IBattleAction
    {
        private const int HealAmount = 60; // 固定回復量
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}はミルク瓶を使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["ミルク瓶"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend"))
            {
                user.CB.TextChange($"{target.name}のHPが{HealAmount}回復した！！");
                target.GetComponent<PlayerStatus>().Cure(HealAmount, 0);
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }

    // 6. めざめの雫
    public class MezameEffect : IBattleAction
    {
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}はめざめの雫を使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["めざめの雫"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend_defeated"))
            {
                user.CB.TextChange($"{target.name}は戦う力が戻った！！！");
                target.tag = "Friend";
                GameObject.Find("Fill_h2").GetComponent<Image>().enabled = true;
                //体力満タンで復活
                target.GetComponent<PlayerStatus>().Cure(1000, 0);
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }

    // 7. 星屑スープ
    public class HoshikuzuEffect : IBattleAction
    {
        private const int HealRate = 25;//Mp25%回復
        public IEnumerator Execute(PlayerStatus user, GameObject target)
        {
            user.CB.TextChange($"{user.name}は星屑スープを使った！");
            user.ItemManager.GetComponent<ItemManage>().nowitem.items["星屑スープ"]--;
            yield return new WaitForSeconds(1f);
            if (target.CompareTag("Friend"))
            {
                user.CB.TextChange($"{target.name}のMPが回復した！！");
                var ts = target.GetComponent<PlayerStatus>();
                int cure = ts.BattleStatus.maxMP * HealRate / 100;
                ts.Cure(0, cure);
            }
            else
            {
                user.CB.TextChange("しかし、効果がなかった...");
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
