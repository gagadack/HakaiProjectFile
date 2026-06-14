using UnityEngine;

public class BGMManager : MonoBehaviour
{
    [SerializeField] AudioSource[] bgmSource;

    int nextStartAudioIndex = 0;
    float nextStartAudioWait = 0f;
    bool isNextStartAudioQWait = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    void Update()
    {

        // BGM再生予約の待機処理
        if (isNextStartAudioQWait)
        {
            nextStartAudioWait -= Time.unscaledDeltaTime;
            if (nextStartAudioWait <= 0f)
            {
                isNextStartAudioQWait = false;
                nextAudioStart();
            }
        }
    }


    // BGM再生予約。指定時間後に再生開始することも可能
    public void StartBGM(int index, float audioStartLate = 0f)
    {
        for (int i = 0; i < bgmSource.Length; i++)
        {
            if (i == 0)
            {
                bgmSource[0].Pause();
            }
            else
            {
                bgmSource[i].Stop();
            }
        }


        nextStartAudioIndex = index;
        nextStartAudioWait = audioStartLate;
        isNextStartAudioQWait = true;
    }


    // 実際にBGMを再生する
    void nextAudioStart()
    {
        if (nextStartAudioIndex == 0)
        {
            if (bgmSource[0].time == 0)
            {
                bgmSource[0].Play();
            }
            else
            {
                bgmSource[0].UnPause();
            }

        }
        else
        {
            bgmSource[nextStartAudioIndex].Play();
        }
    }
}
