using UnityEngine;

public class UltraSimpleBlueDoor : MonoBehaviour
{
    public string playerTag = "Player";
    public string groundTag = "Ground";

    void OnTriggerEnter(Collider other)
    {
        // 如果是玩家，跳过
        if (other.CompareTag(playerTag) || other.CompareTag(groundTag)) return;

        // 摧毁物体
        Debug.Log($"蓝门摧毁: {other.gameObject.name}");
        Destroy(other.gameObject);
    }
}