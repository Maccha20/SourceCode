using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class movePlayer : MonoBehaviour
{
    [Header("移動設定")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float rayDistance = 1.2f;
    public LayerMask obstacleLayer;
    CharacterController controller;

    [Header("参照")]
    Transform cam;
    GameObject Stmn;
    EventManage Evmn;
    public GameObject girl;
    public Animator animator;

    [Header("フラグ")]
    public int moving = 0;
    public int talking=0;
    bool battle;


    private const float RAY_OFFSET = 0.4f;    // Rayの左右オフセット
    private const float PLAYER_HEIGHT = 0.5f; // Rayの高さ調整

    private float speed = 3f;
    float yVelocity = 0f;   


    // Start is called before the first frame update
    private void Awake()
    {
        battle = false;
        Stmn = GameObject.Find("SaveManager");
        Evmn = GameObject.Find("EventManager").GetComponent<EventManage>();
        int battleInt = PlayerPrefs.GetInt("battle", 0);
        if (battleInt!=0)//マップ移動ではなく、戦闘シーンから移動してきた場合
        {
            Stmn.GetComponent<SaveDataManage>().SetPlayerPos();
            battle = true;
            if (battleInt == 1) {
                Stmn.GetComponent<SaveDataManage>().FadeIn();
                PlayerPrefs.SetInt("battle", 0);//通常戦闘から戻ってきた場合
            } 
        }
        cam = GameObject.FindWithTag("MainCamera").transform;

    }
    void Start()
    {
        GameObject.Find("Directional Light").GetComponent<Light>().intensity = 1;
        animator = GetComponent<Animator>();
        GameObject canvas = GameObject.Find("Canvas");
        canvas.GetComponent<Menue>().Start();

        StartPlayerPosition();

        GameObject.Find("Audio Source_BGM").GetComponent<SceneBGM>().SetAudio();
        Evmn.LoadEvent();

        controller=GetComponent<CharacterController>();

        
    }
    // Update is called once per frame
    void Update()
    {
        //速度設定
        speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        //会話中なら移動禁止
        if (talking == 1) return;

        //入力取得＆カメラ基準方向計算
        Vector3 moveDir = GetInputDirection();

        if (moveDir != Vector3.zero)
        {
            transform.forward = moveDir;
            // Rayを移動方向に飛ばして何かにぶつかるかチェック
            if (IsObstacleInDirection(moveDir))
            {
                MovePlayerInDirection(moveDir);

            }
          

          }
        // アニメーション更新
        UpdateAnimator(moveDir);


    }
    private void StartPlayerPosition()
    {
        var saveData = Stmn.GetComponent<SaveDataManage>().nowdata;

        // 戦闘後処理
        int battleInt = PlayerPrefs.GetInt("battle", 0);
        if (battleInt != 0)
        {
            Stmn.GetComponent<SaveDataManage>().SetPlayerPos();
            battle = true;

            if (battleInt == 1)
            {
                PlayerPrefs.SetInt("battle", 0); // 通常戦闘後リセット
                
            }
                
        }

        // 女の子表示
        if (saveData.girl)
            girl.SetActive(true);

        // セーブデータからロード
        if (PlayerPrefs.GetInt("LoadDataNumber") != 0)
        {
            transform.position = new Vector3(saveData.pos_x, 0f, saveData.pos_z);
            PlayerPrefs.SetInt("LoadDataNumber", 0);
        }
        else if (!battle)
        {
            // 通常位置
            float x = PlayerPrefs.GetFloat("position.x", 501);
            float z = PlayerPrefs.GetFloat("position.z", 49);
            float r = PlayerPrefs.GetFloat("rotation", 180);

            transform.position = new Vector3(x, 0f, z);
            transform.eulerAngles = new Vector3(0f, r, 0f);

            //battle = false;
        }
       

        Stmn.GetComponent<SaveDataManage>().Attach();
    }


    private void MovePlayerInDirection(Vector3 dir)
    {
        if (controller.isGrounded)
        {
            yVelocity = -10f;
        }
        else
        {
            yVelocity += Physics.gravity.y * Time.deltaTime;
        }
        dir.Normalize();

        Vector3 move = dir * speed;
        move.y = yVelocity;

        controller.Move(move * Time.deltaTime);

        if (moving == 0)
        {
            animator.SetBool("walk", true);
            moving = 1;
        }
    }
    private Vector3 GetInputDirection()
    {
        float h = Input.GetAxisRaw("Horizontal"); 
        float v = Input.GetAxisRaw("Vertical");  

        Vector3 inputDir = new Vector3(h, 0f, v);

        // 入力が0なら移動なし
        if (inputDir.sqrMagnitude < 0.01f)
            return Vector3.zero;

        // カメラ基準に変換
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        // カメラ方向に合わせた移動方向
        Vector3 moveDir = camForward * v + camRight * h;
        moveDir.Normalize();

        return moveDir;
    }
    private bool IsObstacleInDirection(Vector3 dir)// 移動方向に障害物があるかどうかチェック
    {
        Vector3[] origins = new Vector3[]
        {
        transform.position,
        transform.position + new Vector3(-RAY_OFFSET, PLAYER_HEIGHT, 0),
        transform.position + new Vector3(RAY_OFFSET, PLAYER_HEIGHT, 0)
        };

        foreach (var origin in origins)
        {
            if (Physics.Raycast(origin, dir, rayDistance, obstacleLayer))
                return false;
        }

        return true; // どこにも当たっていなければ true
    }
    private void UpdateAnimator(Vector3 moveDir)
    {
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && moveDir != Vector3.zero;
        bool isWalking = !isRunning && moveDir != Vector3.zero;

        animator.SetBool("walk", isWalking);
        animator.SetBool("run", isRunning);

        if (moveDir == Vector3.zero)
        {
            moving = 0;   // 移動停止
        }
    }
    public void StopAnime()
    {
        moving = 0;
        animator.SetBool("walk", false);
        animator.SetBool("run", false);

    }

}
