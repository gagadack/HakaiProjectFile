using Unity.VisualScripting;
using UnityEngine;

public abstract class DropDamageItem : MonoBehaviour
{
    [SerializeField] protected int HP;
    [SerializeField] protected float finalDamageAngle;
    [SerializeField] protected float moveSpeed; // 移動速度
    [SerializeField] protected float moveDecreaseSpeed;
    [SerializeField] float moveAngle;
    [SerializeField] float life;

    public bool isFire = false;

    protected GameObject meshParentObject;
    [SerializeField] float [] bombScale = new float[] { 1.0f, 1.5f, 2.0f, 3.0f }; // 爆破の半径
    [SerializeField] int[] bombDamage = new int[] { 500, 30, 20, 15 }; // 爆破のダメージ

    [SerializeField] GameObject[] FinalBombEffectPrefab;
    [SerializeField] GameObject BombWhiteObject;

    protected GameObject SEManagerObject;

    float noDamageTime = 0.2f;

    float whiteTime = 0.2f;
    float nowLeftWhiteTime = 0f;
    protected GameObject GameStopManagerObject;








    // ダメージを受ける処理
    public void takeDamage(int damage, float angle)
    {
        // 無敵時間中やHPが0以下のときはダメージを受けない
        if (noDamageTime > 0f || HP <= 0)
        {
            return;
        }


        HP -= damage;
        finalDamageAngle = angle;

        nowLeftWhiteTime = whiteTime;

        // HPが0以下になったときの処理
        if (HP <= 0 && !isFire)
        {
            isFire = true;
            FireThisObject();
        }

        SEManagerObject.GetComponent<SEManager>().PlayBreakSE(6, 1); // ダメージの効果音を再生

    }


    // アイテムの移動と寿命の管理
    protected void UpdateMove()
    {
        nowLeftWhiteTime -= Time.deltaTime;

        // ダメージを受けたときに白くなるエフェクトの処理
        if (nowLeftWhiteTime > 0f)
        {
            BombWhiteObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, nowLeftWhiteTime / whiteTime);
        }



        // 無敵時間の管理とアイテムの移動
        noDamageTime -= Time.deltaTime;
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

        if (life <= 3f)
        {
            this.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, Mathf.Cos((life-3f)*20f)*0.4f + 0.6f);
        }
       
    }

    // 地震が爆発したときの攻撃処理
    protected void BombAttack(float ScalreRate, float attackRate, float effectRate)
    {
        float[] newRadius = new float[bombScale.Length];
        bombScale.CopyTo(newRadius, 0);
        SEManagerObject.GetComponent<SEManager>().PlayBreakSE(4, 1); // 爆破の効果音を再生

        // 爆破の半径を自身の拡大率に応じて変更
        for (int i = 0; i < newRadius.Length; i++)
        {
            newRadius[i] *= ScalreRate;
        }
        

        // 爆破攻撃
        meshParentObject.GetComponent<MeshParent>().BombAttack(transform.position, newRadius, bombDamage, attackRate, moveAngle, this.gameObject);

        // 爆破エフェクトを生成
        for (int i = 0; i < FinalBombEffectPrefab.Length; i++)
        {
            GameObject effect = Instantiate(FinalBombEffectPrefab[i], transform.position, Quaternion.identity);

            float effectScale = GetComponent<Transform>().localScale.x * bombScale[i] * effectRate;
            effect.transform.localScale = new Vector3(effectScale, effectScale, effectScale);
        }
        

    }




    protected abstract void FireThisObject();

    // アイテムの生成と初期設定
    public void generate(int hp)
    {
        HP = hp;
    }

    public void setMeshParentObject(GameObject meshParent)
    {
        meshParentObject = meshParent;
    }
    
    public void setAngle(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        moveAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

    }

    public void setGameStopManagerObject(GameObject gameStopManagerObject)
    {
        GameStopManagerObject = gameStopManagerObject;
    }

    public void setSEManagerObject(GameObject seManagerObject)
    {
        SEManagerObject = seManagerObject;
    }


}
