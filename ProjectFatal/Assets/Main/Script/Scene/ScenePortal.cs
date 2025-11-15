using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [Header("传送设置")]
    public string targetSceneName; // 目标场景名称
    public Vector3 spawnPosition = Vector3.zero; // 在目标场景的出生点
    public bool requireKeyPress = false; // 是否需要按键触发
    public KeyCode activationKey = KeyCode.E; // 触发按键
    public string playerTag = "Player"; // 玩家标签

    [Header("视觉效果")]
    public ParticleSystem portalEffect; // 传送门特效
    public AudioClip portalSound; // 传送音效
    public float fadeDuration = 10f; // 淡入淡出时间

    [Header("提示设置")]
    public bool showPrompt = true; // 显示提示
    public string promptText = "按 E 进入下一关"; // 提示文字

    private bool playerInRange = false;
    private GameObject player;
    private SceneTransitionManager sceneManager;

    void Start()
    {
        // 查找场景管理器
        sceneManager = FindObjectOfType<SceneTransitionManager>();
        if (sceneManager == null)
        {
            Debug.LogError("未找到 SceneTransitionManager！请确保场景中有场景管理器。");
        }

        // 激活传送门特效
        if (portalEffect != null && !portalEffect.isPlaying)
        {
            portalEffect.Play();
        }
    }

    void Update()
    {
        if (playerInRange && player != null)
        {
            // 显示提示
            if (showPrompt)
            {
                ShowPrompt();
            }

            // 检测触发条件
            if (requireKeyPress)
            {
                if (Input.GetKeyDown(activationKey))
                {
                    TriggerPortal();
                }
            }
            else
            {
                // 自动触发（延迟一下避免立即触发）
                if (Time.time > 1f) // 游戏开始1秒后才允许自动触发
                {
                    TriggerPortal();
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;
            player = other.gameObject;
            Debug.Log("玩家进入传送区域");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            player = null;
            HidePrompt();
            Debug.Log("玩家离开传送区域");
        }
    }

    void TriggerPortal()
    {
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogError("目标场景名称未设置！");
            return;
        }

        if (sceneManager != null)
        {
            // 保存玩家数据
            SavePlayerData();

            // 通过场景管理器传送
            sceneManager.TransitionToScene(targetSceneName, spawnPosition, fadeDuration);
        }
        else
        {
            // 直接传送（备用方案）
            SceneManager.LoadScene(targetSceneName);
        }

        // 播放音效
        if (portalSound != null)
        {
            AudioSource.PlayClipAtPoint(portalSound, transform.position);
        }
    }

    void SavePlayerData()
    {
        // 保存玩家状态（如生命值、装备等）
        if (player != null)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                PlayerPrefs.SetInt("PlayerHealth", playerHealth.currentHealth);
            }

            // 保存位置（用于返回时）
            PlayerPrefs.SetString("LastPortalPosition", transform.position.ToString());
        }

        PlayerPrefs.Save();
    }

    void ShowPrompt()
    {
        // 这里可以显示UI提示
        // 例如：UIManager.Instance.ShowInteractionPrompt(promptText);
        Debug.Log(promptText);
    }

    void HidePrompt()
    {
        // 隐藏UI提示
        // 例如：UIManager.Instance.HideInteractionPrompt();
    }

    void OnDrawGizmos()
    {
        // 绘制传送区域
        Gizmos.color = Color.cyan;
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            if (collider is BoxCollider boxCollider)
            {
                Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
            }
            else if (collider is SphereCollider sphereCollider)
            {
                Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius);
            }
        }

        // 绘制传送方向
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2f);
    }
}