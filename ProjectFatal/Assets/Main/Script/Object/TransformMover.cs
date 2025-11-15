using UnityEngine;

public class TransformMover : MonoBehaviour
{
    [Header("路径设置")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("移动设置")]
    public float moveSpeed = 2f;
    public float waitTimeAtPoints = 0f;

    [Header("平滑移动")]
    public bool useSmoothMovement = true; // 启用平滑移动
    public float smoothTime = 0.5f; // 平滑时间

    private bool movingToEnd = true;
    private bool isWaiting = false;
    private float waitTimer = 0f;
    private Vector3 currentVelocity;

    void Update()
    {
        if (startPoint == null || endPoint == null) return;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                movingToEnd = !movingToEnd;
            }
            return;
        }

        Vector3 targetPosition = movingToEnd ? endPoint.position : startPoint.position;

        if (useSmoothMovement)
        {
            // 使用平滑阻尼减少抖动
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition,
                ref currentVelocity, smoothTime, moveSpeed);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,
                targetPosition, moveSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            if (waitTimeAtPoints > 0f)
            {
                isWaiting = true;
                waitTimer = waitTimeAtPoints;
            }
            else
            {
                movingToEnd = !movingToEnd;
            }
        }
    }

    public void SetPathPoints(Transform newStart, Transform newEnd)
    {
        startPoint = newStart;
        endPoint = newEnd;
        transform.position = startPoint.position;
    }
}