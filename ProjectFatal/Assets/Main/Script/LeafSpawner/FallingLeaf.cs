using UnityEngine;

public class FallingLeaf : MonoBehaviour
{
    [Header("飘落设置")]
    public float fallSpeed = 1f;
    public float swayAmount = 0.5f;
    public float swayFrequency = 1f;

    private Vector3 startPosition;
    private float randomOffset;

    void Start()
    {
        startPosition = transform.position;
        randomOffset = Random.Range(0f, 360f);

        // 可选：设置随机生命周期后自动销毁
        float lifeTime = Random.Range(5f, 10f);
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // 下落运动
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        // 左右摇摆效果
        float sway = Mathf.Sin(Time.time * swayFrequency + randomOffset) * swayAmount * Time.deltaTime;
        transform.Translate(Vector3.right * sway, Space.World);

        // 旋转效果
        transform.Rotate(0, 0, sway * 10f);
    }
}
