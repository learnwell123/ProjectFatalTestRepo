using UnityEngine;
using UnityEngine.UI;

public class SimpleHealthBar : MonoBehaviour
{
    [Header("血条设置")]
    public Image healthBarImage;          // 血条Image组件
    public PlayerHealth playerHealth;      // 玩家生命值脚本

    void Start()
    {
        // 自动获取组件（如果未手动分配）
        if (healthBarImage == null)
        {
            healthBarImage = GetComponent<Image>();
        }

        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }

        // 订阅血量变化事件
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(UpdateHealthBar);
            // 初始化血条
            UpdateHealthBar(playerHealth.currentHealth);
        }
    }

    void UpdateHealthBar(int currentHealth)
    {
        if (playerHealth == null || healthBarImage == null) return;

        // 计算血量百分比 (0到1之间)
        float healthPercentage = (float)currentHealth / playerHealth.maxHealth;

        // 更新血条的填充量
        healthBarImage.fillAmount = healthPercentage;

        // 可选：根据血量改变颜色
        UpdateHealthBarColor(healthPercentage);
    }

    void UpdateHealthBarColor(float healthPercentage)
    {
        // 血量高于60%：绿色
        if (healthPercentage > 0.6f)
        {
            healthBarImage.color = Color.green;
        }
        // 血量在30%-60%：黄色
        else if (healthPercentage > 0.3f)
        {
            healthBarImage.color = Color.yellow;
        }
        // 血量低于30%：红色
        else
        {
            healthBarImage.color = Color.red;
        }
    }

    void OnDestroy()
    {
        // 取消事件订阅
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(UpdateHealthBar);
        }
    }
}