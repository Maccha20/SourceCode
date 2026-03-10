using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartUsage : MonoBehaviour
{
    public GameObject Usage1;
    public GameObject Usage2;
    public GameObject FirstText;//ÉZÉäÉtÇÃêiÇﬂï˚Çã≥Ç¶ÇƒÇ≠ÇÍÇÈ
    

    AudioSource SE;
    AudioClip book;

    int page;
    // Start is called before the first frame update
    void Start()
    {
        page = 0;
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        book = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[15];
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.X)&&page==2) {
            Usage1.SetActive(false);
            Usage2.SetActive(false);
            page = 0;
            GameObject.Find("EventManager").GetComponent<StoryEvent>().step = 1;
            SE.PlayOneShot(book);
        }
    }
    public void Next()
    {
        page = 2;
        Usage1.SetActive(false);
        Usage2.SetActive(true);
        SE.PlayOneShot(book);
    }
    public void Back()
    {
        page= 1;
        Usage1.SetActive(true);
        Usage2.SetActive(false);
        SE.PlayOneShot(book);
    }
    public void FirstTextShow()
    {
        FirstText.SetActive(true);
    }
    
}
