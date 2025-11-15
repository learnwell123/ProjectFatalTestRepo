using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("移动设置")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    [Header("跳跃设置")]
    public float jumpForce = 5f;
    public float gravity = -9.81f;
    public LayerMask groundLayer = 1;
    public Transform groundCheck;

    [Header("摄像机设置")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 80f;

    [Header("推动设置")]
    public float pushPower = 3f;
    public LayerMask pushableLayer = 1;

    [Header("拾取设置")]
    public float pickupDistance = 2.5f; // 拾取距离
    public LayerMask pickupLayer = 1; // 可拾取物体的层
    public Transform holdPosition; // 物体持有的位置
    public float throwForce = 20f; // 抛出力度

    [Header("回旋镖设置")]
    public KeyCode boomerangThrowKey = KeyCode.Q;
    public float boomerangSpawnDistance = 1f;

    // 私有变量
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float xRotation = 0f;

    // 回旋镖变量
    private BoomerangController currentBoomerang;
    private bool hasBoomerang = false;

    // 输入变量
    public float fallMultiplier = 2f; // 下落时增加重力
    private float horizontalInput;
    private float verticalInput;
    private float mouseX;
    private float mouseY;
    private bool jumpInput;
    private bool runInput;
    private bool pickupInput;
    private bool throwInput;

    private bool throwBoomerangInput;

    // 拾取相关变量
    private GameObject heldObject; // 当前持有的物体
    private Rigidbody heldObjectRb; // 持有物体的刚体
    private bool isHoldingObject = false; // 是否持有物体

    void Start()
    {
        // 获取组件
        controller = GetComponent<CharacterController>();

        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 如果没有指定摄像机，使用主摄像机
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        // 如果没有指定持有位置，创建一个默认位置
        if (holdPosition == null)
        {
            GameObject holdPosObj = new GameObject("HoldPosition");
            holdPosition = holdPosObj.transform;
            holdPosition.SetParent(cameraTransform);
            holdPosition.localPosition = new Vector3(0, 0, 2f);
        }
    }

    void Update()
    {
        GetInput();
        HandleMouseLook();
        HandleMovement();
        HandleJump();
        ApplyGravity();
        HandlePickupAndThrow(); // 新增：处理拾取和抛出
        HandleBoomerang();
    }

    void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        jumpInput = Input.GetButtonDown("Jump");
        runInput = Input.GetKey(KeyCode.LeftShift);
        pickupInput = Input.GetKeyDown(KeyCode.F); // F键拾取
        throwInput = Input.GetMouseButtonDown(0); // 鼠标左键抛出
        throwBoomerangInput = Input.GetKeyDown(boomerangThrowKey);// 投掷回旋镖
    }

    void HandleMouseLook()
    {
        // 水平旋转（左右看）
        transform.Rotate(Vector3.up * mouseX);

        // 垂直旋转（上下看）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        // 获取移动方向
        Vector3 moveDirection = transform.right * horizontalInput + transform.forward * verticalInput;

        // 根据状态选择速度
        float currentSpeed = runInput ? runSpeed : walkSpeed;

        // 应用移动
        controller.Move(moveDirection.normalized * currentSpeed * Time.deltaTime);
    }

    void HandleJump()
    {
        if (isGrounded && jumpInput)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
    }

    void ApplyGravity()
    {
        // 检查是否在地面，但排除当前持有的物体
        Collider[] colliders = Physics.OverlapSphere(groundCheck.transform.position, 0.3f, groundLayer);

        isGrounded = false;
        foreach (Collider col in colliders)
        {
            // 如果检测到的物体是当前持有的物体，跳过
            if (isHoldingObject && col.gameObject == heldObject)
                continue;

            isGrounded = true;
            break;
        }

        if (isGrounded)
        {
            // 在地面上时，重置Y轴速度（但要保持一个小的负值以确保贴地）
            if (velocity.y < 0)
            {
                velocity.y = -2f; // 一个小的负值确保玩家紧贴地面
            }
        }
        else
        {
            // 不在空中时应用重力
            // 如果正在下落，应用下落倍增器
            if (velocity.y < 0)
            {
                velocity.y += gravity * fallMultiplier * Time.deltaTime;
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
            }
        }

        controller.Move(velocity * Time.deltaTime);
    }

    void HandlePickupAndThrow()
    {
        // 如果按下E键
        if (pickupInput)
        {
            if (!isHoldingObject)
            {
                // 尝试拾取物体
                TryPickupObject();
            }
            else
            {
                // 放下物体
                DropObject();
            }
        }

        // 如果持有物体且按下鼠标左键
        if (throwInput && isHoldingObject)
        {
            ThrowObject();
        }

        // 如果持有物体，更新物体位置
        if (isHoldingObject && heldObject != null)
        {
            UpdateHeldObjectPosition();
        }
    }

    void TryPickupObject()
    {
        // 从摄像机位置向前发射射线
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupDistance, pickupLayer))
        {

            // 检查是否是回旋镖
            BoomerangController boomerang = hit.collider.GetComponent<BoomerangController>();
            // 检查物体是否有刚体
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (boomerang != null && boomerang.currentState == BoomerangController.BoomerangState.Idle)
            {
                boomerang.Pickup(transform);
                currentBoomerang = boomerang;
                hasBoomerang = true;
                Debug.Log("拾取回旋镖");
                return;
            }

            else if (rb != null && !rb.isKinematic && rb.mass <= 20)
            {
                Debug.LogWarning("Pick up Object: " + hit.collider.gameObject.name);
                // 拾取物体
                PickupObject(hit.collider.gameObject, rb);
            }
        }
    }

    void PickupObject(GameObject obj, Rigidbody rb)
    {
        heldObject = obj;
        heldObjectRb = rb;
        isHoldingObject = true;

        // 禁用物理模拟
        heldObjectRb.isKinematic = true;

        // 修复：禁用 Collider 组件而不是错误的 Collider 属性
        /*Collider col = heldObject.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }
        */

        // 设置物体的父级为持有位置
        heldObject.transform.SetParent(holdPosition);

        // 重置物体的本地位置和旋转
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;

        Debug.Log("拾取了物体: " + heldObject.name);
    }

    void DropObject()
    {
        if (heldObject != null)
        {
            // 恢复物理模拟
            heldObjectRb.isKinematic = false;
            // 修复：恢复 Collider 组件的启用状态
            Collider col = heldObject.GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = true;
            }

            // 解除父子关系
            heldObject.transform.SetParent(null);

            Debug.Log("放下了物体: " + heldObject.name);
        }

        // 重置变量
        heldObject = null;
        heldObjectRb = null;
        isHoldingObject = false;
    }

    void ThrowObject()
    {
        if (heldObject != null)
        {
            // 先解除父子关系
            heldObject.transform.SetParent(null);

            // 恢复碰撞器
            Collider col = heldObject.GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = true;
            }

            // 恢复物理模拟
            heldObjectRb.isKinematic = false;

            // 直接设置速度（更可靠）
            Vector3 throwDirection = cameraTransform.forward;
            heldObjectRb.velocity = throwDirection * throwForce;

            Debug.Log("抛出了物体: " + heldObject.name + " 速度: " + throwForce);

            // 重置变量
            heldObject = null;
            heldObjectRb = null;
            isHoldingObject = false;
        }
    }

    void UpdateHeldObjectPosition()
    {
        if (heldObject != null)
        {
            // 确保物体在正确的位置（防止物理干扰）
            heldObject.transform.position = holdPosition.position;
            heldObject.transform.rotation = holdPosition.rotation;
        }
    }



    // 关键：使用CharacterController的碰撞回调来推动物体
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // 如果没有Rigidbody或者是kinematic，直接返回
        if (body == null || body.isKinematic)
            return;

        // 确保只推动指定层的物体
        if (((1 << hit.gameObject.layer) & pushableLayer) != 0)
        {
            // 计算推动方向（排除Y轴，避免把物体推飞）
            Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

            // 应用推动力
            body.velocity = pushDir * pushPower;
        }
    }


    // 新增回旋镖处理方法
    void HandleBoomerang()
    {
        if (throwBoomerangInput)
        {
            if (hasBoomerang && currentBoomerang != null)
            {
                // 投掷持有的回旋镖
                ThrowBoomerang();
            }
        }
    }


    void ThrowBoomerang()
    {
        if (currentBoomerang != null)
        {
            Vector3 throwDir = cameraTransform.forward;
            currentBoomerang.Throw(transform, throwDir);
            hasBoomerang = false;

            // 监听回旋镖返回
            StartCoroutine(WaitForBoomerangReturn());
        }
    }

    System.Collections.IEnumerator WaitForBoomerangReturn()
    {
        while (currentBoomerang != null && currentBoomerang.currentState != BoomerangController.BoomerangState.Idle)
        {
            yield return null;
        }

        if (currentBoomerang != null && currentBoomerang.currentState == BoomerangController.BoomerangState.Idle)
        {
            // 回旋镖返回后可重新拾取
            Debug.Log("回旋镖已返回，按E键拾取");
        }
    }


    // 可选：绘制地面检测球体和拾取射线
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.transform.position, 1f);

        // 绘制拾取射线
        if (cameraTransform != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(cameraTransform.position, cameraTransform.forward * pickupDistance);
        }
    }
}