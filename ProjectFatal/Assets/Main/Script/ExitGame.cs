using UnityEngine;

public class ExitGame : MonoBehaviour
{
    void Update()
    {
        // 检测ESC键按下
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    void QuitGame()
    {
        // 在构建的应用中退出
        Application.Quit();
    }
}
