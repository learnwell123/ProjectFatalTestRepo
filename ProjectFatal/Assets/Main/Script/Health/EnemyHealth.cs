using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("生命值设置")]
    public int maxHealth = 50;
    public int currentHealth;
    public float destroyDelay = 2f; // 死亡后延迟销毁时间

    [Header("视觉效果")]
    public GameObject deathEffect; // 死亡特效
    public Material damageMaterial; // 受伤材质
    public float flashDuration = 0.1f; // 受伤闪烁时间

    // 组件引用
    private Renderer enemyRenderer;
    private Material originalMaterial;
    private EnemyAI enemyAI; // 引用敌人的AI脚本

    void Start()
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponentInChildren<Renderer>();

        // 保存原始材质
        if (enemyRenderer != null)
        {
            originalMaterial = enemyRenderer.material;
        }

        // 获取敌人的AI脚本
        enemyAI = GetComponent<EnemyAI>();
    }

    void OnTriggerEnter(Collider other)
    {
        // 检测是否被回旋镖击中
        if (other.CompareTag("Boomerang"))
        {
            TakeDamage(10); // 默认伤害值，可以根据需要调整
            Debug.Log($"敌人被回旋镖击中，当前生命值: {currentHealth}");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 如果回旋镖使用碰撞体而不是触发器
        if (collision.gameObject.CompareTag("Boomerang"))
        {
            TakeDamage(10);
            Debug.Log($"敌人被回旋镖击中，当前生命值: {currentHealth}");
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // 如果已经死亡，不再处理伤害

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // 显示受伤效果
        StartCoroutine(DamageFlash());

        // 检查是否死亡
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator DamageFlash()
    {
        if (enemyRenderer != null && damageMaterial != null)
        {
            // 切换到受伤材质
            enemyRenderer.material = damageMaterial;

            // 等待一段时间
            yield return new WaitForSeconds(flashDuration);

            // 恢复原始材质（如果敌人还活着）
            if (currentHealth > 0 && originalMaterial != null)
            {
                enemyRenderer.material = originalMaterial;
            }
        }
    }

    void Die()
    {
        Debug.Log("敌人死亡");

        // 禁用敌人的AI脚本
        if (enemyAI != null)
        {
            enemyAI.enabled = false;
        }

        // 禁用碰撞体，防止继续被击中
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        // 播放死亡特效
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, transform.rotation);
        }

        // 开始死亡处理协程
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        // 可选：播放死亡动画或声音
        // 这里可以添加死亡动画播放逻辑

        // 等待一段时间后销毁物体
        yield return new WaitForSeconds(destroyDelay);

        // 销毁敌人物体
        Destroy(gameObject);
    }

    // 可视化调试（在Scene视图中显示生命值）
    void OnDrawGizmosSelected()
    {
        // 在敌人头顶显示生命值条
        Vector3 position = transform.position + Vector3.up * 2f;
        float healthPercent = (float)currentHealth / maxHealth;

        // 生命值条背景（红色）
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(position + Vector3.forward * 0.5f, new Vector3(1f, 0.1f, 0.1f));

        // 当前生命值（绿色）
        Gizmos.color = Color.green;
        Gizmos.DrawCube(position + Vector3.forward * (0.5f - (1f - healthPercent) * 0.5f),
                        new Vector3(healthPercent, 0.08f, 0.08f));
    }
}