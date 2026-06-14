using UnityEngine;
using UnityEngine.UIElements;

public class ExpOrb : MonoBehaviour
{

    [SerializeField]float moveSpeed; // 移動速度
    [SerializeField]float moveDecreaseSpeed; // 移動速度の減少量
    [SerializeField]float moveAngle;
    [SerializeField]float rotateAngle;
    [SerializeField]float life;

    [SerializeField]float PlayerGetMoveSpeed; // プレイヤーに向かって移動するときの速度

    bool isPlayerGet = false;

    GameObject PlayerObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotateAngle = Random.Range(0f, 360f)- 180f;
    }



    // Update is called once per frame
    void Update()
    {
        // 回転の処理
        transform.Rotate(0, 0, rotateAngle * Time.deltaTime);
        rotateAngle *= 0.98f;


        if (!isPlayerGet)
        {
            // プレイヤーがまだ取得していない場合の移動と寿命の管理
            isPlayerGet = PlayerObject.GetComponent<Player>().CanKeepExp(transform.position);
            DrawDestroyTime();

            transform.Translate(new Vector3(Mathf.Cos(moveAngle * Mathf.Deg2Rad), Mathf.Sin(moveAngle * Mathf.Deg2Rad), 0) * moveSpeed * Time.deltaTime);
            moveSpeed -= moveDecreaseSpeed * Time.deltaTime;

            if (moveSpeed < 0f)
            {
                moveSpeed = 0f;
            }

            // 寿命の管理
            life -= Time.deltaTime;
            if (life <= 0f)
            {
                Destroy(gameObject);
            }
        }else{
            moveToPlayer();
        }
    }
    
    // オブジェクトの寿命が短くなったときに点滅させる処理
    void DrawDestroyTime()
    {
        if (life <= 3f)
        {
            this.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, Mathf.Cos((life-3f)*20f)*0.4f + 0.6f);
        }
    }
    
    // プレイヤーがオブジェクトを取得したときにプレイヤーに向かって移動する処理
    void moveToPlayer()
    {
        if (PlayerObject != null)
        {
            Vector3 direction = PlayerObject.transform.position - transform.position;
            float distance = direction.magnitude;


            if (distance > 24f)
            {
                // プレイヤーに向かって移動
                direction.Normalize();
                transform.position += direction * PlayerGetMoveSpeed * Time.deltaTime;
            }
            else
            {
                // プレイヤーに到達したときの処理
                PlayerObject.GetComponent<Player>().GetExp(1);
                Destroy(gameObject);
            }
        }
    }



    // 設定関数
    
    public void setAngle(Vector3 targetPosition)
    {

        Vector3 direction = targetPosition - transform.position;
        moveAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    
    }

    public void setPlayerObject(GameObject playerObject)
    {
        PlayerObject = playerObject;
    }
}
