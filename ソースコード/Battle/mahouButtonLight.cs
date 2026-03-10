using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class mahouButtonLight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{


    Text explainMahou;
    public string MahouExplainT;
    public string mahoutype;//enemy, friend, enemywide,friendwide
    CommandButton CB;

    AudioSource SE;
    AudioClip cursor;
    string battlename;

    void Start()
    {

        SE = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        cursor = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[2];
        CB = GameObject.Find("BattleDataManager").GetComponent<CommandButton>();
    
        battlename = SceneManager.GetActiveScene().name;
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
        bl.a = 0.4f;
        b.color = bl;
        explainMahou = GameObject.Find("Textiroiro").GetComponent<Text>();
        explainMahou.text = MahouExplainT;
        //さらに、アイテムの説明文を表示
    }
    public void DarkB()
    {
        Image b = GetComponent<Image>();
        Color bl = b.color;
        bl.a = 0.0f;
        b.color = bl;
        explainMahou = GameObject.Find("Textiroiro").GetComponent<Text>();
        explainMahou.text = "";

    }
    public void MahouSelect()
    {

        CB.Notes.SetActive(true);
        DarkB();
        string mahouname = this.gameObject.name;
        CB.actvalue2 = mahouname;
        CB.friendW.SetActive(true);
        CB.MahouW1.SetActive(false);//まほうウィンドゥ２も消すように。
        CB.MahouW2.SetActive(false);
        if (mahoutype == "enemy")
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {
                    enemy.GetComponent<EnemyStatus>().choosing = true;
                }

            }
            Text t = CB.text.GetComponent<Text>();
            t.text = "どの敵に技をつかう？";
        }
        else if (mahoutype == "friend")
        {
            GameObject[] friends = GameObject.FindGameObjectsWithTag("Friend");
            foreach (GameObject friend in friends)
            {
                if (friend != null)
                {
                    if (friend.GetComponent<PlayerStatus>() != null)
                    {
                        friend.GetComponent<PlayerStatus>().choosing = true;
                    }
                    else
                    {
                        friend.GetComponent<GirlStatus>().choosing = true;
                    }
                }

            }
            Text t = CB.text.GetComponent<Text>();
            t.text = "だれにまほうをつかう？";
        }
    }





}

