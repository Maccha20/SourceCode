using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
//using static System.Net.Mime.MediaTypeNames;

public class TextDisplay : MonoBehaviour
{
    public string[] texts;
    float interval=0.04f;

    public TextMeshProUGUI uiText;
    AudioSource SESource;  // SEを鳴らすAudioSource
    public AudioClip text_SE;         // 鳴らしたいSE
    public AudioClip next;

    public Text upTT;
    public Text downTT;

    public GameObject SelectW;
    MessageManage messageManage;
    movePlayer movePlayer;
    talkPlayer talkPlayer;
    int currenttextnumber;
    int endtextnumber;

    int selectFlag;           
    bool isTextFinished;     
    bool skipInterval;
    public GameObject gonext;
    public bool textstop=false;


    // Start is called before the first frame update
    void Start()
    {
        textstop = false;
        SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();

        movePlayer.talking = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (isTextFinished&& (Input.GetKeyDown(KeyCode.Return)||Input.GetMouseButtonDown(0)) && !textstop)
        {
            currenttextnumber++;
            selectFlag = messageManage.m[currenttextnumber - 1].select;
            if (!(selectFlag==0))
            {
                ShowSelectWindow();
            }
            else if (currenttextnumber > endtextnumber)
            {
                EndMessage();
            }
            else
            {
                //SESource.PlayOneShot(next);
                StartCoroutine(Playtext(currenttextnumber));
            }
            }        
            else if (!isTextFinished  && (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
            {
                skipInterval = true;

            }

        }
    public void StartPlayText(int textnumber,int textlength)
    {
        messageManage = GameObject.Find("MessageManager").GetComponent<MessageManage>();
        movePlayer = GameObject.FindWithTag("Player").GetComponent<movePlayer>();
        talkPlayer = GameObject.FindWithTag("Player").GetComponent<talkPlayer>();
        currenttextnumber = textnumber;
        endtextnumber=textnumber+textlength-1;
        StartCoroutine(Playtext(currenttextnumber));
    }
    public IEnumerator Playtext(int textn)
    {
        SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();

        //命令を実行
        int eventID = messageManage.m[textn].functionnumber;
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
            if (skipInterval)
            {
                skipInterval = false;
                uiText.maxVisibleCharacters = totalCharCount;
                yield return new WaitForSeconds(0.15f);
                break;
            }


            yield return new WaitForSeconds(charInterval);
        }
        isTextFinished= true;

    }
    public void TalkContinue(string flag)
    {
        if (flag == "up")
        {
            currenttextnumber = messageManage.s[selectFlag].upnumber;
            endtextnumber= currenttextnumber+messageManage.s[selectFlag].upL-1;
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
