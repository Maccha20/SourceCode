using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ALL_ButtonDark : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject AttackButton;
    public GameObject ItemButton;
    public GameObject ProtectButton;
    public GameObject MazicButton;

    public GameObject[] itembutton;
    public GameObject[] mahoubutton1;
    public GameObject[] mahoubutton2;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AllbuttonDark()
    {
        AttackButton.GetComponent<Button_Light3>().DarkB();
        ItemButton.GetComponent<Button_Light3>().DarkB();
        ProtectButton.GetComponent<Button_Light3>().DarkB();
        MazicButton.GetComponent<Button_Light3>().DarkB();
    }
    public void ItemButtonDark()
    {
        for (int i = 0; i < itembutton.Length; i++)
        {
            itembutton[i].GetComponent<ItemButtonLight>().DarkB();
        }
    }
    public void MahouButtonDark()
    {
        for (int i = 0; i < mahoubutton1.Length; i++)
        {
            mahoubutton1[i].GetComponent<mahouButtonLight>().DarkB();
        }
        for (int i = 0; i < mahoubutton2.Length; i++)
        {
            mahoubutton2[i].GetComponent<mahouButtonLight>().DarkB();
        }
    }
}
