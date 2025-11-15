using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("检测设置")]
    public float detectionRange = 10f;
    public float attackRange = 7f;
    public LayerMask playerLayer = 1;
    public LayerMask obstacleLayer = 1;

    [Header("攻击设置")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float attackCooldown = 2f;
    public int damagePerShot = 15;

    [Header("移动设置")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 5f;

    // 私有变量
    private Transform player;
    private bool playerInRange = false;
    private bool canAttack = true;
    private Vector3 startPosition;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        startPosition = transform.position;

        if (bulletPrefab == null)
        {
            Debug.LogError("未分配子弹预制体！");
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // 检测玩家是否在范围内且没有被障碍物遮挡
        bool hasLineOfSight = CheckLineOfSight();

        if (distanceToPlayer <= detectionRange && hasLineOfSight)
        {
            playerInRange = true;

            // 面向玩家
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            directionToPlayer.y = 0; // 保持水平旋转
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            if (distanceToPlayer <= attackRange)
            {
                // 在攻击范围内，停止移动并攻击
                if (canAttack)
                {
                    Attack();
                }
            }
            else
            {
                // 在检测范围内但不在攻击范围内，向玩家移动
                MoveTowardsPlayer();
            }
        }
        else
        {
            playerInRange = false;
            // 可以在这里添加返回起始位置或巡逻的逻辑
        }
    }

    bool CheckLineOfSight()
    {
        if (player == null) return false;

        Vector3 directionToPlayer = player.position - transform.position;
        RaycastHit hit;

        if (Physics.Raycast(transform.position + Vector3.up, directionToPlayer, out hit, detectionRange, playerLayer | obstacleLayer))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    void MoveTowardsPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // 保持水平移动

        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    void Attack()
    {
        if (bulletPrefab == null || firePoint == null) return;

        // 创建子弹
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bulletComponent = bullet.GetComponent<Bullet>();

        if (bulletComponent != null)
        {
            // 设置子弹方向和伤害
            Vector3 directionToPlayer = (player.position - firePoint.position).normalized;
            bulletComponent.SetDirection(directionToPlayer);
            bulletComponent.damage = damagePerShot;
        }

        // 开始攻击冷却
        StartCoroutine(AttackCooldown());

        Debug.Log("敌人发动攻击！");
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    // 可视化调试范围
    void OnDrawGizmosSelected()
    {
        // 绘制检测范围
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // 绘制攻击范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // 绘制视线检测
        if (player != null)
        {
            Gizmos.color = playerInRange ? Color.green : Color.white;
            Gizmos.DrawLine(transform.position + Vector3.up, player.position + Vector3.up);
        }
    }
}