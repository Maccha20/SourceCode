using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


[System.Serializable]
public abstract class EventCommand
{
    public abstract IEnumerator Execute(StoryEvent manager);
}
[System.Serializable]
public class TalkCommand : EventCommand
{
    public int textwindownunber;
    public int textstartnumber;
    public int textlength;

    public override IEnumerator Execute(StoryEvent manager)
    {
        manager.step = 0;
        manager.talkPlayer.Text(textwindownunber, textstartnumber, textlength);
        while (manager.step != 1) yield return null;
        manager.step = 0;
    }
}
[System.Serializable]
public class MoveCommand : EventCommand
{
    public string targetTagName; 
    public Vector3 goalPosition; // 目的地
    public float speed = 2.0f;   // 移動速度
    public string animBool = "walk"; // アニメーション変数名
    public bool useCalculatedGoal=false; // これにチェックを入れると manager.goal を使う
    public bool Look=false;//チェックが入ると、移動方向を向く
    public bool Endlook = false;//移動後に方向を変えるか否か
    public Vector3 EndLook;//移動後に向く方向
    public float distance = 0.1f;

    public override IEnumerator Execute(StoryEvent manager)
    {
        GameObject target = GameObject.Find(targetTagName);
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTagName);
        }
        Vector3 finalGoal = useCalculatedGoal ? manager.goal : goalPosition;
        if (speed >= 1000)
        {
            target.transform.position = finalGoal;
            yield break;
        }
        if (target != null)
        {
            Animator anim = target.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetBool("run", false);
                anim.SetBool(animBool, true);
            }

            
            if (Look)
            {
                target.transform.rotation= Quaternion.LookRotation(finalGoal-target.transform.position);
            }
            while (Vector3.Distance(target.transform.position, finalGoal) > distance)
            {
                target.transform.position = Vector3.MoveTowards(
                    target.transform.position,
                    finalGoal,
                    speed * Time.deltaTime
                );
                yield return null;
            }


            if (anim != null) anim.SetBool(animBool, false);
            if (Endlook)
            {
                target.transform.rotation = Quaternion.Euler(EndLook.x, EndLook.y, EndLook.z);
            }
        }
    } 
}
[System.Serializable]
public class ParallelCommand : EventCommand
{
    //このリストに入れた命令が同時にスタート
    [SerializeReference]
    public List<EventCommand> commands = new List<EventCommand>();

    public override IEnumerator Execute(StoryEvent manager)
    {
        List<Coroutine> runningCoroutines = new List<Coroutine>();


        foreach (var cmd in commands)
        {
            runningCoroutines.Add(manager.StartCoroutine(cmd.Execute(manager)));
        }

        foreach (var coroutine in runningCoroutines)
        {
            yield return coroutine;
        }

    }
}
[System.Serializable]
public class CameraCommand : EventCommand
{
    public bool useMainCamera;       // メインカメラに戻すならチェック
    public Vector3 pos;              // 目的地の座標
    public Vector3 rot;              // 目的地の角度
    public float duration = 0;       

    public override IEnumerator Execute(StoryEvent manager)
    {
        manager.mainCamera.SetActive(useMainCamera);
        manager.camera_anime.SetActive(!useMainCamera);

        if (!useMainCamera)
        {
            if (duration <= 0)
            {
                manager.camera_anime.transform.position = pos;
                manager.camera_anime.transform.eulerAngles = rot;
            }
            else
            {
                Vector3 startPos = manager.camera_anime.transform.position;
                Quaternion startRot = manager.camera_anime.transform.rotation;
                Quaternion endRot = Quaternion.Euler(rot);

                float elapsed = 0;
                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / duration; 

                    manager.camera_anime.transform.position = Vector3.Lerp(startPos, pos, t);
                    manager.camera_anime.transform.rotation = Quaternion.Lerp(startRot, endRot, t);
                    yield return null;
                }
            }
        }
        yield return null;
    }
}
[System.Serializable]
public class WaitCommand : EventCommand
{
    public float seconds;
    public override IEnumerator Execute(StoryEvent manager)
    {
        yield return new WaitForSeconds(seconds);
    }
}
[System.Serializable]
public class RotateCommand : EventCommand
{
    public string targetTagName;    // 誰を
    public Vector3 targetRotation; // どの角度に
    public float turnSpeed = 150f; // 回転速度
    public bool instant = false;
    public float animSpeed=0.6f;

