using UnityEngine;

public class GoTextMove : MonoBehaviour
{

    float maxScale = 2.7f;
    float nowScale = 0f;
    bool isMoving = false;
    float nowRotate = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            
            nowRotate += Time.unscaledDeltaTime * 1500f;

            if (nowRotate >= 360f)
            {
                nowRotate = 360f;
            }

            transform.localRotation = Quaternion.Euler(0f, 0f, -nowRotate);


            nowScale += Time.unscaledDeltaTime*7f;
            transform.localScale = new Vector3(nowScale, nowScale, nowScale);

            if (nowScale >= maxScale)
            {
                isMoving = false;
            }
            
        }
    }


    public void StartMove()
    {
        isMoving = true;
        nowScale = 0f;
        transform.localScale = new Vector3(nowScale, nowScale, nowScale);
    }
}
