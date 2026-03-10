using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeInText : MonoBehaviour
{
    Text image;
    [SerializeField]
    GameObject buttonL;
    [SerializeField]
    GameObject buttonR;
    PlayerStatusBase plsb;
    GirlStatusBase glsb;

    AudioSource se;
    AudioClip click;

    public GameObject FadeoutImage;
    // Start is called before the first frame update
    void Start()
    {
        image=GetComponent<Text>();
        StartCoroutine(FadeIn());
        plsb = GameObject.Find("PlayerStatusBase").GetComponent<PlayerStatusBase>();
        glsb = GameObject.Find("PlayerStatusBase").GetComponent<GirlStatusBase>();
        se = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        click = GameObject.Find("Audio Source_SE").GetComponent<SEManager>().se[13];
    }

    // Update is called once per frame
    IEnumerator FadeIn()
    {
        yield return null;
        Color color = image.color;
        color.a = 0;
        image.color = color;
        float time = 0;
        while (time < 1)
        {
            time += Time.deltaTime;
            color.a += Time.deltaTime;
            image.color = color;

            yield return null;
        }
        color.a = 1;
        image.color = color;
        yield return new WaitForSeconds(0.8f);
        //à»â∫Ç≈è„Ç…à⁄ìÆ
        float y = 0;
        while (y < 60)
        {
            y+= Time.deltaTime*66;
            GetComponent<RectTransform>().anchoredPosition = new Vector3(0, y, 0);
            yield return null;
        }
        //É{É^Éìèoåª
        buttonL.SetActive(true);
        buttonR.SetActive(true);
    }
    public void GoTitle()//0
    {
        StartCoroutine(Move_C(0));
    }
    public void Return()//ïúäà//1
    {
        StartCoroutine(Move_C(1));
    }
    IEnumerator Move_C(int n)
    {
        yield return null;
        se.PlayOneShot(click);
        FadeoutImage.SetActive(true);
        Image fadeout = FadeoutImage.GetComponent<Image>();
        Color color = fadeout.color;
        color.a = 0;
        fadeout.color = color;
        float time = 0;
        while (time < 1)
        {
            time += Time.deltaTime;
            color.a += Time.deltaTime;
            fadeout.color = color;

            yield return null;
        }
        color.a = 1;
        fadeout.color = color;
        if(n== 0)
        {
            
            SceneManager.LoadScene("Start");
        }
        else
        {
            SaveDataManage svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
            svmn.nowdata.money -= svmn.nowdata.money / 2;

            svmn.nowdata.HP = plsb.StatusOfLevel[svmn.nowdata.level].maxHP;
            svmn.nowdata.G_HP = glsb.StatusOfLevel[svmn.nowdata.G_level].maxHP;
            svmn.nowdata.MP = plsb.StatusOfLevel[svmn.nowdata.level].maxMP;
            svmn.nowdata.G_MP = glsb.StatusOfLevel[svmn.nowdata.G_level].maxMP;
            SceneManager.LoadScene(svmn.nowdata.SceneN);
            int Areanumber = PlayerPrefs.GetInt("Areanumber", 0);
            if (Areanumber >= 19)
            {
                PlayerPrefs.SetInt("battle", 10);//ì¡éÍêÌì¨Ç≈ïâÇØÇΩÇ∆Ç´
            }
            else
            {
                PlayerPrefs.SetInt("battle", 1);//í èÌêÌì¨Ç≈ïâÇØÇΩèÍçá
            }
          
            GameObject.Find("Canvas").GetComponent<Menue>().battle = false;
            GameObject.Find("Guide").GetComponent<GuideText>().Guidetext.gameObject.SetActive(true);
        }

    }
}
