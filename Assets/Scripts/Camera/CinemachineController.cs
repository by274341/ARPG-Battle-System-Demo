using Cinemachine;
using UnityEngine;

public class CinemachineController : MonoBehaviour
{
    [Header("Input Settings")]
    public string horizontalAxis = "Mouse X";    // 水平旋转输入轴（如鼠标X）
    public string verticalAxis = "Mouse Y";      // 垂直旋转输入轴（如鼠标Y）
    public float horizontalSensitivity = 2f;    // 水平旋转灵敏度
    public float verticalSensitivity = 1f;      // 垂直旋转灵敏度

    [Header("Move Limits")]
    public float minPitchAngle = -30f;          // 最小俯角
    public float maxPitchAngle = 70f;           // 最大仰角

    [Header("Smoothing")]
    public float smoothTime = 0.1f;             // 平滑过渡时间
    private float currentHorizontalVelocity;    // 水平旋转速度缓存
    private float currentVerticalVelocity;      // 垂直旋转速度缓存

    private CinemachineFreeLook freeLookCamera; // Cinemachine自由视角组件

    void Start()
    {
        // 获取CinemachineFreeLook组件
        freeLookCamera = GetComponent<CinemachineFreeLook>();

        // 锁定并隐藏鼠标（适用于PC）
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 获取输入
        float horizontalInput = Input.GetAxis(horizontalAxis);
        float verticalInput = Input.GetAxis(verticalAxis);

        // 平滑输入值（避免抖动）
        float smoothedHorizontal = Mathf.SmoothDamp(
            freeLookCamera.m_XAxis.Value,
            freeLookCamera.m_XAxis.Value + horizontalInput * horizontalSensitivity,
            ref currentHorizontalVelocity,
            smoothTime
        );

        float smoothedVertical = Mathf.SmoothDamp(
            freeLookCamera.m_YAxis.Value,
            freeLookCamera.m_YAxis.Value + verticalInput * verticalSensitivity, // 反转垂直输入
            ref currentVerticalVelocity,
            smoothTime
        );

        // 限制俯仰角度（Y轴）
        float clampedVertical = Mathf.Clamp(smoothedVertical, minPitchAngle / 180f, maxPitchAngle / 180f);

        // 应用旋转
        freeLookCamera.m_XAxis.Value = smoothedHorizontal;
        freeLookCamera.m_YAxis.Value = clampedVertical;
    }
}
