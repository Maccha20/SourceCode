using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BgmManage : MonoBehaviour
{
    public static BgmManage instance;
    bool sliderset=false;
    private void Awake()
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
    // Start is called before the first frame update
    [SerializeField] private Slider bgmSlider;
    private void Start()
    {
        
        this.GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("bgmV", 0.7f) ;
    }
    public void ChangeVol(float value)
    {
        this.GetComponent<AudioSource>().volume = value;
        PlayerPrefs.SetFloat("bgmV", value);
    }
    public void SetSlider()
    {

        bgmSlider = GameObject.Find("BGMslider").GetComponent<Slider>();
        bgmSlider.onValueChanged.AddListener(ChangeVol);
        sliderset = true;


    }

}
