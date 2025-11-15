using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PressurePlate : MonoBehaviour
{
    [Header("压力板设置")]
    public float pressureRadius = 1.5f; // 压力检测半径
    public float requiredMass = 1.0f; // 所需最小质量
    public LayerMask pressureLayerMask = 1; // 可产生压力的层级
    public bool requireContinuousPressure = true; // 是否需要持续压力

    [Header("激活条件")]
    public bool activateWithPlayer = true; // 玩家可以激活
    public bool activateWithObjects = true; // 物体可以激活
    public string[] pressureObjectTags = { "PressureObject", "Box", "Crate" }; // 可激活的物体标签

    [Header("事件设置")]
    public UnityEvent onPressureApplied;    // 压力施加时触发
    public UnityEvent onPressureReleased;   // 压力释放时触发
    public UnityEvent<float> onPressureChanged; // 压力变化时触发（参数为当前总质量）

    [Header("视觉效果")]
    public Material normalMaterial;
    public Material activeMaterial;
    public GameObject pressureIndicator;
    public float maxDepression = 0.1f; // 最大下陷距离

    [Header("声音效果")]
    public AudioClip pressureOnSound;
    public AudioClip pressureOffSound;

    // 私有变量
    private Renderer plateRenderer;
    private AudioSource audioSource;
    private Vector3 originalPosition;
    private bool isActive = false;
    private float currentTotalMass = 0f;
    private int currentObjectCount = 0;

    // 压力检测
    private Collider[] pressureColliders = new Collider[20];
    private HashSet<GameObject> currentPressureObjects = new HashSet<GameObject>();

    void Start()
    {
        // 获取组件
        plateRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        originalPosition = transform.position;

        // 设置初始材质
        if (plateRenderer != null && normalMaterial != null)
        {
            plateRenderer.material = normalMaterial;
        }

        Debug.Log("压力板初始化完成");
    }

    void Update()
    {
        // 先更新原始位置参考点
        UpdateOriginalPosition();

        CheckPressure();
        UpdateVisualFeedback();
    }

    void CheckPressure()
    {
        // 检测压力区域内的物体
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            pressureRadius,
            pressureColliders,
            pressureLayerMask
        );

        float newTotalMass = 0f;
        int newObjectCount = 0;
        HashSet<GameObject> currentObjects = new HashSet<GameObject>();

        // 计算当前压力
        for (int i = 0; i < hitCount; i++)
        {
            Collider collider = pressureColliders[i];
            if (collider != null && collider.gameObject != this.gameObject)
            {
                GameObject obj = collider.gameObject;

                if (IsValidPressureObject(obj))
                {
                    float mass = GetObjectMass(obj);
                    newTotalMass += mass;
                    newObjectCount++;
                    currentObjects.Add(obj);
                }
            }
        }

        // 检查压力状态变化
        bool wasActive = isActive;
        isActive = newTotalMass >= requiredMass;

        // 处理状态变化
        if (isActive != wasActive)
        {
            if (isActive)
            {
                OnPressureApplied(newTotalMass);
            }
            else
            {
                OnPressureReleased();
            }
        }

        // 更新当前数据
        currentTotalMass = newTotalMass;
        currentObjectCount = newObjectCount;
        currentPressureObjects = currentObjects;

        // 触发压力变化事件
        if (newTotalMass > 0)
        {
            onPressureChanged?.Invoke(newTotalMass);
        }
    }

    bool IsValidPressureObject(GameObject obj)
    {
        // 检查玩家
        if (activateWithPlayer && obj.CompareTag("Player"))
        {
            return true;
        }

        // 检查可激活的物体标签
        if (activateWithObjects)
        {
            foreach (string tag in pressureObjectTags)
            {
                if (obj.CompareTag(tag))
                {
                    return true;
                }
            }
        }

        return false;
    }

    float GetObjectMass(GameObject obj)
    {
        // 获取物体质量
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            return rb.mass;
        }

        // 默认质量
        if (obj.CompareTag("Player")) return 1.0f; // 玩家质量
        return 0.5f; // 其他物体默认质量
    }

    void OnPressureApplied(float mass)
    {
        Debug.Log($"压力板激活，总质量: {mass}kg");

        // 播放声音
        if (audioSource != null && pressureOnSound != null)
        {
            audioSource.PlayOneShot(pressureOnSound);
        }

        // 触发事件
        onPressureApplied?.Invoke();

        // 更新材质
        if (plateRenderer != null && activeMaterial != null)
        {
            plateRenderer.material = activeMaterial;
        }
    }

    void OnPressureReleased()
    {
        Debug.Log("压力板释放");

        // 播放声音
        if (audioSource != null && pressureOffSound != null)
        {
            audioSource.PlayOneShot(pressureOffSound);
        }

        // 触发事件
        onPressureReleased?.Invoke();

        // 恢复材质
        if (plateRenderer != null && normalMaterial != null)
        {
            plateRenderer.material = normalMaterial;
        }
    }

    void UpdateOriginalPosition()
    {
        // 如果压力板本身在移动，需要动态更新参考位置
        // 这里可以根据实际移动方式调整
        if (transform.parent != null)
        {
            // 如果是子物体，以父物体为参考
            originalPosition = transform.parent.position;
        }
        // 或者使用其他逻辑来更新参考位置
    }

    void UpdateVisualFeedback()
    {
        float depressionAmount = Mathf.Clamp01(currentTotalMass / requiredMass) * maxDepression;

        // 使用局部位置而不是世界位置，避免与移动脚本冲突
        Vector3 localDepressedPos = Vector3.down * depressionAmount;
        Vector3 newLocalPosition = Vector3.Lerp(transform.localPosition, localDepressedPos, Time.deltaTime * 5f);

        transform.localPosition = newLocalPosition;

        // 更新指示灯
        if (pressureIndicator != null)
        {
            pressureIndicator.SetActive(isActive);

            // 根据压力强度改变颜色
            Renderer indicatorRenderer = pressureIndicator.GetComponent<Renderer>();
            if (indicatorRenderer != null)
            {
                float pressureIntensity = Mathf.Clamp01(currentTotalMass / requiredMass);
                Color indicatorColor = Color.Lerp(Color.red, Color.green, pressureIntensity);
                indicatorRenderer.material.color = indicatorColor;
            }
        }
    }

    // 公共方法
    public bool IsActive()
    {
        return isActive;
    }

    public float GetCurrentMass()
    {
        return currentTotalMass;
    }

    public int GetObjectCount()
    {
        return currentObjectCount;
    }

    public void AddManualPressure(float mass)
    {
        // 手动添加压力（用于脚本控制）
        currentTotalMass += mass;
        if (!isActive && currentTotalMass >= requiredMass)
        {
            OnPressureApplied(currentTotalMass);
            isActive = true;
        }
    }

    public void RemoveManualPressure(float mass)
    {
        // 手动移除压力
        currentTotalMass = Mathf.Max(0, currentTotalMass - mass);
        if (isActive && currentTotalMass < requiredMass)
        {
            OnPressureReleased();
            isActive = false;
        }
    }

    // 调试信息
    /*void OnGUI()
    {
        if (Debug.isDebugBuild)
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 100));
            GUILayout.Label($"压力板状态: {(isActive ? "激活" : "未激活")}");
            GUILayout.Label($"当前质量: {currentTotalMass:F1} / {requiredMass:F1} kg");
            GUILayout.Label($"物体数量: {currentObjectCount}");
            GUILayout.EndArea();
        }
    }
    */

    // 可视化调试
    void OnDrawGizmosSelected()
    {
        // 压力检测范围
        Gizmos.color = isActive ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pressureRadius);

        // 下陷效果预览
        Gizmos.color = Color.blue;
        Vector3 depressedPos = transform.position - transform.up * maxDepression;
        Gizmos.DrawLine(transform.position, depressedPos);
        Gizmos.DrawWireCube(depressedPos, transform.lossyScale * 0.9f);
    }

    void OnCollisionEnter(Collision collision)
    {
        // 可选：处理碰撞事件作为额外检测
        if (IsValidPressureObject(collision.gameObject))
        {
            Debug.Log($"物体进入压力板: {collision.gameObject.name}");
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // 可选：处理离开碰撞事件
        if (IsValidPressureObject(collision.gameObject))
        {
            Debug.Log($"物体离开压力板: {collision.gameObject.name}");
        }
    }
}