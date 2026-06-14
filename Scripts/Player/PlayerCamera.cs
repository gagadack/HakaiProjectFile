using UnityEngine;

public class PlayerCamera : MonoBehaviour
{

    [SerializeField] GameObject player; // プレイヤーのTransformを参照
    [SerializeField] GameObject GameManagerObject; // プレイヤーのTransformを参照

    [SerializeField] float followSpeed; // カメラの追従速度
    [SerializeField] GameObject UIManager; // カメラのY軸オフセット

    Vector3 targetPosition;

    [SerializeField]float xLimitOffset;
    [SerializeField] float yLimitMin;
    [SerializeField] float yLimitMax;

    [SerializeField] float shakeMagnitude;
    float nowShakeTime = 0f;

    float xShake, yShake;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        transform.position -= new Vector3(xShake, yShake, 0f);
        xShake = 0;
        yShake = 0;
        
        targetPosition = player.transform.position;


        // カメラの位置をプレイヤーの位置に合わせる
        if (targetPosition.x > GameManagerObject.GetComponent<GameManager>().getLimitXmax() - xLimitOffset)
        {
            targetPosition.x = GameManagerObject.GetComponent<GameManager>().getLimitXmax() - xLimitOffset;
        }

        // カメラのY軸位置を制限
        if (targetPosition.y < yLimitMin)
        {
            targetPosition.y = yLimitMin;
        }
        else if (targetPosition.y > yLimitMax)
        {
            targetPosition.y = yLimitMax;
        }

        // カメラの位置を滑らかに移動させる
        Vector3 newPosition = Vector3.Lerp(
            this.transform.position,
            new Vector3(targetPosition.x, targetPosition.y, this.transform.position.z),
            followSpeed * Time.deltaTime
        );


        
        if (nowShakeTime > 0f)
        {
            // カメラ振動中ランダムに揺らす
            xShake = Random.Range(-1f, 1f) * shakeMagnitude;
            yShake = Random.Range(-1f, 1f) * shakeMagnitude;
            newPosition += new Vector3(xShake, yShake, 0f);
            UIManager.GetComponent<UIManager>().SetBreakRateShakeOffset(new Vector2(xShake, yShake));
        }
        else
        {
            // カメラ振動してないときは揺れオフにする
            UIManager.GetComponent<UIManager>().SetBreakRateShakeOffset(Vector2.zero);
        }
        nowShakeTime -= Time.unscaledDeltaTime;

        transform.position = newPosition;
    }



    public void setShakeCamera(float shakeTime)
    {
        nowShakeTime = shakeTime;
    }
}
