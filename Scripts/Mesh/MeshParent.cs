using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;

public class MeshParent : MonoBehaviour
{

    // マップ設定
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int chunkSize;

    // タイルテクスチャ設定
    [SerializeField] public Material tileMaterial;
    [SerializeField] private Texture2D spriteSheet; // テクスチャ
    [SerializeField] private int tilesPerWidth; // テクスチャ内のタイル数（横）
    [SerializeField] private int tilesPerHeight; // テクスチャ内のタイル数（縦）
    [SerializeField] private int uvDivision; // UV座標の分割数（テクスチャ内でタイルがどれだけ細かく分割されているか）

    // ゲームプレイ設定
    [SerializeField] private float limitYmin;
    [SerializeField] private float limitYmax;
    [SerializeField] private GameObject[] DropObjects;
    [SerializeField] private float[] DropRates;
    [SerializeField] private GameObject playerObject;

    bool isNoJudge = false;
    float NowMuteki = 0f;


    private int[,] map;
    private int[,] mapHP;
    private GameObject[,] chunkObjects;
    private int chunkCountX, chunkCountY;

    private int totalTiles;
    private int breakTiles = 0;

    private float limitXmax = 0f;
    private float rangeRate = 1.0f;
    private int imgOffset = 0;

    // 外部から設定されるオブジェクト
    private GameObject dropDamageItemParent;
    private GameObject gameStopManagerObject;
    private GameObject gameManagerObject;
    private GameObject seManagerObject;

    private List<Vector3> rebuildVertices = new(); // 頂点座標のリスト
    private List<int> rebuildTriangles = new(); // 三角形の頂点のリスト(どの3点が三角形を形成するか)
    private List<Vector2> rebuildUvs = new(); // UV座標のリスト(テクスチャのどの部分を頂点に貼り付けるか)

    private HashSet<(int, int)> affectedChunks = new();

    // タイルの4隅のオフセットリスト（左上、右上、右下、左下の順）
    private static int[] X_OFFSET_LIST = { 0, 1, 1, 0 };
    private static int[] Y_OFFSET_LIST = { 1, 1, 0, 0 };


    private const int HEALTHY_TILE_TEXTURE_INDEX = 0; // HPが十分なタイルのテクスチャインデックス
    private const int DAMAGED_TILE_TEXTURE_INDEX = 1; // HPが減少しているタイルのテクスチャインデックス
    private const int DAMAGE_THRESHOLD_HP = 60; // HPがこの値を下回るとテクスチャ切り替え

    void Update()
    {
        NowMuteki -= Time.deltaTime;
    }

