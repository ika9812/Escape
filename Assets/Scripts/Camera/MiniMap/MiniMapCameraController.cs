
using UnityEngine;
/// <summary>
/// ミニマップ用カメラ
/// </summary>
public class MinimapCameraController : MonoBehaviour
{
    [SerializeField] private Transform Player;

    [SerializeField]private float Height = 30f;

    [SerializeField] private float Front = 30f;


    //[SerializeField] private RectTransform PlayerIcon;

    private void LateUpdate()
    {
        if (Player == null) return;

        Vector3 position = Player.position;

        transform.position = new Vector3(
            position.x + Front,
            position.y + Height,
            position.z
        );

        //float rotation = -Player.eulerAngles.y;

        //PlayerIcon.localRotation =
        //    Quaternion.Euler(0f, 0f, rotation);
    }
}
