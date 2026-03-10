using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;
using System.Collections;



//イベントフラグ変更
public class FlagCommand : ICommand
{
    private int index;
    private bool value;

    public FlagCommand(int index, bool value)
    {
        this.index = index;
        this.value = value;
    }

    public void Execute()
    {
        if (EventManage.instance!= null)
        {
            EventManage.instance.nowflag.eventflag1[index] = value;
        }
    }
}
//SEを鳴らす命令
public class SECommand : ICommand
{
    private int seID;
    public SECommand(int id)
    {
        this.seID = id;
    }
    public void Execute()
    {
        if (SEManager.instance != null)
        {
            SEManager.instance.PlaySE(seID);
        }
    }
}
//体力全回復
public class HealCommand : ICommand
{
    public void Execute()
    {
        SaveDataManage saveDataManage = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        PlayerStatusBase plsb = GameObject.Find("PlayerStatusBase").GetComponent<PlayerStatusBase>();
        GirlStatusBase glsb = GameObject.Find("PlayerStatusBase").GetComponent<GirlStatusBase>();

        saveDataManage.nowdata.HP = plsb.StatusOfLevel[saveDataManage.nowdata.level].maxHP;
        saveDataManage.nowdata.G_HP = glsb.StatusOfLevel[saveDataManage.nowdata.G_level].maxHP;
    }
}

//お金を獲得
public class MoneyCommand : ICommand
{
    private int amount;
    public MoneyCommand(int amount)
    {
        this.amount = amount;
    }
    public void Execute()
    {
        SaveDataManage.instance.nowdata.money += amount;
    }
}

//装備を獲得
public class SoubiGetCommand : ICommand
{
    private string SoubiName;
    public SoubiGetCommand(string soubiName)
    {
        SoubiName = soubiName;
    }

    public void Execute()
    {
        ItemManage.instance.nowitem.equipments[SoubiName] = true;
    }
}
//装備品を装備
public class SoubiSetCommand : ICommand
{
    private string SoubiName;
    private string type;
    public SoubiSetCommand(string soubiName, string type)
    {
        SoubiName = soubiName;
        this.type = type;
    }

    public void Execute()
    {
        var data = SaveDataManage.instance.nowdata;

        if (type == "ねこ武器") data.P_buki = SoubiName;
        else if (type == "ねこ防具") data.P_bougu = SoubiName;
        else if (type == "女の子武器") data.G_buki = SoubiName;
        else if (type == "女の子防具") data.G_bougu = SoubiName;
    }
}

//アイテムをゲット
public class ItemGetCommand : ICommand
{
    private string itemName;
    private int amount;
    public ItemGetCommand(string itemName,int amount) { this.itemName = itemName; this.amount = amount; }
    public void Execute()
    {
        ItemManage.instance.nowitem.items[itemName] += amount;
    }
}
//会話スタート
public class TalkStartCommand : ICommand
{
    private int windowNumber;
    private int textStartNumber;
    private int textLength;

    public TalkStartCommand(int windowNumber, int textStartNumber, int textLength)
    {
        this.windowNumber = windowNumber;
        this.textStartNumber = textStartNumber;
        this.textLength = textLength;
    }

    public void Execute()
    {
        GameObject.FindWithTag("Player").GetComponent<talkPlayer>().Text(windowNumber, textStartNumber,textLength);
    }
}
//非表示にする
public class SetActiveFalse : ICommand
{
    private string name;
    public SetActiveFalse(string name)
    {
        this.name = name;
    }

    public void Execute()
    {
        GameObject.Find(name).SetActive(false);
    }
}
//storyeventのstepを変える
public class StoryStep : ICommand
{
    private int number;
    public StoryStep(int number)
    {
        this.number= number;
    }
    public void Execute()
    {
        StoryEvent.instance.step = number;
    }
}
//ガイドテキスト関数
public class GuideCommand : ICommand
{
    private string stateName;

    public GuideCommand(string stateName)
    {
        this.stateName = stateName;
    }

    public void Execute()
    {
        GuideText.GuideState state = (GuideText.GuideState)System.Enum.Parse(typeof(GuideText.GuideState), stateName);
        GameObject.Find("Guide").GetComponent<GuideText>().ChangeText(state);
    }
}
//アイテムショップ
public class ShopOpenCommand : ICommand
{
    private int shopType; // 1番の店か2番の店か

    public ShopOpenCommand(int type)
    {
        shopType = type;
    }

    public void Execute()
    {
        var msmn2 = GameObject.Find("MessageManager").GetComponent<Message2Manager>();

        msmn2.openflag_message2 = 1;
        GameObject.Find("textwindow2").SetActive(false);
        msmn2.itemshopwindow1.SetActive(true);
        msmn2.textwindow3.SetActive(true);
        msmn2.textw3_explain.text = "カーソルを合わせると、アイテムの説明が見れるよ";

        if (shopType == 1)
        {
            msmn2.textw3image.sprite = msmn2.charaImageList[0];
            msmn2.textw3text_charaname.text = "どうぐや";
            msmn2.itembutton1.SetActive(true);
            msmn2.itembutton2.SetActive(false);
            msmn2.Setmoney_amount1();
        }
        else
        {
            Time.timeScale = 0; 
            msmn2.textw3image.sprite = msmn2.charaImageList[6];
            msmn2.textw3text_charaname.text = "おじさん";
            msmn2.itembutton1.SetActive(false);
            msmn2.itembutton2.SetActive(true);
            msmn2.Setmoney_amount2();
        }
    }
}
//エンカウント(戦闘)
public class EncountCommand : ICommand
{
    private string battleType; // "NORMAL" か "BOSS1"... 
    private int enemyID;

