using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenueButtonDark : MonoBehaviour
{
    [SerializeField]
    private List<Button_light> MenueButton = new List<Button_light>();//メニュー画面
    [SerializeField]
    private List<Button_light2> SaveButton=new List<Button_light2>();
    [SerializeField]
    private List<Button_light2> LoadButton = new List<Button_light2>();
    [SerializeField]
    private List<ItemBlight_Menue> ItemButton = new List<ItemBlight_Menue>();
    [SerializeField]
    private List<Button_light> ItemWhoButton = new List<Button_light>();
    [SerializeField]
    private List<Button_light> ItemShopButton = new List<Button_light>();


    private static MenueButtonDark instance;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void Awake()
    {


        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);  // 既にインスタンスがあるなら自分を破棄する
        }


    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void DarkMenue()
    {
        for(int i=0;i<MenueButton.Count;i++)
        {
            MenueButton[i].DarkB();
        }
    }
    public void DarkSave()
    {
        for (int i = 0; i < SaveButton.Count; i++)
        {
            SaveButton[i].DarkB();
        }
    }
    public void DarkLoad()
    {
        for (int i = 0; i < LoadButton.Count; i++)
        {
            LoadButton[i].DarkB();
        }
    }
    public void DarkItem()
    {
        for (int i = 0; i < ItemButton.Count; i++)
        {
            ItemButton[i].DarkB();
        }
    }
    public void DarkItemShop()
    {
        for (int i = 0; i < ItemShopButton.Count; i++)
        {
            ItemShopButton[i].DarkB();
        }
    }
    public void DarkWho()
    {
        for (int i = 0; i < ItemWhoButton.Count; i++)
        {
            ItemWhoButton[i].DarkB();
        }
    }
}
