using UnityEngine;
using System.Collections.Generic;

public class WindFieldController : MonoBehaviour
{
    [Header("风力参数")]
    public float windStrength = 10f;
    public Vector3 windDirection = Vector3.forward;
    public ForceMode forceMode = ForceMode.Impulse;

    [Header("风场效果")]
    public bool affectRigidbodies = true;
    public bool affectParticles = true;
    public float turbulenceStrength = 0.5f;

    private float lifeTime;
    private float timer = 0f;
    private List<Rigidbody> affectedBodies = new List<Rigidbody>();
    private bool isReverseWind = false; // 是否为逆风场

    // 风场事件
    public System.Action onWindFieldStart;
    public System.Action onWindFieldEnd;

    void Start()
    {
        onWindFieldStart?.Invoke();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            onWindFieldEnd?.Invoke();
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (affectRigidbodies)
        {
            ApplyWindForces();
        }
    }

    public void Initialize(float force, float duration, Vector3 size, bool reverse = false)
    {
        windStrength = force;
        lifeTime = duration;
        isReverseWind = reverse;

        // 调整碰撞体大小
        BoxCollider collider = GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.size = size;
        }

        // 更新视觉效果方向提示
        UpdateVisualDirectionHint();
    }

    void UpdateVisualDirectionHint()
    {
        // 可以在这里添加方向提示，比如改变颜色等
        WindFieldVisual visual = GetComponent<WindFieldVisual>();
        if (visual != null)
        {
            // 可以通过某种方式提示风向，比如材质颜色
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = isReverseWind ? Color.yellow : Color.cyan;
            }
        }
    }

    void ApplyWindForces()
    {
        foreach (Rigidbody rb in affectedBodies)
        {
            if (rb != null && !rb.isKinematic)
            {
                // 计算基础风力方向
                Vector3 baseForce = transform.forward * windStrength;

                // 添加湍流效果
                Vector3 turbulence = new Vector3(
                    Random.Range(-1f, 1f),
                    Random.Range(0f, 0.5f), // 轻微向上力
                    Random.Range(-0.2f, 0.2f)
                ) * turbulenceStrength;

                Vector3 totalForce = baseForce + turbulence;

                // 应用力
                rb.AddForce(totalForce, forceMode);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic && !affectedBodies.Contains(rb))
        {
            affectedBodies.Add(rb);

            // 根据风向显示不同的提示信息
            string directionHint = isReverseWind ? "逆风" : "顺风";
            Debug.Log($"{other.name} 进入{directionHint}场范围");
        }
    }

    void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null && affectedBodies.Contains(rb))
        {
            affectedBodies.Remove(rb);
            string directionHint = isReverseWind ? "逆风" : "顺风";
            Debug.Log($"{other.name} 离开{directionHint}场范围");
        }
    }

    void OnDestroy()
    {
        // 清理列表
        affectedBodies.Clear();
    }
}