using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SEManager : MonoBehaviour
{
    public static SEManager instance;
    bool sliderset = false;

    GameObject[] audioSource=new GameObject[2];

    public AudioClip[] se;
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
    [SerializeField] private Slider seSlider;
    private void Start()
    {

        this.GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("seV", 0.7f);
        audioSource[0] = GameObject.Find("Audio Source_BGM");
        audioSource[1] = GameObject.Find("Audio Source_BGM2");

    }
    public void ChangeVol(float value)
    {
        this.GetComponent<AudioSource>().volume = value;
        PlayerPrefs.SetFloat("seV", value);
        if (GameObject.Find("ネコの噴水") != null)
        {
            GameObject.Find("ネコの噴水").GetComponent<AudioSource>().volume = value * 0.2f;
        }
    }
    public void SetSlider()
    {
        if (!sliderset)
        {
            seSlider = GameObject.Find("SEslider").GetComponent<Slider>();
            seSlider.onValueChanged.AddListener(ChangeVol);
            audioSource[0].GetComponent<BgmManage>().SetSlider();
            audioSource[1].GetComponent<BGMManager2>().SetSlider();
        }
  
    }
    public void PlaySE(int id)
    {
        if (id >= 0 && id < se.Length)
        {
            this.GetComponent<AudioSource>().PlayOneShot(se[id]);
        }
        else
        {
            Debug.LogWarning($"SEのID {id} が配列の範囲外です！");
        }
    }
}
