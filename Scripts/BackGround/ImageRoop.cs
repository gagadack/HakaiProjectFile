using UnityEngine;

public class ImageRoop : MonoBehaviour
{

    [SerializeField] GameObject ImageObject;

    [SerializeField] float MoveAddDistance;
    [SerializeField] int imageNum;
    [SerializeField] float imageWidth;
    [SerializeField] bool isMiller;
    [SerializeField] float bufXLength;

    [SerializeField] GameObject PlayerObject;
    
    GameObject [] ImageObjects;

    int minImageNum = 0;


    
    void Start()
    {
        // 画像の幅を取得して、必要な数だけ画像を生成して配置する
        imageWidth = ImageObject.GetComponent<Renderer>().bounds.size.x;
        ImageObjects = new GameObject[imageNum];

        for (int i = 0; i < imageNum; i++)
        {
            GameObject newImage = Instantiate(ImageObject, transform);
            newImage.transform.localPosition = new Vector3(i * (imageWidth - MoveAddDistance), 0, 0);
            if (i % 2 == 0 && isMiller)
            {
                newImage.transform.localScale = new Vector3(newImage.transform.localScale.x, newImage.transform.localScale.y * -1f, newImage.transform.localScale.z);
            }

            ImageObjects[i] = newImage;
        }
    }

    
    void Update()
    {
        // 画像を移動してループさせる
        if(ImageObjects[minImageNum].transform.position.x < PlayerObject.transform.position.x - bufXLength)
        {
            ImageObjects[minImageNum].transform.position += imageWidth * imageNum * Vector3.right - Vector3.right * MoveAddDistance;
            minImageNum++;
            if (minImageNum >= imageNum)
            {
                minImageNum = 0;
            }
        }
    }
}
