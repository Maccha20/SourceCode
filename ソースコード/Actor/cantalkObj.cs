using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cantalkObj : MonoBehaviour
{
    public int textwindowN = 1;

    public int textnumber;
    public int textlength;

    public string memo;

    public bool rotation = false;

    GameObject talkicon;

    void Start()
    {
        talkicon = transform.Find("会話アイコン").gameObject;
    }
    private void OnTriggerExit(Collider other)
    {
        // 離れたら消す
        if (other.CompareTag("Player"))
        {
            if (talkicon != null) talkicon.SetActive(false);
        }
    }

}
