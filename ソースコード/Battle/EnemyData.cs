using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ActionSetting
{
    public EnemyActionType actionType;   
    public bool needCheckAct;  
}
public enum EnemyActionType
{
    Wait,
    Attack,
    Protect,
    Smell,
    Heal,
    Isitsubute,    // 石つぶて
    MarumariAttack, // 丸まり攻撃
    FireBreath,
    Beam,
    Tossin,         // 突進

    //以下ボス専用技
    //ボス1
    Noshikakaru, //のしかかる(チャージ)
    Noshikakaru2, //のしかかる(攻撃)
    Nagiharau,  //なぎはらう
    Rest,  //やすむ
    //ボス2
    Hurimawasu, //振り回す
    Counter, //カウンター技
    Bafu  //精神統一

}
[CreateAssetMenu(fileName ="NewEnemyData",menuName="ScriptableObject/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("基本ステータス")]
    public int HP;
    public int MP;
    public int power;
    public int protect;
    public int speed;
    public int magic_power;

    [Header("行動パターン")]
    public List<ActionSetting> actions = new List<ActionSetting>();

    [Header("報酬")]
    public int dropExp;
    public int dropMoney;
}
