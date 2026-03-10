using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Button_Light3 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    // Start is called before the first frame update
    public string buttonvalue;
    ALL_ButtonDark AllbuttonDark;
    CommandButton CB;


    string battlename;

    AudioSource SE;
    AudioClip cursor;
    void Start()
    {
        CB = GameObject.Find("BattleDataManager").GetComponent<CommandButton>();

        battlename = SceneManager.GetActiveScene().name;
        AllbuttonDark = GameObject.Find("AllbuttonDark").GetComponent<ALL_ButtonDark>();

        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        cursor = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[2];

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        //ˆê’U‘S•”Dark‚É
        SE.PlayOneShot(cursor);
        AllbuttonDark.AllbuttonDark();
        ShineB();

        CB.command = buttonvalue;

    }
    public void OnPointerExit(PointerEventData eventData)
    {

        
    }
    public void ShineB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.5f;
        b.color = bl;
    }
    public void DarkB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.0f;
        b.color = bl;

    }

}
