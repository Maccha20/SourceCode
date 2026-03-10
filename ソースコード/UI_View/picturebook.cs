using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


/// 図鑑システムの管理クラス
/// 敵データの表示切り替え、フェード演出を制御する
public class picturebook : MonoBehaviour
{
    // Start is called before the first frame update
    int number = 1;
    int amount;

    [Serializable]
    struct EnemyData
    {
        public string name;
        [TextArea(3, 10)]
        public string info;
        [TextArea(3, 10)]
        public string explain;
        public Sprite Main;
        public Sprite Color1;
        public Sprite Color2;

        public Color color1;
        public Color color2;

    }

    [SerializeField] private EnemyData[] monsters;


    public TextMeshProUGUI NameText;
    public TextMeshProUGUI NumberText;
    public TextMeshProUGUI InfoText;
    public TextMeshProUGUI ExplainText;
    public Image MainImage;
    public Image Color1Image;
    public Image Color2Image;
    public Image FadeImage;

    AudioSource SESource;
    AudioClip nextpage;

    [SerializeField]
    bool fading = false;



    void Start()
    {
        amount = monsters.Length - 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow)&&!fading) {
            number = (number - 1) == 0 ? amount : number - 1;
            StartCoroutine(Fade());
        }

        if (Input.GetKeyDown(KeyCode.RightArrow)&&!fading) {
            number = (number + 1) == amount + 1 ? 1 : number + 1;
            StartCoroutine(Fade());
        } 

    }
    public void UpdateZukan()
    {
        if(SESource==null) SESource = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
        if(nextpage==null) nextpage = SESource.gameObject.GetComponent<SEManager>().se[15];
        EnemyData enemyData;
        if (PlayerPrefs.GetInt("monster" + number, 0) == 1) enemyData = monsters[number];
        else enemyData = monsters[0];

        NumberText.text = "No." + number;
        NameText.text = enemyData.name;
        InfoText.text = enemyData.info;
        ExplainText.text = enemyData.explain;
        MainImage.sprite = enemyData.Main;
        Color1Image.sprite= enemyData.Color1;
        Color2Image.sprite= enemyData.Color2;
        Color1Image.color = enemyData.color1;
        Color2Image.color = enemyData.color2;
        SESource.PlayOneShot(nextpage);
    }
    IEnumerator Fade()
    {
        fading = true;
        Color color = FadeImage.color;
        float alpha = color.a;
        while (alpha < 1)
        {
            alpha += 7 * Time.unscaledDeltaTime;
            alpha = Mathf.Clamp01(alpha);
            FadeImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        UpdateZukan();
        while (alpha> 0)
        {
            alpha -=  7 * Time.unscaledDeltaTime;
            alpha = Mathf.Clamp01(alpha);
            FadeImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        fading = false;
    }
}
