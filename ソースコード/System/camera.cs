using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class camera : MonoBehaviour
{
    public Transform target;        // プレイヤーなど追いかける対象
    public Vector3 offset = new Vector3(0f, 6f, -10f); // 見下ろす視点のための距離
    public float smoothSpeed = 5f;  // カメラの追従スピード
    private float zoomSpeed = 7f;  // ズームスピード
    private float maxFov = 60f; // 近づける最小距離
    private float minFov = 40f; // 離れる最大距離
    public GameObject camera_anime;
    Camera cam;

    //テスト

    // Start is called before the first frame update
    void Start()
    {
        cam=GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f&&Time.timeScale==1)
        {
            // offsetを縮める/伸ばす
            cam.fieldOfView -= scroll * zoomSpeed; // スクロールに応じてFOVを減らす/増やす
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFov, maxFov); // 範囲制限
        }
        gameObject.transform.position = target.transform.position + offset;
        transform.LookAt(target);


    }
    public void RotateCamera(Vector3 target)
    {
        StartCoroutine(MoveOffsetSmooth(target));
    }
    IEnumerator MoveOffsetSmooth(Vector3 targetOffset)
    {
        Vector3 startOffset = offset;
        float elapsed = 0f;

        while (elapsed < 1)
        {
            offset = Vector3.Lerp(startOffset, targetOffset, elapsed );

            transform.position = target.position + offset;
            transform.LookAt(target);

            elapsed += Time.deltaTime;
            yield return null;
        }

        
        offset = targetOffset;
    }
}