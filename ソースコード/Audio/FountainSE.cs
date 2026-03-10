using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FountainSE : MonoBehaviour
{
    //ï¨êÖÇ…ãﬂÇ√Ç≠Ç∆êÖÇÃâπÇ™ï∑Ç±Ç¶ÇÈ
    // Start is called before the first frame update
    void Start()
    {
        this.GetComponent<AudioSource>().volume = 0.2f*PlayerPrefs.GetFloat("seV", 0.7f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
