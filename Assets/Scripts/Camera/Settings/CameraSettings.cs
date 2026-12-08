using UnityEngine;
/// <summary>
/// 設定画面で変更できるように
/// </summary>

[CreateAssetMenu(fileName = "CameraSettings", menuName = "Scriptable Objects/CameraSettings")]
public class CameraSettings : ScriptableObject
{
    [Header("コントローラー操作感度")]
    public float ControllerSensitivity = 1.0f;
    [Header("マウス操作感度")]
    public float MouseSensitivity = 1.0f;

    [Header("Camera Collision")]
    public float CollisionRadius = 0.2f;
    public float CollisionOffset = 0.1f;
}
