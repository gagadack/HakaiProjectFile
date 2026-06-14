using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class UIMove : MonoBehaviour
{
    bool isMoving = false;
    Vector2 targetPosition;
    Vector2 startPosition;
    float moveTime;
    float nowMoveTime;
    float alpha;

    void Start()
    {

    }

    // UIを移動させる汎用スクリプト
    // 2点を指定して、その間を指定した時間で移動させる


    
    void Update()
    {

        if (isMoving)
        {
            nowMoveTime += Time.unscaledDeltaTime;
            float t = nowMoveTime / moveTime;
            GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            if (t >= 1f)
            {
                isMoving = false;
            }

            alpha = nowMoveTime / moveTime;
            this.alpha = Mathf.Clamp01(alpha);
        }
    }

    // UIを移動させる
    public void StartMove(Vector2 newStartPosition, Vector2 newTargetPosition, float time)
    {
        targetPosition = newTargetPosition;
        startPosition = newStartPosition;
        moveTime = time;
        isMoving = true;
        nowMoveTime = 0f;
        alpha = 0f;
        GetComponent<RectTransform>().anchoredPosition = startPosition;
    }
}