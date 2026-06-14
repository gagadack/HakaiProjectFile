using UnityEngine;

public class ShotRateUpImg : MonoBehaviour
{
    [SerializeField] GameObject thisOBJ;

    float displaytime = 1.2f;
    float nowDisplayTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        nowDisplayTime -= Time.unscaledDeltaTime;
        if (nowDisplayTime <= 0f)
        {
            transform.localPosition = new Vector2(-878, -1138); // 初期位置に戻す
        }
    }

    public void Display()
    {
        thisOBJ.GetComponent<UIMove>().StartMove(new Vector2(-878, -1138), new Vector2(-878, -989), 0.2f);
        nowDisplayTime = displaytime;
    }
}
