using UnityEngine;

public class BasicBomb : DropDamageItem
{


    void Update()
    {
        UpdateMove();
    }

    void Start()
    {
        HP = 1000;
    }



    protected override void FireThisObject()
    {
        BombAttack(30f, 2f, 2f);
        Destroy(gameObject);
    }
}