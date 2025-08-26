using UnityEngine;

public class Zombie : EnemyBase
{
    public override void Attack()
    {
        Debug.Log($"{gameObject.name}의 물어뜯기 공격!");
    }
}
