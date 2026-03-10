using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CommandComposer 
{
    public static ICommand Generate(string[] row)
    {
        if (row == null || row.Length == 0) return null;

        string commandType = row[1];

        switch (commandType)
        {
            case "FLAG":
                int index = int.Parse(row[2]);
                bool val = bool.Parse(row[3]);

                return new FlagCommand(index, val);
            case "SE":
                int id = int.Parse(row[2]);
                return new SECommand(id);
            case "HEAL":
                return new HealCommand();
            case "MONEY":
                int  amount = int.Parse(row[2]);
                return new MoneyCommand(amount);
            case "SOUBIGET":
                string name = row[2];
                return new SoubiGetCommand(name);
            case "SOUBISET":
                string soubiname = row[2];
                string type = row[3];
                return new SoubiSetCommand(soubiname,type);
            case "ITEMGET":
                string itemName = row[2];
                int ItemAmount = int.Parse(row[3]);
                return new ItemGetCommand(itemName,ItemAmount);
            case "TALK":
                int windowNumber = int.Parse(row[2]);
                int startNumber = int.Parse(row[3]);
                int textLength = int.Parse(row[4]);
                return new TalkStartCommand(windowNumber, startNumber, textLength);
            case "HIDE":
                string hidename = row[2];
                return new SetActiveFalse(hidename);
            case "STEP":
                int num = int.Parse(row[2]);
                return new StoryStep(num);
            case "GUIDE":
                return new GuideCommand(row[2]);
            case "ITEMSHOP":
                return new ShopOpenCommand(int.Parse(row[2]));
            case "ENCOUNT":
                string battletype = row[2];
                int eventID = int.Parse(row[3]);
                return new EncountCommand(battletype,eventID);
            case "WAIT":
                return new WaitStopCommand(row[2],float.Parse(row[3]));
            case "TIKA_MOVE":
                return new TikaMoveCommand();
            case "TALK_UNLOCK":
                return new TalkUnlockCommand();
            case "TURESARI":
                return new TuresariCommand();
            case "TEXTC":
                return new TextCCallCommand(row[2]);
            case "RobotEscape":
                return new RobotEscapeCommand();
            case "SCENEMOVE":
                return new SceneMoveCommonCommand();
            case "STORY_END":
                return new StoryEndCommand(int.Parse(row[2]));
            default:
                Debug.LogError("–¢’è‹`‚Ì–½—ß‚Å‚·");
                return null;
        }
    }

}
