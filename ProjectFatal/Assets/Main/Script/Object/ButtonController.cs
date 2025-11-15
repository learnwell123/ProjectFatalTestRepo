using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class ButtonController : MonoBehaviour
{
    [Header("按钮设置")]
    public float interactionDistance = 3f; // 互动距离

    [Header("事件设置")]
    public UnityEvent onButtonPressed; // 按钮按下时触发的事件

    [Header("视觉效果")]
    public Material normalMaterial; // 正常状态材质
    public Material highlightedMaterial; // 高亮状态材质
    public GameObject buttonLight; // 按钮灯光效果

    [Header("声音效果")]
    public AudioClip pressSound;
    public AudioClip releaseSound;

    // 私有变量
    private Renderer buttonRenderer;
    private AudioSource audioSource;
    private bool isPlayerInRange = false;
    private bool isPressed = false;

    // 玩家引用
    private Transform player;
    private PlayerMovement playerMovement;

    void Start()
    {
        // 获取组件
        buttonRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();

        // 查找玩家
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            playerMovement = player.GetComponent<PlayerMovement>();
        }

        // 设置初始状态
        SetButtonState(false);
    }

    void Update()
    {
        if (player == null) return;

        // 检查玩家是否在互动范围内
        float distance = Vector3.Distance(transform.position, player.position);
        bool wasInRange = isPlayerInRange;
        isPlayerInRange = distance <= interactionDistance;

        // 检测互动输入
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F))
        {
            InteractWithButton();
        }
    }

    void SetButtonState(bool highlighted)
    {
        // 更新材质
        if (buttonRenderer != null && normalMaterial != null && highlightedMaterial != null)
        {
            buttonRenderer.material = highlighted ? highlightedMaterial : normalMaterial;
        }

        // 更新灯光效果
        if (buttonLight != null)
        {
            buttonLight.SetActive(highlighted);
        }

        // 显示/隐藏互动提示
        ShowInteractionPrompt(highlighted);
    }

    void ShowInteractionPrompt(bool show)
    {
        // 这里可以添加UI提示，比如显示"按F互动"
        // 示例：UIManager.Instance.ShowInteractionPrompt(show, "按 F 互动");
        Debug.Log(show ? "按 F 与按钮互动" : "离开互动范围");
    }

    public void InteractWithButton()
    {
        PressButton();
    }

    void PressButton()
    {
        // 播放按下声音
        if (audioSource != null && pressSound != null)
        {
            audioSource.PlayOneShot(pressSound);
        }

        // 触发按下事件
        onButtonPressed?.Invoke();

        // 按钮按下动画效果
        StartCoroutine(ButtonPressAnimation());

        Debug.Log("按钮被按下");
    }


    IEnumerator ButtonPressAnimation()
    {
        // 按钮按下动画
        Vector3 originalPosition = transform.position;
        Vector3 pressedPosition = originalPosition - transform.up * 0.1f;

        // 按下
        float pressDuration = 0.1f;
        float elapsedTime = 0f;

        while (elapsedTime < pressDuration)
        {
            transform.position = Vector3.Lerp(originalPosition, pressedPosition, elapsedTime / pressDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = pressedPosition;

        // 保持按下状态一段时间
        yield return new WaitForSeconds(0.5f);

        // 弹起
        elapsedTime = 0f;
        while (elapsedTime < pressDuration)
        {
            transform.position = Vector3.Lerp(pressedPosition, originalPosition, elapsedTime / pressDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;
        isPressed = false;
    }

    // 公共方法，可供其他脚本调用
    public void ToggleButton()
    {
        InteractWithButton();
    }

    public void ForcePress()
    {
        if (!isPressed)
        {
            PressButton();
        }
    }


    // 在Unity编辑器中可视化互动范围
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}