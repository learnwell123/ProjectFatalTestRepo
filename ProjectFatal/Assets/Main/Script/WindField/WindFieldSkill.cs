using UnityEngine;

public class WindFieldSkill : MonoBehaviour
{
    [Header("风场设置")]
    public GameObject windFieldPrefab; // 风场预制体
    public float spawnDistance = 3f;   // 生成距离
    public float windFieldDuration = 3f; // 风场持续时间
    public float cooldown = 2f;        // 冷却时间
    public KeyCode skillKey = KeyCode.Mouse1; // 鼠标右键

    [Header("风力设置")]
    public float windForce = 10f;      // 风力大小
    public float reverseWindForce = 8f; // 逆风风力大小（通常可以稍小一些）
    public Vector3 windFieldSize = new Vector3(2f, 2f, 3f); // 风场范围

    private bool isOnCooldown = false;
    private float cooldownTimer = 0f;
    private GameObject currentWindField;

    void Update()
    {
        HandleCooldown();

        // 检测 Q+鼠标右键（顺风场）
        if (Input.GetKey(KeyCode.Q) && Input.GetKeyDown(skillKey) && !isOnCooldown)
        {
            CreateWindField(false); // false 表示顺风方向
            StartCooldown();
        }
        // 检测 E+鼠标右键（逆风场）
        else if (Input.GetKey(KeyCode.E) && Input.GetKeyDown(skillKey) && !isOnCooldown)
        {
            CreateWindField(true); // true 表示逆风方向
            StartCooldown();
        }
    }

    void HandleCooldown()
    {
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                isOnCooldown = false;
            }
        }
    }

    void StartCooldown()
    {
        isOnCooldown = true;
        cooldownTimer = cooldown;
    }

    void CreateWindField(bool isReverse)
    {
        // 计算生成位置（玩家前方）
        Vector3 spawnPosition = transform.position + transform.forward * spawnDistance;

        Quaternion spawnRotation = transform.rotation;

        // 如果是逆风场，旋转180度
        if (isReverse)
        {
            spawnRotation = transform.rotation * Quaternion.Euler(0, 180, 0);
        }

        if (windFieldPrefab != null)
        {
            // 使用预制体
            currentWindField = Instantiate(windFieldPrefab, spawnPosition, spawnRotation);
        }
        else
        {
            // 动态创建风场
            currentWindField = CreateDynamicWindField(spawnPosition, spawnRotation);
        }

        // 设置风场属性
        WindFieldController windController = currentWindField.GetComponent<WindFieldController>();
        if (windController != null)
        {
            float currentWindForce = isReverse ? reverseWindForce : windForce;
            windController.Initialize(currentWindForce, windFieldDuration, windFieldSize, isReverse);
        }

        // 自动销毁
        Destroy(currentWindField, windFieldDuration);
    }

    GameObject CreateDynamicWindField(Vector3 position, Quaternion rotation)
    {
        GameObject windField = new GameObject("WindField");
        windField.transform.position = position;
        windField.transform.rotation = rotation;

        // 添加碰撞体
        BoxCollider trigger = windField.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = windFieldSize;

        // 添加风场控制器
        windField.AddComponent<WindFieldController>();

        // 添加视觉效果（可选）
        WindFieldVisual visual = windField.AddComponent<WindFieldVisual>();
        visual.Initialize(windFieldSize);

        return windField;
    }

    // 在Scene视图中显示风场范围预览
    void OnDrawGizmosSelected()
    {
        // 顺风场预览
        Gizmos.color = Color.cyan;
        Vector3 previewPosition = transform.position + transform.forward * spawnDistance;
        Gizmos.DrawWireCube(previewPosition, windFieldSize);
        Gizmos.DrawLine(transform.position, previewPosition);

        // 逆风场预览
        Gizmos.color = Color.yellow;
        Quaternion reverseRotation = transform.rotation * Quaternion.Euler(0, 180, 0);
        Matrix4x4 originalMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(previewPosition, reverseRotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, windFieldSize);
        Gizmos.matrix = originalMatrix;
    }
}