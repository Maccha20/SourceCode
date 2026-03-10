using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GuideText : MonoBehaviour
{
    public TextMeshProUGUI Guidetext;
    [SerializeField] private GuideState currentStatus = GuideState.MeetTama;
    public enum GuideState
    {
        MeetTama = 0,
        Otsukai = 1,
        ReportTama = 2,
        Elevator = 3,
        ExploreUnderground = 4,
        GoToCave = 5,
        DeepCave = 6,
        DeliverCoal = 7,
        None = 200
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeText(GuideState changestate)
    {
        Guidetext.gameObject.SetActive(true);
        currentStatus = changestate;

        Guidetext.text = currentStatus switch
        {
            GuideState.MeetTama => "★タマばあに会いに行こう",
            GuideState.Otsukai => "★三人のもとへお使いにいこう！",
            GuideState.ReportTama => "★荷物を届け終えた！タマばあに報告しよう",
            GuideState.Elevator => "★天上層行きのエレベーターに向かおう",
            GuideState.ExploreUnderground => "★地下層を探索しよう",
            GuideState.GoToCave => "★洞窟へ石炭を取りに行こう",
            GuideState.DeepCave => "★洞窟の奥へ向かおう",
            GuideState.DeliverCoal => "★長老に石炭を届けよう",
            GuideState.None => "",
            _ => "★不明な目的" // どれにも当てはまらない場合
        };
    }
    public void SaveTextN(int n)
    {
        PlayerPrefs.SetInt("GuideN"+n, (int)currentStatus);
    }
    public void LoadTextN(int n)
    {
        GuideState state = (GuideState)PlayerPrefs.GetInt("GuideN" + n, 0);
        ChangeText(state);
    }
}
