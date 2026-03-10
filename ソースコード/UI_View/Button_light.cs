using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Button_light : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float Light=0.3f;
    public bool itembutton = false;
    public string explain;
    Message2Manager message2Manager;
    AudioSource SE;
    AudioClip cursor;
    // Start is called before the first frame update
    void Start()
    {
        if (SceneManager.GetActiveScene().name!="Start")
        {
            message2Manager = GameObject.Find("MessageManager").GetComponent<Message2Manager>();

        }
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        cursor = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[2];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerEnter(PointerEventData eventData)
    {

        ShineB();
        SE.PlayOneShot(cursor);
        if (itembutton)
        {
            message2Manager.textw3_explain .text= explain;
        }
        
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (itembutton)
        {
            if (!GameObject.Find("itemshopW").GetComponent<ItemBuy>().choosing)
            {
                DarkB();
            }
        }
        else
        {
            DarkB();
        }
           
    }
    public void ShineB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = Light;
        b.color = bl;
    }
    public void DarkB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0f;
        b.color = bl;
        //ボタンが押されていて、別ウィンド(セーブとロード等)が開かれているときは光りっぱなしにしたい。？？
    }


}
