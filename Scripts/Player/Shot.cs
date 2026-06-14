using Unity.Mathematics;
using UnityEngine;

public class Shot : MonoBehaviour
{

    [SerializeField] GameObject MeshParentObject;
    [SerializeField] GameObject [] FinalBombEffectPrefab;
    [SerializeField] float [] effectSizeRate = {3f, 3.5f}; // エフェクトのサイズ倍率

    [SerializeField] GameObject DropDamageItemParent;


    float speed = 130f; // 弾の移動速度
    float moveAngle = 50.0f;

    float attackRate = 1.0f;



    float[] finalBombScale = new float[] { 1.1f, 1.7f, 2.5f, 3.5f };
    int[] finalBombDamage = new int[] { 500, 30, 20, 15 };



    float lifeLimit = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    
    public void SetThisShot(GameObject newMeshParentObject, float newAngle, float shotSpeed, float attackRate)
    {
        this.attackRate = attackRate;
        MeshParentObject = newMeshParentObject;
        moveAngle = newAngle;
        speed = shotSpeed;
        
    }

    public void SetDropDamageItemParent(GameObject newParent)
    {
        DropDamageItemParent = newParent;
    }




    // Update is called once per frame
    void Update()
    {
        // 弾の移動
        float radian = moveAngle * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0);
        transform.Translate(direction * speed * Time.deltaTime);
        DamageItemCheck();

        // 寿命
        lifeLimit -= Time.deltaTime;
        if (lifeLimit <= 0)
        {
            finalBombAttack();
        }

        // 壁との当たり判定
        if (MeshParentObject.GetComponent<MeshParent>().isHit(transform.position.x, transform.position.y, GetComponent<Transform>().localScale.x / 2))
        {
            finalBombAttack();
        }

    }

    // ボム等オブジェクトの当たり判定
    void DamageItemCheck(){

        for (int i = 0; i < DropDamageItemParent.transform.childCount; i++)
        {
            GameObject child = DropDamageItemParent.transform.GetChild(i).gameObject;
            if (Vector3.Distance(this.transform.position, child.transform.position) <= (child.transform.localScale.x))
            {
                Debug.Log("Shot: DamageItemCheck: " + child.name + "を取得");
                finalBombAttack();
                return;
            }
        }
    }
    
    // 爆発して自身は消える
    void finalBombAttack()
    {
        float[] newRadius = (float[])finalBombScale.Clone();


        for (int j = 0; j < newRadius.Length; j++)
        {
            newRadius[j] *= GetComponent<Transform>().localScale.x;
        }

        // 爆破攻撃
        MeshParentObject.GetComponent<MeshParent>().BombAttack(transform.position, newRadius, finalBombDamage, attackRate, moveAngle, this.gameObject);

        // 爆破エフェクトを生成
        for (int i = 0; i < FinalBombEffectPrefab.Length; i++)
        {
            GameObject effect = Instantiate(FinalBombEffectPrefab[i], transform.position, Quaternion.identity);

            float effectScale = GetComponent<Transform>().localScale.x *  effectSizeRate[i];
            effect.transform.localScale = new Vector3(effectScale, effectScale, effectScale);
        }



        Destroy(gameObject); // 弾を削除
    }
}
