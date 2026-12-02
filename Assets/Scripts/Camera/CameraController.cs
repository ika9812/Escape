using UnityEngine;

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
        Pitch = Mathf.Clamp(Pitch,MinPitch,MaxPitch);

    }
    public void UpdateControllerCamera(Vector2 lookVector)
    {
        Yaw += lookVector.x * CameraSettings.ControllerSensitivity;
        Pitch -= lookVector.y * CameraSettings.ControllerSensitivity;
        Pitch = Mathf.Clamp(Pitch, MinPitch, MaxPitch);
    }

    public void UpdateCamera(Transform transform, LayerMask CollisionMask)
    {
        Quaternion rotation = Quaternion.Euler(Pitch, Yaw, 0);

        float actualDistance = Distance;

        Vector3 pivot = transform.position;
        Vector3 direction = rotation * Vector3.back;
        Vector3 desiredPosition = pivot + direction * Distance;
        if (Physics.SphereCast(
            pivot,
            CameraSettings.CollisionRadius,
            direction,
            out RaycastHit hit,
            Distance,
            CollisionMask,
            QueryTriggerInteraction.Ignore))
        {
            actualDistance = Mathf.Max(
                0f,
                hit.distance - CameraSettings.CollisionOffset
            );
        }

        desiredPosition = pivot + direction * actualDistance;

        transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref Velocity,
                1f / FollowSpeed
            );

        transform.rotation = Quaternion.LookRotation(
                pivot - transform.position,
                Vector3.up
            );
    }
    /// <summary>
    /// Timeline終了時の初期化
    /// </summary>
    public void InitializeFromCurrentPose(Transform target,Transform cameratransform)
    {
        if (target == null)
            return;

        Vector3 pivot = target.position;

        Vector3 direction =
            cameratransform.position - pivot;

        Distance = direction.magnitude;

        direction.Normalize();

        Yaw = Mathf.Atan2(
            direction.x,
            direction.z
        ) * Mathf.Rad2Deg;

        Pitch = Mathf.Asin(
            direction.y
        ) * Mathf.Rad2Deg;

        Pitch = Mathf.Clamp(
            Pitch,
            MinPitch,
            MaxPitch
        );

        Velocity = Vector3.zero;
    }
}
