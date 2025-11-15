using UnityEngine;

[System.Serializable]
public class BoomerangFlightData
{
    public float throwForce = 15f;
    public float maxDistance = 10f;
    public float hoverHeight = 1.5f;
    public float returnSpeed = 8f;
    public float windInfluenceFactor = 2f;
}

public class BoomerangController : MonoBehaviour
{
    [Header("飞行参数")]
    public BoomerangFlightData flightData = new BoomerangFlightData();

    [Header("状态")]
    public BoomerangState currentState = BoomerangState.Idle;
    public bool isAffectedByWind = true;

    [Header("旋转参数")]
    public float baseRotationSpeed = 360f;
    public float speedRotationMultiplier = 2f; // 速度对旋转的影响

    // 私有变量
    private Rigidbody rb;
    private Transform player;
    private Vector3 throwDirection;
    private Vector3 startPosition;
    private float currentDistance;
    private WindFieldController currentWindField;
    private Vector3 windInfluence;

    public enum BoomerangState
    {
        Idle,           // 闲置状态（可被拾取）
        Thrown,         // 投掷飞行中
        Returning,      // 返回玩家
        Held            // 被玩家持有
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // 设置回旋镖标签
        gameObject.tag = "Boomerang";
    }


    void FixedUpdate()
    {
        HandleFlight();
        HandleWindInfluence();
    }

    public void Throw(Transform thrower, Vector3 direction)
    {
        if (currentState != BoomerangState.Held) return;

        player = thrower;
        throwDirection = direction.normalized;
        startPosition = transform.position;
        currentState = BoomerangState.Thrown;

        // 初始投掷力
        rb.isKinematic = false;
        rb.velocity = throwDirection * flightData.throwForce;

        Debug.Log("回旋镖投掷！方向: " + throwDirection);
    }

    public void Pickup(Transform holder)
    {
        if (currentState != BoomerangState.Idle) return;

        player = holder;
        currentState = BoomerangState.Held;
        rb.isKinematic = true;

        // 禁用碰撞器避免持有时的碰撞问题
        //GetComponent<Collider>().enabled = false;
    }

    public void Release()
    {
        if (currentState != BoomerangState.Held) return;

        currentState = BoomerangState.Idle;
        rb.isKinematic = false;
        GetComponent<Collider>().enabled = true;

        // 轻微的下落力
        rb.velocity = Vector3.down * 2f;
    }


    void HandleFlight()
    {
        switch (currentState)
        {
            case BoomerangState.Thrown:
                HandleThrownFlight();
                break;

            case BoomerangState.Returning:
                HandleReturnFlight();
                break;

            case BoomerangState.Held:
                HandleHeldPosition();
                break;
        }
    }

    void HandleThrownFlight()
    {
        currentDistance = Vector3.Distance(startPosition, transform.position);

        // 到达最大距离后开始返回
        if (currentDistance >= flightData.maxDistance)
        {
            currentState = BoomerangState.Returning;
            Debug.Log("回旋镖开始返回");
        }

        // 飞行轨迹的弧线效果
        Vector3 arcOffset = Vector3.up * Mathf.Sin(currentDistance / flightData.maxDistance * Mathf.PI) * flightData.hoverHeight;
        rb.AddForce(arcOffset * 0.5f, ForceMode.Acceleration);

        // 基于速度的自转（速度越快转得越快）
        float currentSpeed = rb.velocity.magnitude;
        float dynamicRotationSpeed = baseRotationSpeed + (currentSpeed * speedRotationMultiplier);
        transform.Rotate(Vector3.up, dynamicRotationSpeed * Time.deltaTime);
    }

    void HandleReturnFlight()
    {
        if (player == null)
        {
            currentState = BoomerangState.Idle;
            return;
        }

        // 计算返回方向（指向玩家上方一点的位置，方便接住）
        Vector3 returnTarget = player.position + Vector3.up * 1f;
        Vector3 returnDirection = (returnTarget - transform.position).normalized;

        // 应用返回力
        rb.velocity = returnDirection * flightData.returnSpeed;

        // 接近玩家时切换到闲置状态
        if (Vector3.Distance(transform.position, returnTarget) < 3f)
        {
            currentState = BoomerangState.Idle;
            Debug.Log("回旋镖返回完成");
        }

        // 基于速度的自转（速度越快转得越快）
        float currentSpeed = rb.velocity.magnitude;
        float dynamicRotationSpeed = baseRotationSpeed + (currentSpeed * speedRotationMultiplier);
        transform.Rotate(Vector3.up, dynamicRotationSpeed * Time.deltaTime);
    }

    void HandleHeldPosition()
    {
        if (player != null)
        {
            // 保持在玩家持有的位置
            transform.position = player.position + player.forward * 1.2f + Vector3.up * 0.5f;
            transform.rotation = player.rotation;
        }
    }

    void HandleWindInfluence()
    {
        if (!isAffectedByWind || currentWindField == null || currentState == BoomerangState.Held)
            return;

        // 计算风场影响
        Vector3 windForce = CalculateWindForce();
        rb.AddForce(windForce * flightData.windInfluenceFactor, ForceMode.Acceleration);

        // 调试显示风力线
        Debug.DrawRay(transform.position, windForce, Color.cyan);
    }

    Vector3 CalculateWindForce()
    {
        if (currentWindField == null) return Vector3.zero;

        // 基础风力方向
        Vector3 baseWind = currentWindField.transform.forward * currentWindField.windStrength;

        // 根据回旋镖朝向计算风阻影响
        float dotProduct = Vector3.Dot(transform.forward, baseWind.normalized);
        Vector3 windEffect = baseWind * (1f + dotProduct); // 顺风加速，逆风减速

        return windEffect + windInfluence;
    }


    void OnTriggerEnter(Collider other)
    {
        // 检测风场
        WindFieldController windField = other.GetComponent<WindFieldController>();
        if (windField != null)
        {
            currentWindField = windField;
            Debug.Log("回旋镖进入风场区域");
        }

        // 风场视觉效果的触发器（如果有的话）
        WindFieldVisual windVisual = other.GetComponent<WindFieldVisual>();
        if (windVisual != null && windVisual.transform.parent != null)
        {
            currentWindField = windVisual.transform.parent.GetComponent<WindFieldController>();
        }
    }

    void OnTriggerStay(Collider other)
    {
        // 持续检测风场湍流
        if (currentWindField != null && currentWindField.affectRigidbodies)
        {
            // 添加随机湍流
            windInfluence = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-0.2f, 0.2f),
                Random.Range(-0.5f, 0.5f)
            ) * currentWindField.turbulenceStrength;
        }
    }

    void OnTriggerExit(Collider other)
    {
        WindFieldController windField = other.GetComponent<WindFieldController>();
        if (windField != null && windField == currentWindField)
        {
            currentWindField = null;
            windInfluence = Vector3.zero;
            Debug.Log("回旋镖离开风场区域");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 碰撞时根据状态处理
        if (currentState == BoomerangState.Thrown || currentState == BoomerangState.Returning)
        {
            // 碰到障碍物立即返回
            if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Boomerang"))
            {
                currentState = BoomerangState.Returning;
                Debug.Log("回旋镖碰撞障碍物，开始返回");
            }
        }
    }

    // 可视化调试
    void OnDrawGizmos()
    {
        if (currentState == BoomerangState.Thrown)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(startPosition, flightData.maxDistance);
        }

        if (currentWindField != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, transform.position + CalculateWindForce());
        }
    }
}