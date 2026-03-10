using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationSqript : MonoBehaviour
{
    AudioSource se;
    AudioClip glass1;
    AudioClip sand;
    AudioClip playse;


    GameObject currentEffect;
    void walkSE()
    {
        se.PlayOneShot(playse);
    }
    // Start is called before the first frame update
    void Start()
    {
        se=GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        glass1= GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[0];
        sand= GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[1];
        int number = PlayerPrefs.GetInt("walkSE", 0);
        playse = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[number];
        PlayerPrefs.SetInt("walkSE", 0);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "ground")
        {
            playse = sand;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "ground")
        {
            playse = glass1;
        }
    }
}
