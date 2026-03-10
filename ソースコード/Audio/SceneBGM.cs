using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneBGM : MonoBehaviour
{
    [SerializeField]
    public AudioClip[] bgm;
    AudioSource bgmsource1;
    AudioSource bgmsource2;
    AudioClip set1;
    AudioClip set2;


    // Start is called before the first frame update

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetAudio()
    {
        if (SceneManager.GetActiveScene().name != "SampleScene")
        {
            bgmsource1 = GetComponent<AudioSource>();
            bgmsource2 = GameObject.Find("Audio Source_BGM2").GetComponent<AudioSource>();
        }

        switch (SceneManager.GetActiveScene().name)
        {
            case "forest1":
                set1 = bgm[0];//ä¬ã´âπ
                set2 = null;
                break;
            case "forest2":
                set1 = bgm[0];
                set2 = bgm[1];//ínè„ëw
                break;

            case "village1":
            case "village2":
            case "village_elevator":
                set1 = bgm[0];
                set2 = bgm[2];//ë∫
                break;
            case "Battle":
                set1 = null;
                set2 = null;

                break;
            case "SampleScene":
                set1 = null;
                set2 = null;

                break;
            case "2elevator_villageA2":
            case "3villageA":
            case "4villageA_cave":
            case "6villageA2":
            case "7villageA_B":
            case "10villageB_r":
            case "11villageB_forest":
            case "9villageB_l":
            case "8villageB":
            case "12forest_grassland":
            case "13forest2_glassland":
            case "14grassland_villageC":
            case "15villageC":
            case "16villageC_elevator2":
                set1 = bgm[3];
                set2 = null;
                break;

  
            default:
                set1 = null;
                set2 = null;

                break;



        }
        if (SceneManager.GetActiveScene().name != "SampleScene")
        {
            if (bgmsource1.clip != set1)
            {
                bgmsource1.clip = set1;
                bgmsource1.Play();
            }
            if (bgmsource2.clip != set2)
            {
                bgmsource2.clip = set2;
                bgmsource2.Play();
            }
        }

        
    }
}
