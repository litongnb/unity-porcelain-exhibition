using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("--- 移动设置 ---")]
    public float moveSpeed = 5f;

    [Header("--- 视角设置 ---")]
    public float mouseSensitivity = 3f;   // 鼠标灵敏度，Inspector 可调
    public bool invertMouseY = false;     // 是否反转Y轴
    public float verticalClamp = 80f;     // 垂直视角限制（度）

    private bool wasDialogueOpen = false;
    private float verticalAngle = 0f;

    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        // ===== 对话打开/关闭时切换光标状态 =====
        if (DialogueUI.IsOpen && !wasDialogueOpen)
        {
            UnlockCursor();
        }
        else if (!DialogueUI.IsOpen && wasDialogueOpen)
        {
            LockCursor();
        }
        wasDialogueOpen = DialogueUI.IsOpen;

        // ===== 音乐开关（M 键）=====
        if (Input.GetKeyDown(KeyCode.M))
        {
            AudioListener.pause = !AudioListener.pause;
            Debug.Log("[音乐] " + (AudioListener.pause ? "暂停" : "播放"));
        }

        // ===== 对话打开时禁止移动和旋转 =====
        if (DialogueUI.IsOpen) return;

        // ===== WASD 移动 =====
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontal, 0, vertical);
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        // ===== 鼠标旋转视角 =====
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertMouseY ? 1f : -1f);

        // 水平旋转（绕世界Y轴）
        transform.Rotate(Vector3.up * mouseX, Space.World);

        // 垂直旋转（绕自身X轴，带角度限制）
        verticalAngle += mouseY;
        verticalAngle = Mathf.Clamp(verticalAngle, -verticalClamp, verticalClamp);
        Vector3 currentEuler = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(ClampAngle(verticalAngle), currentEuler.y, 0f);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// 将角度钳制在 [-180, 180] 范围内（用于欧拉角）
    /// </summary>
    private float ClampAngle(float angle)
    {
        while (angle > 180f) angle -= 360f;
        while (angle < -180f) angle += 360f;
        return angle;
    }
}
