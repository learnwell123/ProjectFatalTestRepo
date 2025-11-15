using UnityEngine;
using System.Collections;

public class PoisonPool : MonoBehaviour
{
    [Header("毒池设置")]
    public float damageInterval = 0.1f;
    public bool destroyOnContact = false; // 接触后是否销毁毒池

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                StartCoroutine(ApplyPoisonDamage(playerHealth));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StopAllCoroutines();
        }
    }

    IEnumerator ApplyPoisonDamage(PlayerHealth playerHealth)
    {
        while (playerHealth != null && playerHealth.IsAlive())
        {
            // 计算血量伤害
            int currentHealth = playerHealth.currentHealth;
            int poisonDamage = 100;

            playerHealth.TakeDamage(poisonDamage);

            yield return new WaitForSeconds(damageInterval);

            // 检查玩家是否还在毒池中
            if (!GetComponent<Collider>().bounds.Intersects(playerHealth.GetComponent<Collider>().bounds))
            {
                break;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                StartCoroutine(ApplyPoisonDamage(playerHealth));
            }

            if (destroyOnContact)
            {
                Destroy(gameObject);
            }
        }
    }
}