using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms.Impl;
using unityroom.Api;

public class Player : MonoBehaviour
{

    [SerializeField] float moveSpeed;
    [SerializeField] float moveReverseRate; // 壁とかで進めないときに反対方向に押し返される割合

    [SerializeField] float PlayerShotSize;
    [SerializeField] float ShotSpeed;

    [SerializeField] float shotRate; // ショットの発射間隔（秒）

    float nowShotInterval = 1f;
    int totalScore = 0;
    int nowShotRateLevel = 1;

    bool isShooting = false;

    [SerializeField] float shootingMoveSpeedRate; // ショット中の移動減速割合

    [SerializeField] float canMoveMinX;

   [SerializeField] float getExpDistance ;

    bool isNowGameTime = true;

    [SerializeField] int needExp; // レベルアップに必要な経験値
    [SerializeField] int needExpAdd; // レベルアップ後に必要な経験値の増加量
    [SerializeField] float attackRate;
    [SerializeField] float decreaseShotRate; // レベルアップごとにshotRateにかける減少率
    [SerializeField] float minShotRate; // shotRateの最小値


    [SerializeField] float scoreSendInterval;
    [SerializeField] float nowScoreSendInterval;

    Vector2 targetPosition;

    int exp = 0;


    [SerializeField] GameObject MeshParentObject;
    [SerializeField] GameObject PlayerShtoObject;

    [SerializeField] Camera mainCameraObject;
    [SerializeField] GameObject LvUpManagerObject;
    [SerializeField] GameObject SEManagerObject;
    [SerializeField] GameObject DropDamageItemParent;
    [SerializeField] GameObject UIManagerObject;
    [SerializeField] GameObject ReticleObject;
    [SerializeField] GameObject UnityRoomRankingObject;
    [SerializeField] AudioSource LevelUpSE;
    [SerializeField] GameObject ShotRateUpTextImage;


    public List<LvUpData> thisLvUpData = new List<LvUpData>();

    int [] PlayerLevel;


    private PlayerInputActions inputActions;
    private Vector2 moveInput;

    // CSVからパラメーターデータ読み込み
    private void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();

        PlayerLevel = new int[] { 1, 1, 1, 1, 1 }; // 初期レベル設定
        List<string> lines = new List<string>();

