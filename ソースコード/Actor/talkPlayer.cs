using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class talkPlayer : MonoBehaviour
{
    GameObject textwindow;
    GameObject textwindow2;
    public int textwindownumber = 0;


    private bool cantalkflag = false;//近くに会話可能オブジェクトがある。
    private List<GameObject> touchingObjects = new List<GameObject>();
    GameObject closest;
    [SerializeField]
    private int talkingLockCount = 0;
    /*
    * 会話中・イベント中など、プレイヤー操作を禁止したい理由が
    * 複数同時に発生する可能性があるため bool ではなくカウント方式を採用。
    * 0より大きい間は「会話中」とみなす。
    */

    public bool IsTalking => talkingLockCount > 0;


    GameObject currentT;
    GameObject ItemManager;
    GameObject EventM;

    //会話の開始・終了時に移動・アニメ状態を切り替える
    private void OnTalkingStateChanged(bool talking) 
    {
        var move = GetComponent<movePlayer>();

        if (talking)
        {
            move.StopAnime();
            move.talking = 1;
        }
        else
        {
            move.talking = 0;
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("cantalk") && !IsTalking)
            AddTouchingObject(collision.gameObject);
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("cantalk")&& !IsTalking)
            RemoveTouchingObject(collision.gameObject);
    }
    private void Awake()
    {
        ItemManager = GameObject.Find("ItemManager");
        EventM = GameObject.Find("EventManager");
        TalkPlayerCanvas talk = GameObject.Find("Canvas").GetComponent<TalkPlayerCanvas>();
        textwindow = talk.textwindow;
        textwindow2 = talk.textwindow2;

    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (touchingObjects.Count > 1)
            UpdateClosestObject();

        if (CanStartTalk())
            StartTalk(closest);
    }
    private bool CanStartTalk()
    {
        return cantalkflag
            && !IsTalking
            && (Input.GetKeyDown(KeyCode.Return)|| Input.GetMouseButtonDown(0))
            && closest != null
            && Time.timeScale == 1;
    }
    private void StartTalk(GameObject target)
    {
        LockTalking();

        FaceEachOther(target);

        var talkObj = target.GetComponent<cantalkObj>();

        int textN = talkObj.textnumber;
        int textL = talkObj.textlength;


        OpenTextWindow(talkObj.textwindowN, textN, textL);
    }

    //playerと、会話相手の回転
    private void FaceEachOther(GameObject target)
    {
        Vector3 look = new Vector3(target.transform.position.x, 0.1f, target.transform.position.z);
        transform.LookAt(look);

        var talkObj = target.GetComponent<cantalkObj>();
        if (talkObj.rotation)
        {
            Vector3 lookBack = new Vector3(transform.position.x, target.transform.position.y, transform.position.z);
            target.transform.LookAt(lookBack);
        }
    }
   
    //テキスト表示開始
    private void OpenTextWindow(int windowType, int textN, int textL)
    {
        if (windowType == 1)
        {
            textwindow.SetActive(true);
            textwindownumber = 1;
            textwindow.GetComponent<TextDisplay>().StartPlayText(textN, textL);
        }
        else if (windowType == 2)
        {
            textwindow2.SetActive(true);
            textwindownumber = 2;
            textwindow2.GetComponent<Text2Display>().StartPlayText(textN, textL);
        }
    }


    // 複数の会話可能オブジェクトがある場合に、
    // 最も近い相手を選び、その相手だけ会話アイコンを表示する
    private GameObject GetClosestObject()
    {
        GameObject closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        foreach (GameObject obj in touchingObjects)
        {
            float distance = Vector3.Distance(currentPosition, obj.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = obj;
            }
            if (closest != currentT)
            {
                if(currentT != null)
                    currentT.transform.Find("会話アイコン").gameObject.SetActive(false);
                closest.transform.Find("会話アイコン").gameObject.SetActive(true);
                currentT = closest;
            }

        }

        return closest;
    }
    //会話終了時
    public void Endtalk()
    {
        Invoke(nameof(EndTalkInternal), 0.01f);
        EventM.GetComponent<EventManage>().next = true;
    }

    private void EndTalkInternal()
    {
        UnlockTalking();
    }

   
    //会話呼び出し。主にイベントで仕様
    public void Text(int displaynumber, int textnumber,int textlength)
    {
        GetComponent<movePlayer>().talking = 1;
        this.gameObject.GetComponent<movePlayer>().StopAnime();
        if (displaynumber == 1)
        {
            textwindow.SetActive(true);
            textwindownumber = 1;
            textwindow.GetComponent<TextDisplay>().StartPlayText(textnumber, textlength);
        }
        else if(displaynumber == 2)
        {
            textwindow2.SetActive(true);
            textwindownumber = 2;
            textwindow2.GetComponent<Text2Display>().StartPlayText(textnumber, textlength);
        }
        
    }
    public void Setclosest(GameObject _object)
    {
        closest = _object;
        cantalkflag = true;
    }

    //範囲内の会話可能オブジェクトをリストに追加
    private void AddTouchingObject(GameObject obj)
    {
        if (!touchingObjects.Contains(obj))
            touchingObjects.Add(obj);

        UpdateClosestObject();
    }

    private void RemoveTouchingObject(GameObject obj)
    {
        if (touchingObjects.Contains(obj))
            touchingObjects.Remove(obj);

        // 離れたオブジェクトのアイコンを消す
        ShowTalkIcon(obj, false);

        UpdateClosestObject();
    }

    private void UpdateClosestObject()
    {
        if (touchingObjects.Count == 0)
        {
            closest = null;
            cantalkflag = false;
            return;
        }

        GameObject prevClosest = closest;
        closest = GetClosestObject();

        // アイコン更新
        if (prevClosest != closest)
        {
            if (prevClosest != null)
                ShowTalkIcon(prevClosest, false);

            ShowTalkIcon(closest, true);
        }

        cantalkflag = true;
    }

    private void ShowTalkIcon(GameObject obj, bool show)
    {
        if (obj == null) return;

        Transform icon = obj.transform.Find("会話アイコン");
        if (icon != null)
            icon.gameObject.SetActive(show);
    }

    // 会話・イベント開始時に呼ばれる。
    // talkingLockCount を増やし、最初のロック時のみ状態変化処理を行う
    public void LockTalking()
    {
        talkingLockCount++;

        if (talkingLockCount == 1)
            OnTalkingStateChanged(true);
    }

    // 会話・イベント終了時に呼ばれる。
    // すべてのロックが解除されたタイミングで通常状態に戻す。
    public void UnlockTalking()
    {
        talkingLockCount--;

        if (talkingLockCount < 0)
            talkingLockCount = 0;

        if (talkingLockCount == 0)
            OnTalkingStateChanged(false);
    }

}
