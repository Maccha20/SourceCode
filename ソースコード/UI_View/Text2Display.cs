using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;


public class Text2Display : MonoBehaviour
{
    public string[] texts;

    float interval = 0.04f;

    public TextMeshProUGUI uiText;

    public Text upTT;
    public Text downTT;
    public Image charaimage;
    public Text talkingCharaname;

    AudioSource SESource;  // SEを鳴らすAudioSource
    public AudioClip text_SE;         // 鳴らしたいSE
    public AudioClip next;



    public GameObject SelectW;
    public bool textstop;
    int currenttextnumber;
    int endtextnumber;

    int selectFlag;
    bool isTextFinished;
    bool skipInterval;
    public GameObject gonext;



    Message2Manager messageManage;
    movePlayer movePlayer;
    talkPlayer talkPlayer;


    // Start is called before the first frame update
    void Start()
    {
        textstop = false;
        movePlayer = GameObject.FindWithTag("Player").GetComponent<movePlayer>();
        movePlayer.talking = 1;
        SESource=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (isTextFinished && (Input.GetKeyDown(KeyCode.Return)||Input.GetMouseButtonDown(0)) && !textstop)
        {
            currenttextnumber++;
            skipInterval = false;
            isTextFinished = false;
            //Debug.Log("現在のテキスト番号：" + currenttextnumber);
            selectFlag = messageManage.m[currenttextnumber - 1].select;
            if (!(selectFlag == 0))
            {
                ShowSelectWindow();
            }
            else if (currenttextnumber > endtextnumber)
            {
                EndMessage();
            }
            else
            {
               // SESource.PlayOneShot(next);
                skipInterval = false;
                StartCoroutine(Playtext(currenttextnumber));
            }
        }
        else if (!isTextFinished  && (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
        {
            skipInterval = true;

        }

    }
    public void StartPlayText(int textnumber, int textlength)
    {

        movePlayer = GameObject.FindWithTag("Player").GetComponent<movePlayer>();
        talkPlayer = GameObject.FindWithTag("Player").GetComponent<talkPlayer>();
        messageManage = GameObject.Find("MessageManager").GetComponent<Message2Manager>();
        currenttextnumber = textnumber;
        endtextnumber = textnumber + textlength - 1;
        //Debug.Log("現在のテキスト番号：" + currenttextnumber);
        //Debug.Log("おわりの番号：" + endtextnumber);
        StartCoroutine(Playtext(currenttextnumber));
    }
    public IEnumerator Playtext(int textn)
    {
       
        SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        //命令を実行
        int eventID = messageManage.m[textn].functionnumber + 100;
        if (messageManage.Event[eventID] != null)
        {
            foreach (string[] rowData in messageManage.Event[eventID])
            {
                ICommand cmd = CommandComposer.Generate(rowData);
                if (cmd != null)
                {
                    cmd.Execute();
                }
            }
        }


        // 画像と名前をセット
        charaimage.sprite = messageManage.charaImageList[messageManage.m[textn].imagenumber];
        talkingCharaname.text = messageManage.m[textn].charaname;

        
        skipInterval = false;
        isTextFinished = false;

        string fullText = messageManage.m[textn].text;
        uiText.text = fullText;

        uiText.ForceMeshUpdate();


        float charInterval = interval;
        int visibleCount = 0;
        int totalCharCount = uiText.textInfo.characterCount;

        // 最初は何も表示しない
        uiText.maxVisibleCharacters = 0;
        yield return new WaitForSeconds(0.05f); // 最初の待機
        while (visibleCount < totalCharCount)
        {

            visibleCount++;
            uiText.maxVisibleCharacters = visibleCount;

            SESource.PlayOneShot(text_SE);

            // 一気に表示
            if (skipInterval )
            {
                skipInterval = false;
                uiText.maxVisibleCharacters = totalCharCount;
                yield return new WaitForSeconds(0.15f);
                break;
            }


            yield return new WaitForSeconds(charInterval);
        }
        isTextFinished = true;
    }
    public void TalkContinue(string flag)
    {
        if (flag == "up")
        {
            currenttextnumber = messageManage.s[selectFlag].upnumber;
            endtextnumber = currenttextnumber + messageManage.s[selectFlag].upL - 1;
            StartCoroutine(Playtext(currenttextnumber));
        }
        if (flag == "down")
        {
            currenttextnumber = messageManage.s[selectFlag].downnumber;
            endtextnumber = currenttextnumber + messageManage.s[selectFlag].downL - 1;
            StartCoroutine(Playtext(currenttextnumber));
        }
    }
    void ShowSelectWindow()
    {
        SelectW.SetActive(true);
        upTT.text = messageManage.s[selectFlag].upT;
        downTT.text = messageManage.s[selectFlag].downT;
        isTextFinished = false;
    }

    void EndMessage()
    {
        movePlayer.talking = 0;
        talkPlayer.Endtalk();
        gameObject.SetActive(false);
    }

}
