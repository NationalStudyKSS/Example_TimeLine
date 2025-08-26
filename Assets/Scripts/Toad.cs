using UnityEngine;

public class Toad : EnemyBase
{
    public override void Attack()
    {
        Debug.Log($"{gameObject.name}가 긴 혀로 공격!");
    }

    public override void Move()
    {
        Debug.Log($"{gameObject.name}가 폴짝폴짝 이동!");
        base.Move();
        transform.Translate(Vector3.up * Mathf.Sin(Time.time * 5f) * 0.1f);
    }
}
