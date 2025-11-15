using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("过渡设置")]
    public float fadeDuration = 1.0f;
    public float minLoadingDisplayTime = 2.0f; // 最小加载显示时间
    public Color fadeColor = Color.black;

    [Header("UI设置")]
    public CanvasGroup fadeCanvas; // 淡入淡出画布
    public TMP_Text loadingText; // 加载文本
    public Slider progressBar; // 进度条
    public TMP_Text tipsText; // 提示文本（可选）
    public string[] loadingTips; // 加载提示数组

    [Header("场景设置")]
    public string mainMenuScene = "MainMenu";
    public string firstLevelScene = "Level1";

    private bool isTransitioning = false;
    private Vector3 nextSpawnPosition = Vector3.zero;

    void Start()
    {
        //DontDestroyOnLoad(gameObject);
        InitializeUI();
    }

    void InitializeUI()
    {
        if (fadeCanvas != null)
        {
            fadeCanvas.alpha = 0f;
            fadeCanvas.blocksRaycasts = false;
            fadeCanvas.interactable = false;
        }

        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(false);
            progressBar.value = 0f;
        }

        if (loadingText != null)
        {
            loadingText.gameObject.SetActive(false);
        }

        if (tipsText != null)
        {
            tipsText.gameObject.SetActive(false);
        }
    }

    public void TransitionToScene(string sceneName, Vector3 spawnPosition, float customFadeDuration = -1f)
    {
        if (isTransitioning) return;

        nextSpawnPosition = spawnPosition;
        float duration = customFadeDuration > 0 ? customFadeDuration : fadeDuration;

        StartCoroutine(TransitionCoroutine(sceneName, duration));
    }

    IEnumerator TransitionCoroutine(string sceneName, float duration)
    {
        isTransitioning = true;
        float startTime = Time.time;

        // 1. 淡出效果
        yield return StartCoroutine(FadeOut(duration));

        // 2. 显示加载界面
        ShowLoadingScreen(true);

        // 显示随机提示
        ShowRandomTip();

        // 3. 异步加载场景
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        float progress = 0f;
        bool loadCompleted = false;

        // 加载循环
        while (!loadCompleted)
        {
            // 更新进度（0-0.9范围）
            progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            UpdateProgressUI(progress);

            // 当加载进度达到90%时，检查是否满足激活条件
            if (asyncLoad.progress >= 0.9f)
            {
                // 计算已经过去的时间
                float elapsedTime = Time.time - startTime;

                // 确保至少显示加载界面 minLoadingDisplayTime 秒
                if (elapsedTime >= minLoadingDisplayTime)
                {
                    asyncLoad.allowSceneActivation = true;
                    loadCompleted = true;
                }
                else
                {
                    // 如果时间不够，显示"按任意键继续"之类的提示
                    if (loadingText != null)
                    {
                        float remainingTime = minLoadingDisplayTime - elapsedTime;
                        loadingText.text = $"Loading complete";
                    }
                }
            }

            yield return null;
        }

        // 等待场景完全激活
        yield return new WaitUntil(() => asyncLoad.isDone);

        // 4. 场景加载完成后的处理
        yield return new WaitForSeconds(0.5f); // 额外等待确保场景稳定

        // 定位玩家到出生点
        PositionPlayerInNewScene();

        // 5. 隐藏加载界面
        ShowLoadingScreen(false);

        // 6. 淡入效果
        yield return StartCoroutine(FadeIn(duration));

        isTransitioning = false;
    }

    void UpdateProgressUI(float progress)
    {
        if (progressBar != null)
        {
            progressBar.value = progress;
        }

        if (loadingText != null)
        {
            if (progress < 0.9f)
            {
                loadingText.text = $"Loading {progress * 100:F0}%";
            }
        }
    }

    void ShowRandomTip()
    {
        if (tipsText != null && loadingTips != null && loadingTips.Length > 0)
        {
            int randomIndex = Random.Range(0, loadingTips.Length);
            tipsText.text = loadingTips[randomIndex];
            tipsText.gameObject.SetActive(true);
        }
    }

    IEnumerator FadeOut(float duration)
    {
        if (fadeCanvas == null) yield break;

        fadeCanvas.blocksRaycasts = true; // 阻挡输入

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            fadeCanvas.alpha = Mathf.Lerp(0f, 1f, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        fadeCanvas.alpha = 1f;
    }

    IEnumerator FadeIn(float duration)
    {
        if (fadeCanvas == null) yield break;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            fadeCanvas.alpha = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false; // 恢复输入
    }

    void ShowLoadingScreen(bool show)
    {
        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(show);
            if (show) progressBar.value = 0f;
        }

        if (loadingText != null)
        {
            loadingText.gameObject.SetActive(show);
            if (show) loadingText.text = "Loading...";
        }

        if (tipsText != null)
        {
            tipsText.gameObject.SetActive(show);
        }
    }

    void PositionPlayerInNewScene()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && nextSpawnPosition != Vector3.zero)
        {
            // 使用CharacterController的话需要先禁用再设置位置
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
                player.transform.position = nextSpawnPosition;
                controller.enabled = true;
            }
            else
            {
                player.transform.position = nextSpawnPosition;
            }

            Debug.Log($"玩家已传送到位置: {nextSpawnPosition}");
        }

        LoadPlayerData();
    }

    void LoadPlayerData()
    {
        // 加载玩家数据逻辑
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // 这里可以加载保存的玩家数据
        }
    }

    // 增强版本：带进度回调的加载
    public void TransitionToSceneWithCallback(string sceneName, Vector3 spawnPosition, System.Action<float> onProgress = null)
    {
        if (isTransitioning) return;

        nextSpawnPosition = spawnPosition;
        StartCoroutine(TransitionWithCallbackCoroutine(sceneName, onProgress));
    }

    IEnumerator TransitionWithCallbackCoroutine(string sceneName, System.Action<float> onProgress)
    {
        isTransitioning = true;
        float startTime = Time.time;

        // 淡出
        yield return StartCoroutine(FadeOut(fadeDuration));

        ShowLoadingScreen(true);
        ShowRandomTip();

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        float progress = 0f;
        bool loadCompleted = false;

        while (!loadCompleted)
        {
            progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            // 回调进度
            onProgress?.Invoke(progress);

            UpdateProgressUI(progress);

            if (asyncLoad.progress >= 0.9f)
            {
                float elapsedTime = Time.time - startTime;

                if (elapsedTime >= minLoadingDisplayTime)
                {
                    asyncLoad.allowSceneActivation = true;
                    loadCompleted = true;
                }
                else
                {
                    if (loadingText != null)
                    {
                        float remainingTime = minLoadingDisplayTime - elapsedTime;
                        loadingText.text = $"Loading {remainingTime:F1}s";
                    }
                }
            }

            yield return null;
        }

        yield return new WaitUntil(() => asyncLoad.isDone);
        yield return new WaitForSeconds(0.3f);

        PositionPlayerInNewScene();
        ShowLoadingScreen(false);

        // 淡入
        yield return StartCoroutine(FadeIn(fadeDuration));

        isTransitioning = false;
    }

    // 公共方法
    public void LoadMainMenu()
    {
        TransitionToScene(mainMenuScene, Vector3.zero);
    }

    public void RestartCurrentLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        TransitionToScene(currentScene, Vector3.zero);
    }

    public void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene.StartsWith("Level"))
        {
            string levelNumberStr = currentScene.Replace("Level", "");
            if (int.TryParse(levelNumberStr, out int currentLevel))
            {
                string nextLevel = $"Level{currentLevel + 1}";
                TransitionToScene(nextLevel, Vector3.zero);
            }
        }
    }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}