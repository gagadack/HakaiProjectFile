using UnityEngine;
using TMPro;
using System.Threading;
using Unity.Mathematics;
using Unity.VisualScripting;


public class TimeManager : MonoBehaviour
{

    [SerializeField] float LeftTime; // 時間のスケール
    [SerializeField] float MaxTime; // 時間のスケール
    [SerializeField] float clearAddTime; // 時間のスケール
    [SerializeField] float waveClearAddTime; // 時間のスケール
    [SerializeField] TextMeshProUGUI TimerUpperText;

    [SerializeField] TextMeshProUGUI timeText; // UIに表示するテキスト

    [SerializeField] AudioSource TimeCountSE;
    [SerializeField] AudioSource TimeUpperSE;
    [SerializeField] AudioSource Left10sSE;
    [SerializeField] AudioSource TimDisplayyUpperSE;
    

    
    [SerializeField] GameObject TimeUpCanvas;

    float timeUpperMoveBeforeStop = 0.5f;
    float timeUpperMoveAfterStop = 0.5f;
    bool timeUpperTextMove = false;

    float TimerUpperTextXStart = 376f;
    float TimerLeftMoveSpeed = 1000f;
    float nowAlpha = 0f; // 現在のアルファ値
    float alphaDecrease = 3.0f; // アルファ値の変化速度
    float nowAddTimeTextX = 0f;
    float nowTimerUpperStopTime = 0f; // テキストが止まる時間

    int DisplayTime = 60; // 表示用の時間
    int thisUpperTime = 0;

    bool isAddDeglese = false;
    int realUpperTime;

    float countVolume = 0.7f; // カウント音の音量


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        LeftTime -= Time.deltaTime; // 時間を減らす
        SetDisplayTime();

        drowAddText();

        if (LeftTime <= 0)
        {
            
            TimeUpCanvas.SetActive(true);
        }
    }

    // 制限時間を加算する処理
    void TimeAdd(int addTime)
    {
        nowAlpha = 1f; // アルファ値をリセット
        nowAddTimeTextX = TimerUpperTextXStart; // テキストの位置をリセット
        nowTimerUpperStopTime = 0f;
        timeUpperTextMove = false;
        thisUpperTime = addTime;
        isAddDeglese = true;
    }

    // 時間加算のテキストを表示する処理
    void drowAddText()
    {
        // 時間加算のテキストの移動とフェードアウト
        if (!timeUpperTextMove)
        {
            
            nowTimerUpperStopTime += Time.unscaledDeltaTime;
            if (nowTimerUpperStopTime <= timeUpperMoveBeforeStop)
            {
                TimerUpperText.text = "+" + ((int)(thisUpperTime * nowTimerUpperStopTime / timeUpperMoveBeforeStop)).ToString();
            }
            else
            {
                TimerUpperText.text = "+" + ((int)thisUpperTime).ToString();
                if (nowTimerUpperStopTime >= timeUpperMoveBeforeStop + timeUpperMoveAfterStop)
                {
                    isAddDeglese = false;
                    timeUpperTextMove = true; // テキストの移動を開始
                }
            }

            TimerUpperText.rectTransform.anchoredPosition = new Vector2(nowAddTimeTextX, TimerUpperText.rectTransform.anchoredPosition.y);
            TimerUpperText.alpha = nowAlpha;

        }
        else
        {
            // テキストを左に移動しながらフェードアウト
            TimerUpperText.alpha = nowAlpha; // アルファ値を設定
            nowAddTimeTextX -= TimerLeftMoveSpeed * Time.unscaledDeltaTime; // テキストを左に移動
            nowAlpha -= alphaDecrease * Time.unscaledDeltaTime; // アルファ値を減少
            TimerUpperText.rectTransform.anchoredPosition = new Vector2(nowAddTimeTextX, TimerUpperText.rectTransform.anchoredPosition.y);
        }
    }


    // 表示用の時間を更新する処理。時間が減ったときと加算されたときで処理が異なる
    void SetDisplayTime()
    {
        // 表示用の時間を計算
        int newDisplayTime = Mathf.FloorToInt(LeftTime + 0.9999f);

        if(isAddDeglese){ newDisplayTime -= realUpperTime; }
        if (newDisplayTime < 0)
        {
            newDisplayTime = 0; // 時間がマイナスにならないようにする
        }


        // 時間が変わった時の処理
        if (newDisplayTime != DisplayTime)
        {
            // 時間が減ったときの処理
            if (newDisplayTime < DisplayTime)
            {
                if (newDisplayTime <= 10)
                {
                    countVolume = 1f;
                }
                else
                {
                    countVolume -= 0.1f;
                    if (countVolume < 0.2f)
                    {
                        countVolume = 0.2f; // 音量の下限を設定
                    }
                }

                TimeCountSE.volume = countVolume; // 音量を設定
                TimeCountSE.Play();

            }
            else
            {
                // 時間が表示上加算
                TimDisplayyUpperSE.Play();
                countVolume = 0.7f;
            }

            if (newDisplayTime == 10)
            {
                Left10sSE.Play();
            }

            DisplayTime = newDisplayTime;
            DrawDisplayTime();
        }
    }

    // 表示用の時間を更新する処理
    void DrawDisplayTime()
    {
        if (DisplayTime <= 10)
        {
            timeText.text = "<mspace=0.7em>" + DisplayTime.ToString("D2") + "</mspace>";
            timeText.color = Color.red; // 時間が少なくなったら赤色に変更
        }
        else
        {
            timeText.text = "<mspace=0.7em>" + DisplayTime.ToString("D2") + "</mspace>";
            timeText.color = Color.white; // 通常時は白色
        }
        
    }


    // クリア時の時間加算
    public void ThisClear()
    {
        addTime(clearAddTime);
    }

    // ウェーブクリア時の時間加算
    public void WaveClear()
    {
        addTime(waveClearAddTime);
    }


    public void addTime(float addTime)
    {
        if(LeftTime <= 0){ return; }


        TimeUpperSE.Play();
        SetDisplayTime();
        realUpperTime = Mathf.Min((int)addTime, (int)MaxTime - (int)LeftTime);
        LeftTime += addTime;
        if (LeftTime > MaxTime)
        {
            LeftTime = MaxTime; // 最大時間を超えないようにする
        }


        TimeAdd((int)addTime);
    }
}
