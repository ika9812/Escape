using UnityEngine;
/// <summary>
/// カメラの制御
/// </summary>
public class CameraController
{
    CameraSettings CameraSettings;
    Transform LookTarget;// カメラが注視するターゲット
    Vector3 OffSet;// カメラの注視点
    float Distance;// カメラと注視点の距離
    float MinPitch = 0;// カメラの上下回転の最小角度
    float MaxPitch = 80;// カメラの上下回転の最大角度
    float Pitch = 0;// カメラの上下回転角度
    float Yaw = 90;// カメラの左右回転角度
    float FollowSpeed = 10f;//カメラの追従速度
    Vector3 Velocity;


    public CameraController(Transform lookTarget, Vector3 offSet, float distance, CameraSettings cameraSettings)
    {
        LookTarget = lookTarget;
        OffSet = offSet;
        Distance = distance;
        CameraSettings = cameraSettings;
    }

    public void UpdateMouseCamera(Vector2 lookVector)
    {
        Yaw += lookVector.x * CameraSettings.MouseSensitivity;

        Pitch -= lookVector.y * CameraSettings.MouseSensitivity;

        Pitch = Mathf.Clamp(Pitch, MinPitch, MaxPitch);
    }

    public void UpdateControllerCamera(Vector2 lookVector)
    {
        Yaw += lookVector.x * CameraSettings.ControllerSensitivity;

        Pitch -= lookVector.y * CameraSettings.ControllerSensitivity;

        Pitch = Mathf.Clamp(Pitch, MinPitch, MaxPitch);
    }

    public void UpdateCamera(
        Transform cameraTransform,
        LayerMask collisionMask)
    {
        if (LookTarget == null || cameraTransform == null)
            return;

        Quaternion rotation = Quaternion.Euler(Pitch, Yaw, 0f);

        Vector3 pivot = LookTarget.position + OffSet;

        Vector3 direction = rotation * Vector3.back;

        float actualDistance = Distance;

        if (Physics.SphereCast(
            pivot,
            CameraSettings.CollisionRadius,
            direction,
            out RaycastHit hit,
            Distance,
            collisionMask,
            QueryTriggerInteraction.Ignore))
        {
            actualDistance = Mathf.Max(
                0f,
                hit.distance - CameraSettings.CollisionOffset
            );
        }

        Vector3 desiredPosition =
            pivot + direction * actualDistance;

        cameraTransform.position = Vector3.SmoothDamp(
            cameraTransform.position,
            desiredPosition,
            ref Velocity,
            1f / FollowSpeed
        );

        Vector3 lookDirection = pivot - cameraTransform.position;

        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            cameraTransform.rotation = Quaternion.LookRotation(
                lookDirection,
                Vector3.up
            );
        }
    }

    /// <summary>
    /// Timeline終了時のカメラ姿勢を引き継ぐ
    /// </summary>
    public void InitializeFromCurrentPose(
        Transform target,
        Transform cameraTransform)
    {
        if (target == null || cameraTransform == null)
            return;

        Vector3 pivot = target.position + OffSet;

        Vector3 direction = cameraTransform.position - pivot;

        Distance = direction.magnitude;

        if (Distance < 0.001f)
            return;

        direction.Normalize();

        Yaw = Mathf.Atan2(
            -direction.x,
            -direction.z
        ) * Mathf.Rad2Deg;

        Pitch = Mathf.Asin(
            Mathf.Clamp(direction.y, -1f, 1f)
        ) * Mathf.Rad2Deg;

        Pitch = Mathf.Clamp(
            Pitch,
            MinPitch,
            MaxPitch
        );

        Velocity = Vector3.zero;
    }
}