    // 壁生成・メッシュ生成の初期化
    public void CreateThisMeshParent(int newWidth, int newHP, float newRangeRate, int newImgN) // newImgN は未使用
    {
        width = newWidth;
        map = new int[width, height];
        mapHP = new int[width, height];

        totalTiles = width * height;
        rangeRate = newRangeRate;
        imgOffset = newImgN;

        // 壁の生成()
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // 元のロジック: Random.Range(1, 9) == 0 は1/8の確率で0。つまり7/8の確率で1。
                map[x, y] = Random.Range(1, 9) != 0 ? 1 : 0;
                if (map[x, y] != 0)
                {
                    mapHP[x, y] = newHP;
                }
            }
        }

        // チャンクの生成
        chunkCountX = Mathf.CeilToInt(width / (float)chunkSize);
        chunkCountY = Mathf.CeilToInt(height / (float)chunkSize);
        chunkObjects = new GameObject[chunkCountX, chunkCountY];

        // チャンクの生成と初期メッシュ構築
        for (int cx = 0; cx < chunkCountX; cx++)
        {
            for (int cy = 0; cy < chunkCountY; cy++)
            {
                GameObject obj = new GameObject($"Chunk_{cx}_{cy}");
                obj.transform.SetParent(transform, false); // worldPositionStays: false を明示的に指定

                obj.AddComponent<MeshFilter>();
                var renderer = obj.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = tileMaterial; // materialの代わりにsharedMaterialを使うことで描画効率UP

                chunkObjects[cx, cy] = obj;
                RebuildChunk(cx, cy);
            }
        }
    }

    // 攻撃を受けたときの処理
    public void BombAttack(Vector3 position, float[] radius, int[] damage, float attackRate, float shotAngle, GameObject thisAttackerObject)
    {

        // ドロップアイテムへの攻撃判定
        for (int i = 0; i < dropDamageItemParent.transform.childCount; i++)
        {
            GameObject child = dropDamageItemParent.transform.GetChild(i).gameObject;
            if (child != thisAttackerObject && Vector3.Distance(position, child.transform.position) <= (radius[0] * rangeRate + child.transform.localScale.x))
            {
                var dropDamageItem = child.GetComponent<DropDamageItem>();
                if (dropDamageItem != null)
                {
                    for (int j = 0; j < damage.Length; j++)
                    {
                        dropDamageItem.takeDamage(damage[j], shotAngle);
                    }
                }
            }
        }

        if (isNoJudge || NowMuteki > 0f) return;
        position -= transform.position;


        affectedChunks.Clear();

        // 壁への攻撃判定
        for (int i = 0; i < radius.Length; i++)
        {
            if (isNoJudge) return;

            float thisRadius = radius[i] * rangeRate;
            int thisDamage = damage[i];

            int x_min = Mathf.CeilToInt(position.x - thisRadius);
            int x_max = Mathf.FloorToInt(position.x + thisRadius);
            int y_min = Mathf.CeilToInt(position.y - thisRadius);
            int y_max = Mathf.FloorToInt(position.y + thisRadius);

            float r_squared = thisRadius * thisRadius;

            for (int x = x_min; x <= x_max; x++)
            {
                for (int y = y_min; y <= y_max; y++)
                {
                    if (isNoJudge) return;
                    if (!InBounds(x, y) || map[x, y] == 0) continue;

                    float dx = position.x - x;
                    float dy = position.y - y;
                    if (dx * dx + dy * dy <= r_squared)
                    {
                        mapHP[x, y] -= (int)(thisDamage * attackRate);

                        if (mapHP[x, y] <= 0)
                        {
                            map[x, y] = 0;
                            breakTiles++;
                            DropItem(new Vector3(x, y) + transform.position, position);
                        }

                        affectedChunks.Add((x / chunkSize, y / chunkSize));
                    }
                }
            }
        }

        if (gameManagerObject != null)
        {
            gameManagerObject.GetComponent<GameManager>().SetBreakCount(totalTiles, breakTiles);
        }

        foreach (var (cx, cy) in affectedChunks)
        {
            RebuildChunk(cx, cy);
        }
    }

    // 点と半径が与えられたとき、それが壁に当たるかの判定
    public bool isHit(float x, float y, float radius)
    {
        // 範囲外への攻撃は常にヒットとみなす
        if (x + radius >= limitXmax || y - radius < limitYmin || y + radius > limitYmax)
        {
            return true;
        }

        // 攻撃位置をローカル座標に変換
        x -= transform.position.x;
        y -= transform.position.y;

        // 攻撃範囲のバウンディングボックスを計算
        int x_min = Mathf.CeilToInt(x - radius);
        int x_max = Mathf.FloorToInt(x + radius);
        int y_min = Mathf.CeilToInt(y - radius);
        int y_max = Mathf.FloorToInt(y + radius);

        // 壁への攻撃判定
        for (int x_i = x_min; x_i <= x_max; x_i++)
        {
            for (int y_i = y_min; y_i <= y_max; y_i++)
            {
                if (InBounds(x_i, y_i) && map[x_i, y_i] != 0)
                {
                    float dx = x - x_i;
                    float dy = y - y_i;
                    if (dx * dx + dy * dy <= radius * radius)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // 全チャンクを削除し、壁をリセット
    public void ClearMeshParent()
    {
        isNoJudge = true;
        breakTiles = 0;
        NowMuteki = 0.1f;

        // 子オブジェクトを後ろからループして削除
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        isNoJudge = false;
    }



    // チャンクを再構築する
    private void RebuildChunk(int chunkX, int chunkY)
    {
        int startX = chunkX * chunkSize;
        int startY = chunkY * chunkSize;
        int endX = Mathf.Min(startX + chunkSize, width);
        int endY = Mathf.Min(startY + chunkSize, height);

        // 再構築用のリストをクリア
        rebuildVertices.Clear();
        rebuildTriangles.Clear();
        rebuildUvs.Clear();
        int vertIndex = 0;

        // チャンク内のタイルをループして頂点、三角形、UVを生成
        for (int x = startX; x < endX; x++)
        {
            for (int y = startY; y < endY; y++)
            {
                Vector3 bottomLeft = new Vector3(x, y);
                Vector3 bottomRight = new Vector3(x + 1, y);
                Vector3 topLeft = new Vector3(x, y + 1);
                Vector3 topRight = new Vector3(x + 1, y + 1);
                Vector3 center = new Vector3(x + 0.5f, y + 0.5f);

                rebuildVertices.Add(topLeft);
                rebuildVertices.Add(topRight);
                rebuildVertices.Add(bottomRight);
                rebuildVertices.Add(bottomLeft);
                rebuildVertices.Add(center);

                // タイルの4隅のオフセットリスト（左上、右上、右下、左下の順）
                for (int i = 0; i < 4; i++)
                {
                    int x1 = X_OFFSET_LIST[i] + x;
                    int y1 = Y_OFFSET_LIST[i] + y;
                    int x2 = X_OFFSET_LIST[(i + 1) % 4] + x;
                    int y2 = Y_OFFSET_LIST[(i + 1) % 4] + y;

                    // 両方のタイルが存在する場合に三角形を追加
                    if (InBounds(x1, y1) && InBounds(x2, y2) && map[x1, y1] != 0 && map[x2, y2] != 0)
                    {
                        rebuildTriangles.Add(vertIndex + i);
                        rebuildTriangles.Add(vertIndex + ((i + 1) % 4));
                        rebuildTriangles.Add(vertIndex + 4);
                    }
                }

                // 平均HPを計算してを変化させる
                int averageHP = 0;
                for (int i = 0; i < 4; i++)
                {
                    int x1 = X_OFFSET_LIST[i] + x;
                    int y1 = Y_OFFSET_LIST[i] + y;
                    if (InBounds(x1, y1) && map[x1, y1] != 0)
                    {
                        averageHP += mapHP[x1, y1];
                    }
                }
                averageHP /= 4;

                // HPに基づいてテクスチャインデックスを決定
                int index = (averageHP < DAMAGE_THRESHOLD_HP) ? DAMAGED_TILE_TEXTURE_INDEX + (imgOffset - 1) * 3 : HEALTHY_TILE_TEXTURE_INDEX + (imgOffset - 1) * 3;

                // テクスチャ内のタイル位置を計算
                int tx = index % tilesPerWidth;
                int ty = tilesPerHeight - 1 - (index / tilesPerWidth);
                float texUnit = 1f / tilesPerWidth;

                float offsetAddX = 1f / uvDivision * (x % uvDivision) * texUnit;
                float offsetAddY = 1f / uvDivision * (y % uvDivision) * texUnit;

                float uMin = tx * texUnit + offsetAddX;
                float vMin = ty * texUnit + offsetAddY;
                float uMax = (tx + 1f / uvDivision) * texUnit + offsetAddX;
                float vMax = (ty + 1f / uvDivision) * texUnit + offsetAddY;

                // UV座標の追加
                rebuildUvs.Add(new Vector2(uMin, vMax)); // TopLeft
                rebuildUvs.Add(new Vector2(uMax, vMax)); // TopRight
                rebuildUvs.Add(new Vector2(uMax, vMin)); // BottomRight
                rebuildUvs.Add(new Vector2(uMin, vMin)); // BottomLeft
                rebuildUvs.Add(new Vector2((uMin + uMax) * 0.5f, (vMin + vMax) * 0.5f)); // Center

                vertIndex += 5;
            }
        }

        // メッシュの更新
        var meshFilter = chunkObjects[chunkX, chunkY].GetComponent<MeshFilter>();
        Mesh mesh = meshFilter.mesh;
        if (mesh == null)
        {
            mesh = new Mesh { name = $"ChunkMesh_{chunkX}_{chunkY}" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            meshFilter.mesh = mesh;
        }

        mesh.Clear();
        mesh.SetVertices(rebuildVertices);
        mesh.SetTriangles(rebuildTriangles, 0);
        mesh.SetUVs(0, rebuildUvs);
        mesh.RecalculateNormals();
    }


    // ドロップアイテムの生成(出現位置と中心位置を引数に取る)
    private void DropItem(Vector3 dropPosition, Vector3 centerPosition)
    {
        // ドロップアイテムの生成
        for (int i = 0; i < DropObjects.Length; i++)
        {
            // ランダムで生成するかどうかを決定
            if (Random.value < DropRates[i]) 
            {
                GameObject dropObject = Instantiate(DropObjects[i], dropPosition, Quaternion.identity);

                // ドロップアイテムの初期設定
                if (i == 0)
                {
                    // 経験値オーブ
                    var expOrb = dropObject.GetComponent<ExpOrb>();
                    if (expOrb != null)
                    {
                        expOrb.setAngle(centerPosition);
                        expOrb.setPlayerObject(playerObject);
                    }
                }
                else
                {
                    // 爆弾系アイテム
                    var dropItem = dropObject.GetComponent<DropDamageItem>();
                    if (dropItem != null)
                    {
                        dropObject.transform.SetParent(dropDamageItemParent.transform, true);
                        dropItem.setMeshParentObject(gameObject);
                        dropItem.setAngle(centerPosition);
                        dropItem.setGameStopManagerObject(gameStopManagerObject);
                        dropItem.setSEManagerObject(seManagerObject);
                    }
                }
            }
        }
    }





    private bool InBounds(int x, int y) => x >= 0 && x < width && y >= 0 && y < height;
    public void setDropRate(int index, float newRate)
    {
        if (index >= 0 && index < DropRates.Length)
        {
            DropRates[index] = newRate;
        }
    }

    public void SetDropDamageItemParent(GameObject newParent) { dropDamageItemParent = newParent; }
    public void SetGameStopManagerObject(GameObject newGameStopManagerObject) { gameStopManagerObject = newGameStopManagerObject; }
    public void setUVDivision(int newUVDivision) { uvDivision = newUVDivision; }
    public void SetPlayerObject(GameObject newPlayerObject) { playerObject = newPlayerObject; }
    public void SetGameManagerObject(GameObject newGameManagerObject) { gameManagerObject = newGameManagerObject; }
    public void SetLimitXmax(float newLimitXmax) { limitXmax = newLimitXmax; }
    public void SetSEManagerObject(GameObject newSEManagerObject) { seManagerObject = newSEManagerObject; }
}