    #if UNITY_EDITOR || UNITY_STANDALONE
        // 【開発中用】StreamingAssetsからCSVを読み込む
        string path = Application.streamingAssetsPath + "/LvUpData.csv";
        try
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs, Encoding.GetEncoding("utf-8")))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            Debug.Log("StreamingAssetsからLvUpData.csv読み込み成功");
        }
        catch (IOException e)
        {
            Debug.LogError("CSV読み込みエラー: " + e.Message);
        }

    #elif UNITY_WEBGL
        // WebGLビルドでのビルド用

        TextAsset csvFile = Resources.Load<TextAsset>("LvUpData");
        if (csvFile == null)
        {
            Debug.LogError("ResourcesにLvUpData.csvが見つかりません");
        }
        else
        {
            using (var sr = new StringReader(csvFile.text))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            Debug.Log("ResourcesからLvUpData.csv読み込み成功");
        }
    #endif

        // CSVの内容をLvUpDataのリストに変換
        for (int i = 1; i < lines.Count; i++) // 1行目はヘッダーなのでスキップ
        {
            string[] values = lines[i].Split(',');

            LvUpData LD = new LvUpData
            {
                Id = int.Parse(values[0]),
                Name = values[1],
                Info = values[2],
                UpperName = values[3],
                State = new float[10]
            };

            for (int j = 0; j < 10; j++)
            {
                LD.State[j] = float.Parse(values[4 + j]);
            }

            thisLvUpData.Add(LD);
        }

        // データ読み込み後の初期化処理
        SetNewPlayerLevel(PlayerLevel);
        LvUpManagerObject.GetComponent<LvUpManager>().SetPlayerData(thisLvUpData, gameObject, PlayerLevel);
        UIManagerObject.GetComponent<UIManager>().SetScore(0, exp, 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        setTargetPosition(); // マウスの位置を取得して、プレイヤーの向きやレティクル位置を変える
        move(); // プレイヤーの移動処理


        // 発射処理
        isShooting = inputActions.Player.Shot.IsPressed(); // マウスクリック判定
        if (isShooting && nowShotInterval <= 0f)
        {
            // 発射
            nowShotInterval = shotRate;
            Shot();
        }
        nowShotInterval -= Time.deltaTime;

        // 一定間隔でスコアランキング送信(UnityRoom用)
        nowScoreSendInterval += Time.deltaTime;
        if (nowScoreSendInterval >= scoreSendInterval)
        {
            nowScoreSendInterval = 0f;
            UnityroomApiClient.Instance.SendScore(1, totalScore, ScoreboardWriteMode.HighScoreDesc);
        }

    }


    // マウスの位置を取得して、プレイヤーの向きやレティクル位置を変える
    void setTargetPosition()
    {
        Vector3 mousePosition = mainCameraObject.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        targetPosition = new Vector2(mousePosition.x, mousePosition.y);

        // プレイヤーの向きをマウスの位置に向ける
        this.transform.rotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, (Vector2)transform.position - targetPosition) - 180f);

        // レティクルの位置をマウスの位置に合わせる
        ReticleObject.transform.position = targetPosition;
    }


    // プレイヤーの移動処理
    void move()
    {
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(moveInput.x, moveInput.y, 0);

        float moveRate = moveSpeed * Time.deltaTime;

        // ショット中は移動速度を減少させる
        if (isShooting)
        {
            moveRate *= shootingMoveSpeedRate;
        }

        Vector3 newPosition = transform.position + direction * moveRate;
        Vector3 newPositionreverse = transform.position - direction * moveRate * moveReverseRate;

        // 移動範囲制限
        if (newPosition.x < canMoveMinX)
        {
            newPosition += new Vector3(moveRate * 2f, 0, 0);
        }
        if (newPositionreverse.x < canMoveMinX)
        {
            newPositionreverse += new Vector3(moveRate * 2f, 0, 0);
        }

        // メッシュ(壁)に当たらないか確認してから移動
        if(MeshParentObject != null){
            if (!MeshParentObject.GetComponent<MeshParent>().isHit(newPosition.x, newPosition.y, GetComponent<Transform>().localScale.x))
            {
                transform.position = newPosition;
            }
            else
            {
                // 当たっちゃう場合は、ちょっとだけ移動できるなら移動させる（壁に押し付けられる感じになる）
                if (!MeshParentObject.GetComponent<MeshParent>().isHit(newPositionreverse.x, newPositionreverse.y, GetComponent<Transform>().localScale.x / 2))
                {
                    transform.position = newPositionreverse;
                }
            }
        }

    }

    // ショット弾生成
    void Shot()
    {
        float shotAngle = Vector2.SignedAngle(Vector2.up, (Vector2)transform.position - targetPosition) - 90f;
        GameObject shot = Instantiate(PlayerShtoObject, transform.position, Quaternion.identity);
        shot.GetComponent<Shot>().SetThisShot(MeshParentObject, shotAngle, ShotSpeed, attackRate);
        shot.GetComponent<Shot>().SetDropDamageItemParent(DropDamageItemParent);

        shot.transform.localScale = new Vector3(PlayerShotSize, PlayerShotSize, 1f);
        SEManagerObject.GetComponent<SEManager>().PlayBreakSE(2, 1); // ショットの効果音を再生
    }


    public void SetMeshParentObject(GameObject newMeshParentObject)
    {
        MeshParentObject = newMeshParentObject;
    }


    public void CanMoveMinXSet(float newCanMoveMinX)
    {
        canMoveMinX = newCanMoveMinX;
    }

    public bool CanKeepExp(Vector3 expPosition)
    {
        if (Vector3.Distance(transform.position, expPosition) < getExpDistance)
        {
            return true;
        }

        return false;
    }


    // 経験値オーブを獲得
    public void GetExp(int expValue)
    {
        if (!isNowGameTime) return;


        exp += expValue;

        totalScore++;

        // レベルアップ判定
        if (exp >= needExp)
        {
            exp -= needExp;
            needExp += needExpAdd;

            // レベルアップ
            shotRate *= decreaseShotRate;
            if (shotRate < minShotRate)
            {
                shotRate = minShotRate; // 最小値を設定
            }

            nowShotRateLevel++;

            LevelUpSE.GetComponent<AudioSource>().Play();
            ShotRateUpTextImage.GetComponent<ShotRateUpImg>().Display();
        }

        UIManagerObject.GetComponent<UIManager>().SetScore(totalScore, exp, needExp, nowShotRateLevel); // UIの更新
        
        SEManagerObject.GetComponent<SEManager>().PlayBreakSE(1, 1); // 経験値獲得の効果音を再生
    }



    

    // レベルアップしたらパラメーターを更新
    public void SetNewPlayerLevel(int[] newPlayerLevel)
    {
        PlayerLevel = newPlayerLevel;

        PlayerShotSize = thisLvUpData[0].State[PlayerLevel[0] - 1];
        getExpDistance = thisLvUpData[1].State[PlayerLevel[1] - 1];
        moveSpeed = thisLvUpData[2].State[PlayerLevel[2] - 1];
        if (MeshParentObject != null)
        {
            MeshParentObject.GetComponent<MeshParent>().setDropRate(0, thisLvUpData[3].State[PlayerLevel[3] - 1]); // ドロップ率の更新
        }
        attackRate = thisLvUpData[4].State[PlayerLevel[4] - 1];


        // Debug.Log("Playerレベル更新: " + PlayerLevel[0] + ", " + PlayerLevel[1] + ", " + PlayerLevel[2] + ", " + PlayerLevel[3] + ", " + PlayerLevel[4]);
        // Debug.Log("PlayerShotSize: " + PlayerShotSize + ", getExpDistance: " + getExpDistance + ", moveSpeed: " + moveSpeed + ", attackRate: " + attackRate + ", GoldDropRate: " + thisLvUpData[3].State[PlayerLevel[3] - 1]);
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    public void SetIsNowGameTime(bool value)
    {
        isNowGameTime = value;
        UnityroomApiClient.Instance.SendScore(1, totalScore, ScoreboardWriteMode.HighScoreDesc);
    }

    public int[] getResultData()
    {
        return new int[] { totalScore, 0 };
    }

}
