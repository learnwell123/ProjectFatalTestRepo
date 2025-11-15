using UnityEngine;

public class BoomerangDamage : MonoBehaviour
{
    [Header("伤害设置")]
    public int damage = 10;
    public string enemyTag = "Enemy";

    void OnTriggerEnter(Collider other)
    {
        // 检测是否击中敌人
        if (other.CompareTag(enemyTag))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log($"回旋镖击中敌人，造成 {damage} 点伤害");
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 如果使用碰撞检测
        if (collision.gameObject.CompareTag(enemyTag))
        {
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log($"回旋镖击中敌人，造成 {damage} 点伤害");
            }
        }
    }
}