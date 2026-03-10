using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal; // URP DecalProjector用

public class eyeclose : MonoBehaviour
{
    Renderer obj;    // マテリアルを変えたいオブジェクトのRenderer
    public Material close;    // 一時的に切り替えるマテリアル
    public Material open; // 元のマテリアルを保持

    private float timer = 0f;          // 時間計測用
    private bool isChanged = false;    // 今、切り替え中かどうか
    // Start is called before the first frame update
    void Start()
    {
        obj= GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (!isChanged && timer >= 4.5f)
        {
            // 5秒経過したらマテリアル変更
            obj.material = close;
            isChanged = true;
            timer = 0f; // 1秒カウントのためにリセット
        }
        else if (isChanged && timer >= 0.2f)
        {
            // 変更中で1秒経ったら元に戻す
            obj.material = open;
            isChanged = false;
            timer = 0f; // 次の5秒カウントのためにリセット
        }
    }
}
