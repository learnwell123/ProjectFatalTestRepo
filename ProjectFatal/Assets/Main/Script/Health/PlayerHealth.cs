using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("生命值设置")]
    public int maxHealth = 100;
    public int currentHealth;
    public float invincibleTime = 1f; // 受伤后的无敌时间

    [Header("事件")]
    public UnityEvent OnDamageTaken;
    public UnityEvent OnDeath;
    public UnityEvent<int> OnHealthChanged;

    // 私有变量
    private bool isInvincible = false;
    private float invincibleTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        // 处理无敌时间
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0f)
            {
                isInvincible = false;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || currentHealth <= 0) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        OnHealthChanged?.Invoke(currentHealth);
        OnDamageTaken?.Invoke();

        Debug.LogError($"玩家受到伤害: {damage}, 当前生命值: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // 进入无敌状态
            isInvincible = true;
            invincibleTimer = invincibleTime;
        }
    }

    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        OnHealthChanged?.Invoke(currentHealth);
        Debug.Log($"玩家恢复生命: {healAmount}, 当前生命值: {currentHealth}");
    }

    void Die()
    {
        Debug.Log("玩家死亡");
        OnDeath?.Invoke();

        // 这里可以添加死亡逻辑，比如禁用控制、播放动画等
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
        {
            movement.enabled = false;
        }

        // 示例：3秒后重新加载场景
        Invoke("ReloadScene", 3f);
    }

    void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }
}