    public override IEnumerator Execute(StoryEvent manager)
    {
        GameObject target = GameObject.Find(targetTagName);
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTagName);
        }

        if (target == null) yield break;

        Quaternion targetRot = Quaternion.Euler(targetRotation);
        float epsilon = 0.1f;
        Animator anim = target.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("walk", true);
            if (anim) target.GetComponent<Animator>().speed = animSpeed;
        }

        while (Quaternion.Angle(target.transform.rotation, targetRot) > epsilon&&!instant)
        {
            target.transform.rotation = Quaternion.RotateTowards(
                target.transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
            yield return null;
        }

        // 最後に合わせる
        target.transform.rotation = targetRot;
        if (anim != null)
        {
            target.GetComponent<Animator>().SetBool("walk", false);
            target.GetComponent<Animator>().speed = 1;
        }
            
    }
}
[System.Serializable]
public class FadeCommand : EventCommand
{
    public bool isOut; // trueなら暗く、falseなら戻す
    public float speed = 2f;

    public override IEnumerator Execute(StoryEvent manager)
    {
        if (isOut)
        {
            yield return null;
            Image fadeout = GameObject.Find("blackimage").GetComponent<Image>();
            Color color = fadeout.color;
            float time = 0f;
            while (fadeout.color.a < 1f)
            {
                time += Time.deltaTime * speed;
                float alpha = fadeout.color.a + 3 * Time.deltaTime;
                fadeout.color = new Color(color.r, color.g, color.b, alpha);
                yield return null;
            }
            // 最後に完全な黒で止めておく
            fadeout.color = new Color(color.r, color.g, color.b, 1f);
            yield return new WaitForSeconds(0.3f);

        }
        else {
            Image fadein = GameObject.Find("blackimage").GetComponent<Image>();
            Color color = fadein.color;
            float time = 0f;
            float alpha = fadein.color.a;
            while (alpha > 0.01f)
            {
                time += Time.deltaTime * speed;
                alpha = fadein.color.a - 3 * Time.deltaTime;
                fadein.color = new Color(color.r, color.g, color.b, alpha);
                yield return null;
            }
            // 最後に完全な黒で止めておく
            fadein.color = new Color(color.r, color.g, color.b, 0f);
            yield return new WaitForSeconds(0.3f);
        } 

    }
}
[System.Serializable]
public class ActionCommand : EventCommand
{
    public enum ActionType { SetBattleFlag0, ShowCanvasSub, BackToNormal, UnlockTalking,SpawnCat,
                             Chaneko_end ,First_end ,SetupRobotEvent, EndRobotEvent,ChanekoSetup,ChanekoTalk
                             , TyourouInit, TyourouEnd,Init,IzimeFinal, IzimeBranchTalk,IzimeAgainBranch
                            , AfterIzimeBattle_Final,End,Enkai2End, TuresariHantai_Away, TuresariHantai_Away2
                             , KeibiInit,nekoRoboEncount, AfterRoboBranch, TizyouE_Branch, RobotBattleEnd
    }
    public ActionType type;

