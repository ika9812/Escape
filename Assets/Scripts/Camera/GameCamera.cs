using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// カメラマネージャー
/// </summary>
public class GameCamera : MonoBehaviour
{
    CameraInputHandle CameraInputHandle;
    CameraController CameraController;


    PlayerInput PlayerInput;
    [SerializeField] CameraSettings CameraSettings;
    [SerializeField, Tooltip("カメラが注視するターゲット")] private Transform LookTarget;
    [SerializeField, Tooltip("カメラのオフセット")] private Vector3 OffSet;
    [SerializeField, Tooltip("カメラとターゲットの距離")] private float Distance;

    [Header("Collision")]
    [SerializeField]private LayerMask CollisionMask;

    void Awake()
    {
        PlayerInput = GetComponent<PlayerInput>();
        CameraInputHandle = new CameraInputHandle(PlayerInput);
        CameraController = new CameraController(LookTarget, OffSet, Distance, CameraSettings);
    }

    void OnEnable()
    {
        CameraInputHandle.CameraInputEnable();
    }

    void OnDisable()
    {
        CameraInputHandle.CameraInputDisable();
    }

    void LateUpdate()
    {
        if (!GamaManager.Instance.IsPlaying) return;

        bool usingMouse = PlayerInput.actions["Look"].activeControl?.device is Mouse;

        if (usingMouse)
        {
            CameraController.UpdateMouseCamera(CameraInputHandle.CameraInput);
        }
        else
        {
            CameraController.UpdateControllerCamera(CameraInputHandle.CameraInput);
        }
        CameraController.UpdateCamera(transform, CollisionMask);

    }
    public void InitIntro()
    {
        CameraController.InitializeFromCurrentPose(LookTarget,transform);
    }
}
