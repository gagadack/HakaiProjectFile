using UnityEngine;
using System.Collections.Generic;

public class NewTopography : MonoBehaviour
{
    [SerializeField] int width = 20;
    [SerializeField] int height = 5;
    [SerializeField] int chunkSize = 32;

    int[,] map;
    int[,] mapHP;

    public int tileResolution = 32;
    public Texture2D spriteSheet;
    public int tilesPerWidth = 10;
    public int tilesPerHeight = 10;
    public int uvDivision = 15;

    [SerializeField] public Material tileMaterial;

    GameObject[,] chunkObjects;
    int chunkCountX, chunkCountY;

    void Start()
    {
        map = new int[width, height];
        mapHP = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                map[x, y] = Random.Range(1, 9) == 0 ? 0 : 1;
                if (map[x, y] != 0)
                {
                    mapHP[x, y] = 100; // 初期HPを100に設定
                }
            }
        }

        chunkCountX = Mathf.CeilToInt(width / (float)chunkSize);
        chunkCountY = Mathf.CeilToInt(height / (float)chunkSize);
        chunkObjects = new GameObject[chunkCountX, chunkCountY];

        // チャンクごとにメッシュを生成
        for (int cx = 0; cx < chunkCountX; cx++)
        {
            for (int cy = 0; cy < chunkCountY; cy++)
            {
                GameObject obj = new GameObject($"Chunk_{cx}_{cy}");
                obj.transform.parent = this.transform;
                obj.transform.localPosition = Vector3.zero;

                obj.AddComponent<MeshFilter>();
                var renderer = obj.AddComponent<MeshRenderer>();
                renderer.material = tileMaterial;
                renderer.material.mainTexture = spriteSheet;

                chunkObjects[cx, cy] = obj;

                RebuildChunk(cx, cy);
            }
        }
    }



    // チャンクの再構築
    void RebuildChunk(int chunkX, int chunkY)
    {
        int startX = chunkX * chunkSize;
        int startY = chunkY * chunkSize;
        int endX = Mathf.Min(startX + chunkSize, width - 1);
        int endY = Mathf.Min(startY + chunkSize, height - 1);

        List<Vector3> vertices = new();
        List<int> triangles = new();
        List<Vector2> uvs = new();
        int vertIndex = 0;


        for (int x = startX; x < endX; x++)
        {
            for (int y = startY; y < endY; y++)
            {
                // 全部のタイルで生成（非表示チェックは後で）
                Vector3 bottomLeft = new Vector3(x, y);
                Vector3 bottomRight = new Vector3(x + 1, y);
                Vector3 topLeft = new Vector3(x, y + 1);
                Vector3 topRight = new Vector3(x + 1, y + 1);
                Vector3 center = new Vector3(x + 0.5f, y + 0.5f);

                vertices.Add(topLeft);
                vertices.Add(topRight);
                vertices.Add(bottomRight);
                vertices.Add(bottomLeft);
                vertices.Add(center); // 中心点

                int[] XList = { 0, 1, 1, 0 };
                int[] YList = { 1, 1, 0, 0 };

                for (int i = 0; i < 4; i++)
                {
                    int x1 = XList[i] + x;
                    int y1 = YList[i] + y;
                    int x2 = XList[(i + 1) % 4] + x;
                    int y2 = YList[(i + 1) % 4] + y;

                    if (InBounds(x1, y1) && InBounds(x2, y2) &&
                        map[x1, y1] != 0 && map[x2, y2] != 0)
                    {
                        triangles.Add(vertIndex + i);
                        triangles.Add(vertIndex + ((i + 1) % 4));
                        triangles.Add(vertIndex + 4);
                    }
                }

                int minHP = 10000000;

                for (int i = 0; i < 4; i++)
                {
                    int x1 = XList[i] + x;
                    int y1 = YList[i] + y;
                    if (InBounds(x1, y1) && map[x1, y1] != 0)
                    {
                        minHP = Mathf.Min(minHP, mapHP[x1, y1]);
                    }
                }

                int index = 3;
                if(minHP < 60) index = 4;

                int tx = index % tilesPerWidth;
                int ty = tilesPerHeight - 1 - (index / tilesPerWidth);
                float texUnit = 1f / tilesPerWidth;

                float offsetAddX = 1f / uvDivision * (x % uvDivision) * texUnit;
                float offsetAddY = 1f / uvDivision * (y % uvDivision) * texUnit;

                Vector2 uvBottomLeft = new Vector2(tx * texUnit + offsetAddX, ty * texUnit + offsetAddY);
                Vector2 uvBottomRight = new Vector2((tx + 1f / uvDivision) * texUnit + offsetAddX, ty * texUnit + offsetAddY);
                Vector2 uvTopLeft = new Vector2(tx * texUnit + offsetAddX, (ty + 1f / uvDivision) * texUnit + offsetAddY);
                Vector2 uvTopRight = new Vector2((tx + 1f / uvDivision) * texUnit + offsetAddX, (ty + 1f / uvDivision) * texUnit + offsetAddY);
                Vector2 uvCenter = new Vector2((tx + 0.5f / uvDivision) * texUnit + offsetAddX, (ty + 0.5f / uvDivision) * texUnit + offsetAddY);

                uvs.Add(uvTopLeft);
                uvs.Add(uvTopRight);
                uvs.Add(uvBottomRight);
                uvs.Add(uvBottomLeft);
                uvs.Add(uvCenter);

                vertIndex += 5;
            }
        }

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();

        chunkObjects[chunkX, chunkY].GetComponent<MeshFilter>().mesh = mesh;
    }
    

    bool InBounds(int x, int y){return x >= 0 && x < width && y >= 0 && y < height;}
}
