using Unity.VisualScripting;
using UnityEngine;

public class SEManager : MonoBehaviour
{

    [SerializeField] AudioSource[] seSources;

    // 各SEの再生回数と再生間隔を管理するための変数
    float[][] seRange = new float[][] { new float[] { 0.9f, 1.1f }, new float[] { 0.9f, 1.0f }, new float[] { 0.9f, 1.0f }, new float[] { 0.9f, 1.0f }, new float[] { 0.9f, 1.0f }, new float[] { 0.9f, 1.0f }, new float[] { 0.9f, 1.0f } }; // 各SEの再生回数
    float[] minSERate = new float[] { 0.12f, 0.08f, 0.12f, 1.2f, 0.2f, 0.2f, 0.2f };
    float[] beforeSEPlay;

    int[] seQueue;






    
    void Start()
    {
        beforeSEPlay = new float[seSources.Length];
        seQueue = new int[seSources.Length];
    }

    // Update is called once per frame
    void Update()
    {
        PlaySE();
    }

    // SEを再生する。再生回数と再生間隔を管理している
    public void PlaySE()
    {
        for (int i = 0; i < seQueue.Length; i++)
        {
            if (seQueue[i] > 0 && beforeSEPlay[i] <= 0f)
            {
                var src = seSources[i];
                src.pitch = Random.Range(seRange[i][0], seRange[i][1]); // ピッチをランダムに設定
                src.clip = seSources[i].clip;
                src.PlayOneShot(src.clip);
                beforeSEPlay[i] = minSERate[i]; // 再生間隔を設定
                seQueue[i] = 0; // キューから1つ減らす
            }

            beforeSEPlay[i] -= Time.deltaTime; // 再生間隔を減らす
        }
    }
    
    // SE再生予約。seNumでSEの種類を指定し、BreakNumで再生回数を指定する
    public void PlayBreakSE(int seNum, int BreakNum)
    {
        seQueue[seNum] += BreakNum;
    }
}
