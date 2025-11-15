using UnityEngine;
using System.Collections;

public class LeafSpawner : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject leafPrefab; // 落叶预制体
    public Transform[] spawnPositions; // 生成位置数组

    [Header("生成参数")]
    public float spawnInterval = 0.5f; // 生成间隔（秒）
    public int maxLeaves = 50; // 最大落叶数量
    public bool autoSpawn = true; // 是否自动生成

    [Header("随机化设置")]
    public Vector2 scaleRange = new Vector2(0.8f, 1.2f); // 大小随机范围
    public Vector2 rotationRange = new Vector2(0f, 360f); // 旋转随机范围

    private ArrayList currentLeaves = new ArrayList(); // 当前存在的落叶
    private Coroutine spawnCoroutine;

    void Start()
    {
        if (autoSpawn)
        {
            StartSpawning();
        }
    }

    void Update()
    {
        // 清理已销毁的落叶引用
        CleanupDestroyedLeaves();
    }

    /// <summary>
    /// 开始生成落叶
    /// </summary>
    public void StartSpawning()
    {
        if (spawnCoroutine == null)
        {
            spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    /// <summary>
    /// 停止生成落叶
    /// </summary>
    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    /// <summary>
    /// 生成协程
    /// </summary>
    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // 如果达到最大数量，等待直到有空位
            while (currentLeaves.Count >= maxLeaves)
            {
                yield return new WaitForSeconds(0.1f);
                CleanupDestroyedLeaves();
            }

            SpawnLeaf();
        }
    }

    /// <summary>
    /// 在随机位置生成一片落叶
    /// </summary>
    public void SpawnLeaf()
    {
        if (leafPrefab == null || spawnPositions.Length == 0)
        {
            Debug.LogWarning("落叶预制体或生成位置未设置！");
            return;
        }

        // 随机选择一个生成位置
        Transform spawnPoint = spawnPositions[Random.Range(0, spawnPositions.Length)];

        // 实例化落叶
        GameObject leaf = Instantiate(leafPrefab, spawnPoint.position, GetRandomRotation());

        // 设置随机大小
        float randomScale = Random.Range(scaleRange.x, scaleRange.y);
        leaf.transform.localScale = Vector3.one * randomScale;

        // 添加到管理列表
        currentLeaves.Add(leaf);
    }

    /// <summary>
    /// 在指定位置生成落叶
    /// </summary>
    public void SpawnLeafAtPosition(Vector3 position)
    {
        if (leafPrefab == null) return;

        GameObject leaf = Instantiate(leafPrefab, position, GetRandomRotation());
        float randomScale = Random.Range(scaleRange.x, scaleRange.y);
        leaf.transform.localScale = Vector3.one * randomScale;

        currentLeaves.Add(leaf);
    }

    /// <summary>
    /// 获取随机旋转
    /// </summary>
    private Quaternion GetRandomRotation()
    {
        return Quaternion.Euler(0f, 0f, Random.Range(rotationRange.x, rotationRange.y));
    }

    /// <summary>
    /// 清理已销毁的落叶
    /// </summary>
    private void CleanupDestroyedLeaves()
    {
        // 移除已销毁的落叶引用
        for (int i = currentLeaves.Count - 1; i >= 0; i--)
        {
            if (currentLeaves[i] == null || ((GameObject)currentLeaves[i]) == null)
            {
                currentLeaves.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 清空所有落叶
    /// </summary>
    public void ClearAllLeaves()
    {
        foreach (GameObject leaf in currentLeaves)
        {
            if (leaf != null)
            {
                Destroy(leaf);
            }
        }
        currentLeaves.Clear();
    }

    /// <summary>
    /// 在编辑器中显示生成位置（Gizmos）
    /// </summary>
    void OnDrawGizmosSelected()
    {
        if (spawnPositions != null)
        {
            Gizmos.color = Color.yellow;
            foreach (Transform pos in spawnPositions)
            {
                if (pos != null)
                {
                    Gizmos.DrawWireSphere(pos.position, 0.3f);
                }
            }
        }
    }
}