    public EncountCommand(string type, int id = 0)
    {
        battleType = type.ToUpper(); enemyID = id;
    }

    public void Execute()
    {
        var encount = GameObject.Find("EncountManager").GetComponent<EncountManage>();

        GameObject.Find("textwindow2")?.SetActive(false);
        GameObject.Find("textwindow")?.SetActive(false);

        if (battleType == "NORMAL") encount.Encounting(enemyID);
        else if (battleType == "BOSS1") encount.Boss1();
        else if (battleType == "BOSS2") encount.Boss2();
        else if (battleType == "BOSS3") encount.Boss3();
        else if (battleType == "BOSS4") encount.Boss4();

        GameObject.Find("Audio Source_BGM").GetComponent<SceneBGM>().SetAudio();
    }
}
//指定した窓のテキストを一時停止させる
public class WaitStopCommand : ICommand
{
    private string windowName;
    private float seconds;

    public WaitStopCommand(string name, float sec)
    {
        windowName = name;
        seconds = sec;
    }

    public void Execute()
    {
        var manager = GameObject.Find("MessageManager").GetComponent<MonoBehaviour>();
        manager.StartCoroutine(WaitRoutine());
    }

    private IEnumerator WaitRoutine()
    {
        GameObject win = GameObject.Find(windowName);
        if (win != null)
        {
            if (windowName == "textwindow")
            {
                var d = win.GetComponent<TextDisplay>();
                d.textstop = true;
                yield return new WaitForSeconds(seconds);
                d.textstop = false;
            }
            else
            {
                var d = win.GetComponent<Text2Display>();
                d.textstop = true;
                yield return new WaitForSeconds(seconds);
                d.textstop = false;
            }
        }
    }
}
//地下移動専用
public class TikaMoveCommand : ICommand
{
    public void Execute()
    {
        GameObject textWin = GameObject.Find("textwindow");
        textWin.GetComponent<TextDisplay>().textstop = false;
        textWin.SetActive(false);
        EventData eventData = GameObject.Find("Movetika").GetComponent<SceneMoveT>().ReturnData();
        GameObject.Find("EventManager").GetComponent<EventExecutor>().ExecuteSceneChange(eventData);
        GameObject.Find("Guide").GetComponent<GuideText>().ChangeText(GuideText.GuideState.None);
    }
}
//会話のロックを解除
public class TalkUnlockCommand : ICommand
{
    public void Execute()
    {
        GameObject player = GameObject.FindWithTag("Player");
        player.GetComponent<talkPlayer>().UnlockTalking();
        player.GetComponent<movePlayer>().talking = 0;

        GameObject.Find("textwindow").SetActive(false);
    }
}
//連れ去りイベント専用
public class TuresariCommand : ICommand
{
    public void Execute()
    {
        GameObject.Find("textwindow2").SetActive(false);
        GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[24] = true;
        GameObject.Find("EventManager").GetComponent<StoryEvent>().TuresariMinogasi();
    }
}
//TextCを呼ぶ
public class TextCCallCommand : ICommand
{
    private string methodName;
    public TextCCallCommand(string name)
    {
        methodName = name;
    }

    public void Execute()
    {
        GameObject.Find("TextChangeManager").GetComponent<TextC>().Invoke(methodName, 0);
    }
}
//ロボットを逃がすイベント専用
public class RobotEscapeCommand : ICommand
{
    public void Execute()
    {
        var manager = GameObject.Find("MessageManager").GetComponent<MonoBehaviour>();
        manager.StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        yield return null;
        GameObject.Find("textwindow2")?.SetActive(false);
        GameObject fade = GameObject.Find("FadeoutImage"); // 名前はヒエラルキーに合わせてください
        fade.SetActive(true);
        var player = GameObject.FindWithTag("Player");
        player.GetComponent<talkPlayer>().Text(1, 53, 1);

        var display = GameObject.Find("textwindow").GetComponent<TextDisplay>();
        display.textstop = true;
        yield return new WaitForSeconds(3f);

        GameObject.Find("EventManager").GetComponent<StoryEvent>().step = 1;

        yield return new WaitForSeconds(1f);

        display.textstop = false;
        if (fade != null) fade.SetActive(false);
        GameObject.Find("textwindow")?.SetActive(false);
        player.GetComponent<talkPlayer>().UnlockTalking();
    }
}
//シーン移動
public class SceneMoveCommonCommand : ICommand
{
    public void Execute()
    {
        GameObject moveObj = GameObject.Find("SceneMove");
        var moveScript = moveObj.GetComponent<SceneMoveT>();
        var eventData = moveScript.ReturnData();
        GameObject.Find("EventManager").GetComponent<EventExecutor>().ExecuteSceneChange(eventData);
        GameObject.Find("Audio Source_BGM")?.GetComponent<SceneBGM>()?.SetAudio();
    }
}
public class StoryEndCommand : ICommand
{
    private int endNumber;
    public StoryEndCommand(int num) { endNumber = num; }

    public void Execute()
    {
        if (endNumber == 1)
        {
            GameObject.Find("EventManager").GetComponent<StoryEvent>().END1();
        }
    }
}