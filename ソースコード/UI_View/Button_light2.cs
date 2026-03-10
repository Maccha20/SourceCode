using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Button_light2 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    AudioSource SE;
    AudioClip cursor;
    //セーブとロードボタンで使う
    // Start is called before the first frame update
    void Start()
    {
        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        cursor = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[2];
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        SE.PlayOneShot(cursor);
        ShineB();

    }
    public void OnPointerExit(PointerEventData eventData)
    {

        DarkB();
    }
    public void ShineB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.8f;
        b.color = bl;
    }
    public void DarkB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.3f;
        b.color = bl;
        
    }
}
