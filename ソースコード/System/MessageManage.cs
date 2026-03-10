using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using System.IO;

public class Talk
{
    public string text;
    public int select;
    public int functionnumber;

    public Talk(string text, int flag,int functionnumber)
    {
        this.text = text;
        this.select = flag;
        this.functionnumber = functionnumber;
    }
}
public class Select
{
    
    public int upnumber;
    public int upL;
    public int downnumber;
    public int downL;
    public string upT;
    public string downT;
    

    public Select(int upnumber, int upL, int downnumber, int downL, string upT, string downT)
    {

        this.upnumber = upnumber;
        this.upL = upL;
        this.downnumber = downnumber;
        this.downL = downL;
        this.upT = upT;
        this.downT = downT;

    }

}
public class MessageManage : MonoBehaviour
{

    public List<Select> s=new List<Select>();
    public List<Talk> m = new List<Talk>();
    public List<string[]>[] Event = new List<string[]>[301];

    public Dictionary<int, Action> eventMap = new Dictionary<int, Action>();


    private void Awake()
    {
        SetMessage();
    }
    void SetMessage()
    {
        // リストをクリアして初期化
        m.Clear();
        s.Clear();
        while (m.Count <= 300) m.Add(null); 
        while (s.Count < 10) s.Add(null);

        // --- セリフ読みだし ---
        TextAsset csvM = Resources.Load<TextAsset>("csv/MessageData");
        if (csvM != null)
        {
            string[] lines = csvM.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++) // 1行目はIDなので飛ばす
            {
                string[] data = lines[i].Split(',');
                if (data.Length < 4) continue;

                int id = int.Parse(data[0]);
                string text = data[1].Replace("\\n", "\n"); // 改行を戻す
                int selectFlag = int.Parse(data[2]);
                int EventID = int.Parse(data[3]);

                m[id] = new Talk(text, selectFlag, EventID);
            }
        }

        // --- 選択肢読みだし ---
        TextAsset csvS = Resources.Load<TextAsset>("csv/SelectData");
        if (csvS != null)
        {
            string[] lines = csvS.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');
                if (data.Length < 7) continue;

                int id = int.Parse(data[0]);
                int upN = int.Parse(data[1]);
                int upL = int.Parse(data[2]);
                int downN = int.Parse(data[3]);
                int downL = int.Parse(data[4]);
                string upT = data[5];
                string downT = data[6];

                s[id] = new Select(upN, upL, downN, downL, upT, downT);
            }
        }
        //イベントファイル読み出し
        TextAsset csvE = Resources.Load<TextAsset>("csv/EventData");
        if (csvE != null)
        {
            string[] lines = csvE.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');
                if (data[0] == "") continue;
                int id = int.Parse(data[0]);
                if (Event[id] == null) Event[id] = new List<string[]>();
                Event[id].Add(data);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
