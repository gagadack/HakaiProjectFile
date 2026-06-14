using UnityEngine;
public class MoveBomb : DropDamageItem
{

    [SerializeField] AudioSource MoveBombShotSE;

    [SerializeField]float afterMoveSpeed;    
    [SerializeField]float moveLife;
    bool isMoving = false;


    // 攻撃すると吹っ飛んでいき、そのまま壁に当たると爆破する爆弾(青い爆弾)

    void Update()
    {
        if (!isMoving)
        {
            UpdateMove();
        }
        else
        {
            // 移動する処理

            float radian = finalDamageAngle * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0);
            transform.Translate(direction * afterMoveSpeed * Time.deltaTime);

            // 壁に当たったときに爆破する処理
            if(meshParentObject.GetComponent<MeshParent>().isHit(transform.position.x, transform.position.y, GetComponent<Transform>().localScale.x / 2))
            {
                FinalBomb();
            }


            // 移動の寿命の管理
            moveLife -= Time.deltaTime;
            if (moveLife <= 0f)
            {
                FinalBomb();
            }
        }
    }

    void Start()
    {
        moveSpeed = 200f; // 移動速度
        moveDecreaseSpeed = 380f;
    }

    // 攻撃を受けたときに吹っ飛び移動開始
    protected override void FireThisObject()
    {
        isMoving = true;
        SEManagerObject.GetComponent<SEManager>().PlayBreakSE(5, 1); // 爆破の効果音を再生
        GameStopManagerObject.GetComponent<GameStopManager>().HitStopSet(0.3f, 0.2f); // ゲームを一時停止
    }

    // 爆破の処理
    void FinalBomb()
    {
        BombAttack(40f, 2f, 3f);
        Destroy(gameObject);
    }
}