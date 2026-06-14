using UnityEngine;
using UnityEngine.UI;

public class GameStartManager : MonoBehaviour
{

    [SerializeField] GameObject GameStopManager;
    [SerializeField] GameObject ReadyTextImg;
    [SerializeField] GameObject GoTextImg;
    [SerializeField] GameObject GameManagerObject;

    int nowSituation = 0;

    float nowTime = 0f;

    [SerializeField] AudioSource[] StartSE;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0f;
        GameStopManager.GetComponent<GameStopManager>().SetBeforeGame();

    }

    // Update is called once per frame
    void Update()
    {
        nowTime += Time.unscaledDeltaTime;

        switch (nowSituation)
        {
            case 0:
                if (nowTime >= 0.8f)
                {
                    // ReadyTextImgを右から中央に移動させる
                    ReadyTextImg.GetComponent<UIMove>().StartMove(new Vector3(2000f, 307.81f, 0f), new Vector3(0f, 307.81f, 0f), 0.5f);
                    nowSituation = 1;
                    StartSE[0].Play();
                    nowTime = 0f;
                }
                break;

            case 1:
                if (nowTime >= 1.5f)
                {
                    // GoTextImgを右から中央に移動させる
                    GoTextImg.GetComponent<GoTextMove>().StartMove();
                    nowSituation = 2;
                    nowTime = 0f;
                }
                break;

            case 2:
                // ゲーム開始後の処理
                if (nowTime >= 0.2f)
                {

                    StartSE[1].Play();
                    GameManagerObject.GetComponent<GameManager>().GameStart();
                    nowSituation = 3;
                    nowTime = 0f;
                    
                }
                break;
            case 3:

                if (nowTime >= 0.3f)
                {
                    // ReadyTextImgとGoTextImgをフェードアウトさせる
                    nowSituation = 4;
                    nowTime = 0f;
                }
                break;

            case 4:
                ReadyTextImg.GetComponent<UnityEngine.UI.Image>().color -= new Color(0, 0, 0, 1f * Time.unscaledDeltaTime);
                GoTextImg.GetComponent<UnityEngine.UI.Image>().color -= new Color(0, 0, 0, 1f * Time.unscaledDeltaTime);
            break;

        }


    }
}
