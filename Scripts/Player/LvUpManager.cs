using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using TMPro;

public class LvUpManager : MonoBehaviour
{

    bool nowLvUpEvent = false; // 現在レベルアップイベント中かどうか

    bool alreadySelectSkill = false; // すでにスキルを選択したかどうか

    public List<LvUpData> thisLvUpData;

    [SerializeField] GameObject PlayerObject;

    [SerializeField] GameObject NewSkillButtonPrefab;

    [SerializeField] GameObject GameStopManagerObject;

    [SerializeField] GameObject BGMManagerObject;
    [SerializeField] AudioSource WaveClearSE;
    
    [SerializeField] GameObject WaveClearUI;
    [SerializeField] GameObject TimeManagerObject;

    [SerializeField] GameObject SelectSkillTextUI;
    [SerializeField] GameObject BreakRateText;
    [SerializeField] AudioSource LevelUpSE;

    int[] nowPlayerLevel;

    int LvUpSelectNum = 2;

    int lvUpAdd = 0;

    float ButtonDisplayWait;
    bool inButtonDisplayWait = false;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // レベルアップイベント中はゲームを停止し、ちょっと遅れてレベルアップの選択肢を表示
        if (inButtonDisplayWait)
        {
            ButtonDisplayWait -= Time.unscaledDeltaTime;
            if (ButtonDisplayWait <= 0)
            {
                ButtonDisplay();
                inButtonDisplayWait = false;
            }
        }

        if (!nowLvUpEvent && lvUpAdd > 0)
        {
            lvUpAdd--;
            LvUpStart();
        }
    }


    public void SetPlayerData(List<LvUpData> lvUpData, GameObject newPlayerObject, int[] newPlayerLevel)
    {
        thisLvUpData = lvUpData;
        PlayerObject = newPlayerObject;
        nowPlayerLevel = newPlayerLevel;
    }

    public void LvUpAdd()
    {
        lvUpAdd++;
        if (lvUpAdd == 1 && !nowLvUpEvent)
        {
            lvUpAdd--;
            LvUpStart();

        }
    }

    // レベルアップ演出開始
    void LvUpStart()
    {
        BGMManagerObject.GetComponent<BGMManager>().StartBGM(1, 2.1f);
        nowLvUpEvent = true;
        alreadySelectSkill = false;

        WaveClearSE.Play();

        GameStopManagerObject.GetComponent<GameStopManager>().SetGameStop(); // ゲームを停止
        inButtonDisplayWait = true;
        ButtonDisplayWait = 1f;

        WaveClearUI.SetActive(true);
        WaveClearUI.GetComponent<UIMove>().StartMove(new Vector2(0, 1310.5f), new Vector2(0, 459f), 0.2f);
        BreakRateText.SetActive(false);
        
    }

    // レベルアップボタン生成
    void ButtonDisplay()
    {
        SelectSkillTextUI.SetActive(true);
        SelectSkillTextUI.GetComponent<UIMove>().StartMove(new Vector2(200, 200f), new Vector2(0, 200f), 0.4f);



        TimeManagerObject.GetComponent<TimeManager>().WaveClear();

        // 0〜nのリストを作成
        List<int> numbers = new List<int>();
        for (int i = 0; i < thisLvUpData.Count; i++)
        {
            numbers.Add(i);
        }


        // 選択肢シャッフル
        for (int i = numbers.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int temp = numbers[i];
            numbers[i] = numbers[j];
            numbers[j] = temp;
        }
        int newSkillNowN = 0;


        // レベルアップデータを表示するUIを生成
        for (int i = 0; i < LvUpSelectNum; i++)
        {
            GameObject newButton = Instantiate(NewSkillButtonPrefab, transform);
            newButton.GetComponent<UIMove>().StartMove(new Vector2(200, -70 - i * 400), new Vector2(0, -70 - i * 400), 0.4f); // ボタンの位置を調整

            newButton.GetComponent<NewSkillButton>().SetLvUpManagerObject(gameObject);
            

            int newSkillN = thisLvUpData.Count;

            // プレイヤーレベルが最大でないスキルを選択肢にする
            for (int j = newSkillNowN; j < numbers.Count; j++)
            {
                if (nowPlayerLevel[numbers[j]] < thisLvUpData[numbers[j]].State.Length - 1)
                {
                    newSkillN = numbers[j];
                    newSkillNowN = j + 1;
                    break;
                }
            }

            // もうレベルを上げれるスキルがない場合はゴールド獲得の選択肢を表示
            if (newSkillN == thisLvUpData.Count)
            {
                newButton.GetComponent<NewSkillButton>().SetText(
                    -1,
                    "×1000",
                    "No Skill Available",
                    "",
                    0f,
                    0f,
                    0
                );
                continue; // スキルがない場合は次のボタンへ
            }
            else
            {
                LvUpData selectedData = thisLvUpData[newSkillN];

                newButton.GetComponent<NewSkillButton>().SetText(
                    newSkillN,
                    selectedData.Name,
                    selectedData.Info,
                    selectedData.UpperName,
                    selectedData.State[nowPlayerLevel[newSkillN] - 1] / selectedData.State[0] * 100f, // レベルアップ前の値
                    selectedData.State[nowPlayerLevel[newSkillN]] / selectedData.State[0] * 100f, // レベルアップ後の値
                    nowPlayerLevel[newSkillN] + 1
                );
            }

        }
    }

    // レベルアップ終了
    void LvUpEnd()
    {
        nowLvUpEvent = false;
        GameStopManagerObject.GetComponent<GameStopManager>().SetGameStart();

        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject); // レベルアップボタンを削除
        }

        BGMManagerObject.GetComponent<BGMManager>().StartBGM(0);

        WaveClearUI.SetActive(false);
        SelectSkillTextUI.SetActive(false);

        BreakRateText.SetActive(true);
        
    }

    // スキル選択
    public void SelectNewSkill(int SelectIndex)
    {
        if (alreadySelectSkill)
        {
            return; // すでにスキルを選択している場合は何もしない。連打で複数回選択するのを防止
        }

        LevelUpSE.Play();

        nowPlayerLevel[SelectIndex]++; // 選択したスキルのレベルを上げる
        PlayerObject.GetComponent<Player>().SetNewPlayerLevel(nowPlayerLevel);


        if(SelectIndex == -1)
        {
            PlayerObject.GetComponent<Player>().GetExp(1000); // ゴールドを獲得
        }

        LvUpEnd();
    }
}
