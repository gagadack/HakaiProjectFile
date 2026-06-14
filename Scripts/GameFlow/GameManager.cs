using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    // 参照する各ゲームオブジェクト
    [SerializeField] GameObject playerObject;
    [SerializeField] GameObject meshParentPrefabObject;
    [SerializeField] GameObject TimeManagerObject;
    [SerializeField] GameObject UIManagerObject;
    [SerializeField] GameObject XLimitWallObject;
    [SerializeField] GameObject SEManagerObject;
    [SerializeField] GameObject LvUpManagerObject;
    [SerializeField] GameObject BGMManagerObject;
    [SerializeField] GameObject FlashObject;
    [SerializeField] GameObject CameraObject;
    [SerializeField] GameObject PlayGuideObject;


    // BGMとSEのAudioSource配列
    [SerializeField] AudioSource[] SESource;

    // UV分割数
    [SerializeField] int uvDivision;

    // CSVから読み込んだ壁データを格納するリスト
    public List<WallData> wallDataList = new List<WallData>();





    [SerializeField] float XLimitWallMoveSpeed;
    [SerializeField] float XLimitWalBuffer;
    [SerializeField] float canMoveMinXBuf;

    int nowWave = 1;
    int nowWall = 0;
    ulong score = 0;




    GameObject NowMeshParentObject;

    ulong totalTiles = 0;
    ulong breakTiles = 0;
    float breakRate = 0f;




    [SerializeField] float nextStartX;
    [SerializeField] int widthAdd;
    [SerializeField] GameObject DropDamageItemParent;
    [SerializeField] GameObject stopManagerObject;


    [SerializeField] float targetRate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // CSV読み込み関数
    void LoadCsvFromStream(TextReader reader)
    {
        string line;
        bool isFirstLine = true;

        // CSVの各行を読み込んでWallDataオブジェクトに変換し、リストに追加する
        while ((line = reader.ReadLine()) != null)
        {
            if (isFirstLine)
            {
                isFirstLine = false; // ヘッダーをスキップ
                continue;
            }

            string[] values = line.Split(',');

            if (values.Length < 7) continue;

            WallData data = new WallData
            {
                ID = int.Parse(values[0]),
                ImgN = int.Parse(values[1]),
                Num = int.Parse(values[2]),
                WidthBace = int.Parse(values[3]),
                WidthAdd = int.Parse(values[4]),
                HP = int.Parse(values[5]),
                RangeRate = float.Parse(values[6])
            };

            wallDataList.Add(data);
        }
    }





    // Update is called once per frame
    void Update()
    {
        // 制限壁を移動
        if (XLimitWallObject.transform.position.x < nextStartX + XLimitWalBuffer - 1f)
        {
            XLimitWallObject.transform.position += new Vector3(XLimitWallMoveSpeed * Time.deltaTime, 0, 0);
            if (XLimitWallObject.transform.position.x > nextStartX + XLimitWalBuffer - 1f)
            {
                XLimitWallObject.transform.position = new Vector3(nextStartX + XLimitWalBuffer - 1f, XLimitWallObject.transform.position.y, XLimitWallObject.transform.position.z);
            }

            NowMeshParentObject.GetComponent<MeshParent>().SetLimitXmax(XLimitWallObject.transform.position.x - XLimitWalBuffer);
        }
    }

    // ゲーム開始処理
    public void GameStart()
    {

        wallDataList.Clear();

        #if UNITY_EDITOR || UNITY_STANDALONE
                // 開発用：StreamingAssets から読み込む
                string path = Application.streamingAssetsPath + "/LevelWall.csv";

                if (!File.Exists(path))
                {
                    Debug.LogError("ファイルが見つかりません: " + path);
                    return;
                }

                try
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var sr = new StreamReader(fs, Encoding.GetEncoding("utf-8")))
                    {
                        LoadCsvFromStream(sr);
                    }

                    Debug.Log("StreamingAssetsからCSV読み込み成功: " + path);
                }
                catch (IOException e)
                {
                    Debug.LogError("CSV読み込みエラー: " + e.Message);
                }

        #elif UNITY_WEBGL
                // WebGL ビルド用：Resourcesから読み込む
                TextAsset csvFile = Resources.Load<TextAsset>("LevelWall");
                if (csvFile == null)
                {
                    Debug.LogError("ResourcesからCSVファイルが見つかりません: LevelWall.csv");
                    return;
                }

                using (var sr = new StringReader(csvFile.text))
                {
                    LoadCsvFromStream(sr);
                }

                Debug.Log("ResourcesからCSV読み込み成功");
        #endif

                CreateMeshParent();

                stopManagerObject.GetComponent<GameStopManager>().SetGameStart();
                BGMManagerObject.GetComponent<BGMManager>().StartBGM(0);
    }






    // 初回のメッシュ親を作成
    void CreateMeshParent()
    {

        // メッシュ親を作成
        NowMeshParentObject = Instantiate(meshParentPrefabObject, Vector3.zero, Quaternion.identity);
        var meshParentComponent = NowMeshParentObject.GetComponent<MeshParent>();

        meshParentComponent.SetGameManagerObject(gameObject);
        meshParentComponent.SetSEManagerObject(SEManagerObject);
        meshParentComponent.SetLimitXmax(nextStartX + wallDataList[0].WidthBace * uvDivision);
        meshParentComponent.SetPlayerObject(playerObject);
        meshParentComponent.SetDropDamageItemParent(DropDamageItemParent);
        meshParentComponent.setUVDivision(uvDivision);
        meshParentComponent.SetGameStopManagerObject(stopManagerObject);

        // PlayerのMeshParentObjectを設定
        playerObject.GetComponent<Player>().SetMeshParentObject(NowMeshParentObject);

        Debug.Log("初回のメッシュ親を作成");


        RestartMeshParent();
    }

    // メッシュ親をリフレッシュ
    void RestartMeshParent()
    {

        WallData nextWallData = wallDataList[nowWave - 1];
        int nextWidth = (nextWallData.WidthBace + nextWallData.WidthAdd * nowWall) * uvDivision;
        int nextImgN = nextWallData.ImgN;
        int nextHP = nextWallData.HP;
        float nextRangeRate = nextWallData.RangeRate;


        NowMeshParentObject.GetComponent<MeshParent>().CreateThisMeshParent(nextWidth, nextHP, nextRangeRate, nextImgN);
        NowMeshParentObject.transform.position = new Vector3(nextStartX, 0, 0);
        playerObject.GetComponent<Player>().CanMoveMinXSet(nextStartX - canMoveMinXBuf);
        nextStartX += nextWidth;
    }


    // 破壊率を更新
    public void SetBreakCount(int totalTiles, int breakTiles)
    {
        // スコアの更新
        score += (ulong)breakTiles - this.breakTiles;

        // SEの再生
        if (breakTiles > (int)this.breakTiles)
        {
            SEManagerObject.GetComponent<SEManager>().PlayBreakSE(0, breakTiles - (int)this.breakTiles);
            SEManagerObject.GetComponent<SEManager>().PlayBreakSE(3, breakTiles - (int)this.breakTiles);
        }

        // 破壊率の更新
        this.totalTiles = (ulong)totalTiles;
        this.breakTiles = (ulong)breakTiles;
        breakRate = (float)breakTiles / totalTiles * 100f;
        UIManagerObject.GetComponent<UIManager>().DataUpdate(Mathf.Min(breakRate / targetRate * 100f, 100f));

        // 破壊率が目標値を超えたら壁クリア・次の壁へ
        if (breakRate >= targetRate)
        {
            ClearThisTarget();
        }

        CameraObject.GetComponent<PlayerCamera>().setShakeCamera(0.03f);
    }



    // 全破壊した際に呼び出される関数
    void ClearThisTarget()
    {
        FlashObject.GetComponent<FlashScript>().Flash();
        PlayGuideObject.SetActive(false);

        
        nowWall++;
        if (nowWall >= wallDataList[nowWave - 1].Num)
        {
            // ウェーブクリア時の処理
            nowWall = 0;
            nowWave++;
            if (nowWave > wallDataList.Count)
            {
                // 全ウェーブクリア後は無限ループ
                nowWave = wallDataList.Count - 1;
            }

            LvUpManagerObject.GetComponent<LvUpManager>().LvUpAdd();
        }
        else
        {
            // 通常壁クリア時の処理
            stopManagerObject.GetComponent<GameStopManager>().HitStopSet(0.1f, 0.5f);
            TimeManagerObject.GetComponent<TimeManager>().ThisClear();
        }

        // UIの更新
        UIManagerObject.GetComponent<UIManager>().SetWave(nowWave, nowWall + 1, wallDataList[nowWave - 1].Num);


        breakTiles = 0;

        NowMeshParentObject.GetComponent<MeshParent>().ClearMeshParent();
        RestartMeshParent();

        // SEの再生
        SESource[0].PlayOneShot(SESource[0].clip);
        SESource[0].PlayOneShot(SESource[1].clip);
    }
    

    public ulong GetBreakTiles()
    {
        return score;
    }

        public float getLimitXmax()
    {
        return XLimitWallObject.transform.position.x - XLimitWalBuffer;
    }

    
}
