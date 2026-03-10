using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class placeName : MonoBehaviour
{

    public GameObject line;
    public GameObject text;
    private Coroutine nowcorutine;
    Text t;
    private static placeName instance;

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
    // Start is called before the first frame update
    void Start()
    {
        t = text.GetComponent<Text>();
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void DisplayName(string name, float length)//string:地名 int:ラインの長さ
    {

        nowcorutine= StartCoroutine(DisplayName2(name, length));
        
       
    }
    public void Stop()
    {
        if(nowcorutine != null)
        {
            StopCoroutine(nowcorutine);
        }
        
    }
    private IEnumerator DisplayName2(string name, float length)
    {
        
        Image lineI = line.GetComponent<Image>();
        Color linec = lineI.color;
        linec.a = 1;
        lineI.color = linec;

        line.SetActive(true);
        line.transform.localScale = new Vector3(0, 0.06f, 0);
    
        while(true)//線を表示
        {
            line.transform.localScale += new Vector3(0.15f,0,0);
            yield return new WaitForSeconds(0.01f); // 指定時間待つ
            if (line.transform.localScale.x > length)
            {
                break;
            }

        }
        //ここで地名を表示 だんだん色を濃くする
        text.SetActive(true);
        Color cl = t.color; 
        cl.a = 0f;          
        t.color = cl;       
        t.text=name;
        for (int i = 0; i < 20; i++)
        {
                cl.a = i * 0.05f;
                t.color = cl;
                yield return new WaitForSeconds(0.01f); // 指定時間待つ
        }

      
        //全て表示したら、数秒後に消す。だんだん色を薄く。
     
        yield return new WaitForSeconds(1f); // 指定時間待つ
        for (int i = 0; i < 20; i++)
        {
            cl.a = 1-(i * 0.05f);
            lineI.color = cl;
            t.color = cl;
            yield return new WaitForSeconds(0.01f); // 指定時間待つ
        }
        line.SetActive(false);
        text.SetActive(false);
        
    }
   
}
