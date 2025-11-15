using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ReadingController : MonoBehaviour
{
    [Header("Display Settings")]
    public Image displayImage; // Inspector拖入要显示的图片
    public TMP_Text displayText; // Inspector拖入要显示的文本
    [TextArea]
    public string textToShow; // 当前对象的文本内容
    public Sprite imageToShow; // 当前对象的图片资源
    public AudioClip flipSound; // Inspector拖入翻书音效
    [Range(0f, 1f)]
    public float flipVolume = 1f; // Inspector可调节音量

    [Header("Raycast Settings")]
    public float rayDistance = 2f;
    public LayerMask interactableLayer;

    private AudioSource audioSource;
    private Camera playerCamera;
    private static bool isShowing = false; // 改为静态变量，确保所有实例共享状态
    private static ReadingController currentReading; // 跟踪当前显示的对象

    void Start()
    {
        playerCamera = Camera.main;

        // 初始化音频组件
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // 确保UI初始状态正确
        if (displayImage != null)
        {
            displayImage.gameObject.SetActive(false);
            displayImage.preserveAspect = true;
        }
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false);
            displayText.characterSpacing = 8;
        }
    }

    void Update()
    {
        // 确保相机引用有效
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            if (playerCamera == null)
            {
                Debug.LogWarning("Camera still missing. Skipping update.");
                return;
            }
        }

        RaycastHit hit;
        Vector3 rayStart = playerCamera.transform.position;
        Vector3 rayDirection = playerCamera.transform.forward;

        // 添加安全检查
        if (rayStart == null || rayDirection == null)
        {
            Debug.LogWarning("Camera transform is null. Skipping raycast.");
            return;
        }


        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, rayDistance, interactableLayer))
        {
            // 确保射线击中当前对象
            if (hit.collider.gameObject == this.gameObject)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    ToggleReadingDisplay();
                }
            }
            else if (isShowing)
            {
                // 如果正在显示内容但看向其他物体，关闭显示
                HideReadingDisplay();
            }
        }
        else if (isShowing)
        {
            // 如果看向空白区域且正在显示内容，关闭显示
            HideReadingDisplay();
        }
    }

    private void ToggleReadingDisplay()
    {
        if (currentReading == this && isShowing)
        {
            // 如果当前显示的是本对象，则关闭
            HideReadingDisplay();
        }
        else
        {
            // 否则显示本对象内容
            ShowReadingDisplay();
        }
    }

    private void ShowReadingDisplay()
    {
        // 关闭之前显示的内容
        if (currentReading != null && currentReading != this)
        {
            currentReading.HideReadingDisplay();
        }

        // 设置当前对象为活动阅读对象
        currentReading = this;
        isShowing = true;

        // 更新UI内容
        if (displayImage != null)
        {
            displayImage.sprite = imageToShow;
            displayImage.gameObject.SetActive(true);
        }

        if (displayText != null)
        {
            displayText.text = textToShow;
            displayText.gameObject.SetActive(true);
        }

        // 播放音效
        if (flipSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(flipSound, flipVolume);
        }
    }

    private void HideReadingDisplay()
    {
        // 只关闭当前对象的内容
        if (currentReading == this)
        {
            isShowing = false;
            currentReading = null;

            if (displayImage != null)
                displayImage.gameObject.SetActive(false);

            if (displayText != null)
                displayText.gameObject.SetActive(false);
        }
    }
}
