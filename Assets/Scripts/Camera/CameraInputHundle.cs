using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// カメラの入力
/// </summary>
public class CameraInputHandle
{
    PlayerInput PlayerInput;

    public Vector2 CameraInput { get; private set; }
    public Vector2 ZoomInput { get; private set; }

    public CameraInputHandle(PlayerInput playerInput)
    {
        PlayerInput = playerInput;
    }
    public void CameraInputEnable()
    {
        PlayerInput.actions["Look"].performed += OnLook;
        PlayerInput.actions["Look"].canceled += OnLook;
    }
    public void CameraInputDisable()
    {
        PlayerInput.actions["Look"].performed -= OnLook;
        PlayerInput.actions["Look"].canceled -= OnLook;
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        CameraInput = context.ReadValue<Vector2>();
    }
}
