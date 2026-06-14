using UnityEngine;

public class GameStopManager : MonoBehaviour
{

    bool isNowGameStop = false; // ゲームを停止中かどうか
    

    float stopTime = 0f; // 停止時間
    float stopRate = 1f; // 停止中の時間の進み具合（0で完全停止、1で通常通り）

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }


    void Update()
    {
        if (stopTime > 0f)
        {
            stopTime -= Time.unscaledDeltaTime; // 停止時間を減少
            if (stopTime <= 0f)
            {
                SetGameStart(); // 停止時間が終了したらゲームを再開
            }
        }
    }

    // ゲーム開始前の待機状態に
    public void SetBeforeGame()
    {
        Time.timeScale = 0f;
        isNowGameStop = true;
    }

    // ゲーム完全停止。レベルアップ時の選択とかで使用
    public void SetGameStop()
    {
        isNowGameStop = true;
        Time.timeScale = 0f;
        stopRate = 1f;
        stopTime = 0f;
    }

    // ゲーム再開
    public void SetGameStart()
    {
        isNowGameStop = false;
        stopRate = 1f;
        stopTime = 0f;
        Time.timeScale = 1f;
    }

    // 一定時間ゲームを停止させる。stopRateで停止中の時間の進み具合も設定可能
    public void HitStopSet(float stopRate, float stopTime)
    {
        if (!isNowGameStop && stopRate < this.stopRate)
        {
            this.stopTime = stopTime;
            this.stopRate = stopRate;
            Time.timeScale = stopRate;
        }

    }
    
    // タイムオーバーになったときの処理
    public void SetTimeOver()
    {
        isNowGameStop = true;
        Time.timeScale = 0f; // ゲームを停止
        stopRate = 1f;
        stopTime = 0f;
    }

}
