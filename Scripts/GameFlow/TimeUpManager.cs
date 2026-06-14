using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using naichilab;

public class TimeUpManager : MonoBehaviour
{

    [SerializeField] GameObject PlayerObject;
    [SerializeField] TextMeshProUGUI ExpScoreText;
    [SerializeField] TextMeshProUGUI BreakWallScoreText;
    [SerializeField] GameObject BGMManager;
    [SerializeField] GameObject GameStopManager;
    [SerializeField] GameObject GameManager;


    int resultEXP = 0;
    ulong resultBreakWall = 0;


    // タイムアップになった時に生成・呼び出される
    void Start()
    {
        // タイムアップの処理を呼び出す
        GameStopManager.GetComponent<GameStopManager>().SetTimeOver();
        PlayerObject.GetComponent<Player>().SetIsNowGameTime(false);
        int[] playerResult = PlayerObject.GetComponent<Player>().getResultData();
        resultEXP = playerResult[0];

        resultBreakWall = GameManager.GetComponent<GameManager>().GetBreakTiles();

        // 結果のスコアをUIに表示する
        if (resultEXP < 100000)
        {
            ExpScoreText.text = "<mspace=0.7em>" + resultEXP.ToString("D5") + "</mspace>";
        }
        else
        {
            ExpScoreText.text = "<mspace=0.7em>" + resultEXP.ToString("D6") + "</mspace>";
        }

        BreakWallScoreText.text = "壁・総破壊量：<mspace=0.7em>" + resultBreakWall.ToString() + "</mspace>㎡";



        BGMManager.GetComponent<BGMManager>().StartBGM(2, 1.3f); // BGMを開始
    }

    // Update is called once per frame
    void Update()
    {

    }

    // リトライボタンが押されたときの処理
    public void Retry()
    {
        SceneManager.LoadScene("MainGame");
    }


    // ツイートボタンが押されたときの処理
    public void Tweet()
    {
        UnityRoomTweet.Tweet("hakaigame", "爆撃破壊コレクターで【スコア" + resultEXP.ToString() + "】を獲得しました！\n(壁総破壊量：" + resultBreakWall.ToString() + "㎡)\n", "unity1week", "爆撃破壊コレクター");
    }
}
