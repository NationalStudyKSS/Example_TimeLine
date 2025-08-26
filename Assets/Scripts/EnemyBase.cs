using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float _health = 100f;
    [SerializeField] protected float _speed = 2f;

    public virtual void Move()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    public virtual void TakeDamage(float damage)
    {
        _health -= damage;
        Debug.Log($"{gameObject.name}가 {damage}의 데미지를 입습니다. 남은 체력: {_health}");
        if (_health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name}가 죽었습니다.");
        Destroy(gameObject);
    }

    public abstract void Attack();
}
