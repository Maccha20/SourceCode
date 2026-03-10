using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


// シーン遷移を実際に実行するクラス
public class EventExecutor : MonoBehaviour
{

    SaveDataManage svmn;  //データ管理
    GameObject blackimage;　//フェードアウト用の黒いパネル
    AudioSource se;
    [SerializeField]
    AudioClip movemap;

    float fadeDuration = 0.25f;// フェードにかける時間
    private void Start()
    {
        svmn = GameObject.Find("SaveManager").GetComponent<SaveDataManage>();
        blackimage = GameObject.Find("blackimage");
        se = GameObject.Find("Audio Source_SE").GetComponent<AudioSource>();
    }


    public void ExecuteSceneChange(EventData data)
    {
        //移動先シーンの場所名やシーン名をデータに保持
        svmn.nowdata.placeN = data.placeName;
        svmn.nowdata.SceneN = data.sceneName;

        //移動後のプレイヤーの座標・回転を簡易保存
        PlayerPrefs.SetFloat("position.x", data.position.x);
        PlayerPrefs.SetFloat("position.z", data.position.z);
        PlayerPrefs.SetFloat("rotation", data.rotation_y);
        PlayerPrefs.Save();

        //遷移演出開始
        StartCoroutine(Transition(data.sceneName,data.placeN,data.length, data.placeName));
    }

    //フェードアウト→シーン読込→フェードイン の一連の流れ
    private IEnumerator Transition(string scenename,bool placeN,int length,string placeName)
    {

        var place = GetComponent<placeName>();
        place.Stop();
        place.line.SetActive(false);
        place.text.SetActive(false);

        Image fadeout = blackimage.GetComponent<Image>();
        Color color = fadeout.color;
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = fadeout.color.a + 3 * Time.deltaTime;
            fadeout.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        se.PlayOneShot(movemap);
        // 最後に完全な黒で止めておく
        fadeout.color = new Color(color.r, color.g, color.b, 1f);

        SceneManager.LoadScene(scenename);
        yield return new WaitForSeconds(0.3f);
        fadeout.color = new Color(color.r, color.g, color.b, 0f);
        if (placeN)
        {
            GetComponent<placeName>().DisplayName(placeName, length);
        }
        

    }
}