    public override IEnumerator Execute(StoryEvent manager)
    {
        switch (type)
        {
            case ActionType.SetBattleFlag0: PlayerPrefs.SetInt("battle", 0); break;
            case ActionType.ShowCanvasSub: GameObject.Find("Canvas_sub").GetComponent<StartUsage>().FirstTextShow(); break;
            case ActionType.BackToNormal: GameObject.Find("Canvas_sub").GetComponent<StartUsage>().Back();
                while (manager.step != 1) yield return null;
                manager.step = 0; 
                break;
            case ActionType.UnlockTalking: manager.talkPlayer.UnlockTalking(); break;
            case ActionType.SpawnCat:
                GameObject obj = Object.Instantiate(manager.mobu1, new Vector3(501, 0, 43), Quaternion.identity);
                obj.tag = "Untagged"; // 移動コマンドがこれを見つける
                obj.name = "茶ねこ";
                break;
            case ActionType.Chaneko_end:
                obj = GameObject.Find("茶ねこ");
                obj.GetComponent<Animator>().SetBool("sit", true);
                obj.transform.position = new Vector3(501, 0, 44f);
                obj.tag = "cantalk";
                break;
            case ActionType.First_end:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                manager.guide.ChangeText(0);
                break;
            case ActionType.SetupRobotEvent:
                manager.mainCamera.SetActive(false);
                GameObject girl = manager.movePlayer.girl;
                girl.SetActive(true);
                girl.GetComponent<followplayer>().during_anime = true;
                yield return new WaitForSeconds(0.01f);
                girl.transform.position = new Vector3(48.5f, 0, 55f);
                girl.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                manager.camera_anime.transform.position = new Vector3(44, 3, 52f);
                manager.camera_anime.transform.rotation = Quaternion.Euler(30f, 90f, 0f);
                manager.svmn.nowdata.girl = true;
                manager.svmn.nowdata.girl_fight = true;
                break;
            case ActionType.EndRobotEvent:
                if (SceneManager.GetActiveScene().name == "Battle")
                {
                    yield break;
                }
                manager.mainCamera.SetActive(true);
                manager.camera_anime.SetActive(false);
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                GameObject.Find("Robot1").SetActive(false);
                GameObject.Find("Robot2").SetActive(false);
                manager.svmn.nowdata.girl = true;
                girl = manager.movePlayer.girl;
                girl.GetComponent<followplayer>().during_anime = false;;
                manager.guide.ChangeText(GuideText.GuideState.ExploreUnderground);
                break;
            case ActionType.RobotBattleEnd:
                GameObject robot=GameObject.Find("Robot1");
                if (robot != null)
                {
                    robot.SetActive(false);
                    GameObject.Find("Robot2").SetActive(false);
                }
                else manager.guide.ChangeText(GuideText.GuideState.ExploreUnderground);
                break; 
            case ActionType.ChanekoSetup:
                girl = manager.movePlayer.girl;
                girl.GetComponent<Animator>().SetBool("walk", true);
                girl.GetComponent<followplayer>().during_anime = true;

                // 女の子の目標地点を計算して、managerの変数に一時保存
                manager.goal = (girl.transform.position.x > 86.4f)
                    ? new Vector3(87.4f, 0, 90.5f)
                    : new Vector3(85.4f, 0, 90.5f);
                GameObject Boss = GameObject.Find("Boss");
                Vector3 dir = (Boss.transform.position - manager.player.transform.position);
                dir.y = 0;
                if (dir != Vector3.zero) manager.player.transform.rotation = Quaternion.LookRotation(dir);

                Vector3 gDir = manager.goal - girl.transform.position;
                if (gDir != Vector3.zero) girl.transform.rotation = Quaternion.LookRotation(gDir);
                break;
            case ActionType.ChanekoTalk:
                EventManage eventManager=GameObject.Find("EventManager").GetComponent<EventManage>(); 
                if (!eventManager.nowflag.eventflag1[9])
                {
                    manager.talkPlayer.Text(2, 110, 3);
                }
                else
                {
                    manager.talkPlayer.Text(2, 113, 2);
                }
                break;
            case ActionType.TyourouInit:
                manager.movePlayer.girl.SetActive(true);
                manager.movePlayer.girl.transform.position=new Vector3(102,0,84.3f);
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = true;
                GameObject elder = GameObject.Find("長老");
                // 長老がプレイヤーの方を向く
                elder.transform.rotation = Quaternion.LookRotation(manager.player.transform.position - elder.transform.position);
                break;
            case ActionType.TyourouEnd:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = false;
                GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[10] = true;
                manager.guide.ChangeText(GuideText.GuideState.GoToCave);
                break;
            case ActionType.Init:
                manager.movePlayer.girl.SetActive(true);
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = true;
                manager.movePlayer.girl.GetComponent<Animator>().SetBool("walk", false);
                manager.player.GetComponent<Animator>().SetBool("walk", false);
                manager.player.GetComponent<Animator>().SetBool("run", false);
                break;

            case ActionType.IzimeFinal:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = false;
                manager.guide.ChangeText(GuideText.GuideState.DeliverCoal);
                break;
            case ActionType.IzimeBranchTalk:
                var flag14 = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[14];

                if (flag14)
                {
                    yield return(manager.fadeout(1));
                    manager.camera_anime.SetActive(true);
                    manager.mainCamera.SetActive(false);
                    yield return new WaitForSeconds(1.2f);
                    yield return (manager.fadeback(0.5f));
                    manager.talkPlayer.Text(2, 216, 2); // 助けるセリフ
                    while (manager.step != 1) yield return null;
                    manager.step = 0;
                    yield return (manager.fadeout(1));
                    GameObject.Find("izime1").SetActive(false);
                    GameObject.Find("izime2").SetActive(false);
                    GameObject.Find("izime3").SetActive(false);
                }
                else
                {
                    manager.talkPlayer.Text(2, 226, 2); // 助けないセリフ
                    while (manager.step != 1) yield return null;
                    manager.step = 0;
                }

                break;
            case ActionType.IzimeAgainBranch:
                var flags = GameObject.Find("EventManager").GetComponent<EventManage>().nowflag;
                //助けた場合 (flag 14)
                if (flags.eventflag1[14])
                {
                    manager.StartCoroutine(manager.IzimeHelpRoutine());
                }
                //助けなかった場合 (flag 15)
                else if (flags.eventflag1[15])
                {
                    manager.talkPlayer.Text(2, 266, 2);
                    while (manager.step != 1) yield return null;
                    manager.step = 0;
                    GameObject.Find("EncountManager").GetComponent<EncountManage>().Encounting(20);
                }
                //その他
                else
                {
                    manager.talkPlayer.Text(2, 276, 2);
                    while (manager.step != 1) yield return null;
                    manager.step = 0;
                    GameObject.Find("EncountManager").GetComponent<EncountManage>().Encounting(20);
                }
                GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[17] = true;
                break;
            case ActionType.AfterIzimeBattle_Final:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = false;
                GameObject.Find("EventManager").GetComponent<EventManage>().nowflag.eventflag1[18] = true;
                break;
            case ActionType.End:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = false;
                break;
            case ActionType.Enkai2End:
                manager.movePlayer.talking = 0;
                manager.talkPlayer.UnlockTalking();
                GameObject bunny = GameObject.Find("Bunny");
                manager.talkPlayer.Setclosest(bunny);
                manager.movePlayer.girl.GetComponent<followplayer>().during_anime = false;
                bunny.transform.Find("会話アイコン").gameObject.SetActive(true);
                break;
            case ActionType.TuresariHantai_Away:
                GameObject.Find("Robot").SetActive(false);
                GameObject.Find("妹").SetActive(false);
                break;
            case ActionType.TuresariHantai_Away2:
                GameObject.Find("兄").SetActive(false);
                break;
            case ActionType.KeibiInit:
                robot = GameObject.Find("警備ロボ");
                Vector3 robot_goal = new Vector3(manager.player.transform.position.x, robot.transform.position.y, manager.player.transform.position.z);
                robot.transform.rotation = Quaternion.LookRotation(robot_goal - robot.transform.position);
                manager.goal = robot_goal;
                break;
            case ActionType.nekoRoboEncount:
                GameObject.Find("EncountManager").GetComponent<EncountManage>().Boss3();
                break;
            case ActionType.AfterRoboBranch:
                // step == 2 は「はい（箱を開ける）」を選択した想定
                if (manager.step == 2)
                {
                    manager.StartCoroutine(manager.Run("openBox"));
                    manager.step = 0;
                }
                else
                {
                    manager.StartCoroutine(manager.Run("finalRobotEvent"));
                }
                break;
            case ActionType.TizyouE_Branch:
                manager.StartCoroutine(manager.TizyouE_Branch());
                break;

        }
        yield return null;
    }
}
