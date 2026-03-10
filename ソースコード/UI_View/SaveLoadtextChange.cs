using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Menue;

public class SaveLoadtextChange : MonoBehaviour
{

    public GameObject[] Slevelt = new GameObject[3];
    public GameObject[] Llevelt = new GameObject[3];

    public GameObject[] SPlaceN = new GameObject[3];
    public GameObject[] LPlaceN = new GameObject[3];

    GameObject svmn;
    public GameObject blackImage;
    SaveDataManage s;

    public GameObject MenueImage;
    public GameObject SaveorLoadB;
    public GameObject LoadWindow;
    
    // Start is called before the first frame update
    void Start()
    {
        svmn = GameObject.Find("SaveManager");
        s=svmn.GetComponent<SaveDataManage>();
        //s.Resetinspector();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SaveOpen()
    {
        for(int i = 0; i < 3; i++)
        {
            PlayerData saveSlot = s.saveSlot[i];
            if (saveSlot !=null)
            {
                Slevelt[i].GetComponent<Text>().text = "Level : " + saveSlot.level.ToString();
                SPlaceN[i].GetComponent<Text>().text = saveSlot.placeN;

            }
            else
            {
                Slevelt[i].GetComponent<Text>().text = "";
                SPlaceN[i].GetComponent<Text>().text = "No Data";
            }
        }


    }
    public void LoadOpen()
    {
        for (int i = 0; i < 3; i++)
        {
            PlayerData Data = s.saveSlot[i];
            if (Data!= null)
            {
                Llevelt[i].GetComponent<Text>().text = "Level : " + Data.level.ToString();
                LPlaceN[i].GetComponent<Text>().text = Data.placeN;

            }
            else
            {
                Llevelt[i].GetComponent<Text>().text = "";
                LPlaceN[i].GetComponent<Text>().text = "No Data";
            }
        }
    }
    public void Save1()
    {
        s.SaveData1();
    }
    public void Save2()
    {
        s.SaveData2();
    }
    public void Save3()
    {
        s.SaveData3();
    }
    public void Load1()
    {
        s.LoadButton1();
    }
    public void Load2()
    {
        s.LoadButton2();
    }
    public void Load3()
    {
        s.LoadButton3();
    }
    public void BlackImageOn()
    {
        
        SaveorLoadB.SetActive(false);
        LoadWindow.SetActive(false);
        MenueImage.SetActive(false);
        GameObject.Find("Canvas").GetComponent<Menue>().state = MenuState.Closed;
    }

}
