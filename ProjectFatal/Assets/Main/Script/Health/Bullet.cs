using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("子弹设置")]
    public int damage = 10;
    public float speed = 10f;
    public float lifetime = 2f;
    public GameObject hitEffect;

    private Vector3 direction;
    private float timer;

    void Start()
    {
        timer = lifetime;
        // 自动销毁
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // 移动子弹
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // 手动计时销毁（备用）
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;
        // 让子弹朝向移动方向
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // 避免与敌人自身、其他子弹碰撞
        if (other.CompareTag("Enemy") || other.CompareTag("Bullet")) return;

        // 检查是否击中玩家
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"子弹击中玩家，造成伤害: {damage}");
            }
        }

        // 播放击中效果
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }

        // 销毁子弹
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        // 物理碰撞检测（备用）
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Bullet")) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }

        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}