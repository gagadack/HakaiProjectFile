using UnityEngine;
using UnityEngine.UI;

public class FlashScript : MonoBehaviour
{

    // 画面フラッシュ演出


    [SerializeField] Image flashImage;
    float flashMinusAlpha = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        flashImage.color -= new Color(0, 0, 0, flashMinusAlpha * Time.unscaledDeltaTime);
    }

    public void Flash()
    {
        flashImage.color = new Color(1, 1, 1, 0.2f);
    }
}
