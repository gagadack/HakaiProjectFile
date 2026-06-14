using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI ScoreText;
    [SerializeField] TextMeshProUGUI ShotRateLevelText;
    [SerializeField] TextMeshProUGUI BreakRateText;

    [SerializeField] TextMeshProUGUI WaveText;
    [SerializeField] TextMeshProUGUI WallText;
    [SerializeField] UnityEngine.UI.Image ExpSliderImage;
    [SerializeField] GameObject PlayerObject;

    Vector3 BreakRateTextOffset = new Vector3(-100f, 65f, 0);
    Vector2 shakeCameraOffset = new Vector2(0f, 0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        // プレイヤーのワールド座標をスクリーン座標に変換
        Vector3 screenPoint = Camera.main.WorldToScreenPoint(PlayerObject.transform.position);

        // UIの位置を、変換したスクリーン座標＋オフセットに設定
        BreakRateText.rectTransform.position = screenPoint + BreakRateTextOffset;
    }


    // 壁破壊率表示の更新
    public void DataUpdate(float breakRate)
    {
        string DisplayText = "";
        if (breakRate >= 100f)
        {
            DisplayText = "<mspace=0.7em>100</mspace>";
        }
        else
        {
            DisplayText = "<mspace=0.7em>" + ((int)breakRate).ToString("D2") + "</mspace>";
        }

        BreakRateText.text = DisplayText + "<size=50%>%</size>";
    }

    public void SetBreakRateShakeOffset(Vector2 offset)
    {
        shakeCameraOffset = offset;  
    }

    // スコア、経験値、レベル表示の更新
    public void SetScore(int newScore, int exp, int needExp, int newLevel)
    {
        int score = newScore;
        if (score < 100000)
        {
            ScoreText.text = "<mspace=0.7em>" + score.ToString("D5") + "</mspace>";
        }
        else
        {
            ScoreText.text = "<mspace=0.7em>" + score.ToString("D6") + "</mspace>";
        }

        ExpSliderImage.fillAmount = (float)exp / needExp;

        string newText = "連射Lv.";
        if (newLevel < 10)
        {
            newText += " ";
        }

        newText += newLevel.ToString();
        ShotRateLevelText.text = newText;
    }
    

    // 破壊した壁の数・ウェーブ表示の更新
    public void SetWave(int waveNum, int wallNowNum, int thisWaveWall)
    {
        WaveText.text = "Wave " + waveNum.ToString();
        WallText.text = wallNowNum.ToString() + "<size=50%>/" + thisWaveWall.ToString() + "</size>";
    }
}
