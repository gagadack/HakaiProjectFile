using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{


    // メインメニューの管理

    [SerializeField] GameObject UsuallyImage;
    [SerializeField] GameObject CreditImage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void LoadStartGame()
    {
        // シーン名でロードする場合
        SceneManager.LoadScene("MainGame");
    }


    public void ShowCredit()
    {
        CreditImage.SetActive(true);
        UsuallyImage.SetActive(false);
    }

    public void HideCredit()
    {
        CreditImage.SetActive(false);
        UsuallyImage.SetActive(true);
    }
}
