using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractController : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float rayDistance = 2f; // 射线检测距离
    public LayerMask interactableLayer; // 可交互物体的层级

    [Header("UI Elements")]
    public Image crosshair; // 准星
    public TMP_Text itemNameText; // 物体名称文本
    public TMP_Text interactText; // 交互文本

    private Camera playerCamera;

    void Start()
    {
        playerCamera = Camera.main;

        // 初始化隐藏 UI
        crosshair.enabled = false;
        itemNameText.gameObject.SetActive(false);
        interactText.gameObject.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, rayDistance, interactableLayer))
        {
            // 显示 UI
            crosshair.enabled = true;
            itemNameText.gameObject.SetActive(true);
            interactText.gameObject.SetActive(true);

            // 设置物体名称和交互文本
            itemNameText.text = hit.collider.gameObject.name; // 假设物体名称是 GameObject 的名字
            interactText.text = "Reading  [R]"; // 示例交互文本
        }
        else
        {
            // 隐藏 UI
            crosshair.enabled = false;
            itemNameText.gameObject.SetActive(false);
            interactText.gameObject.SetActive(false);
        }
    }
}
