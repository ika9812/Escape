using TMPro;
using UnityEngine;

/// <summary>
/// ゲームでのステート
/// </summary>
public enum GameState
{
    Intro,
    CountDown,
    Playing,
    End
}



public class GamaManager : MonoBehaviour
{
    public static GamaManager Instance { get; private set; }

    CountDownManager CountDownManager;

    [SerializeField]TextMeshProUGUI CountDownText;

    public bool IsPlaying;

    public GameState CurrentState { get; private set; }

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        CountDownManager = new CountDownManager(CountDownText);
    }

    void OnEnable()
    {
        CountDownManager.SetEvents();
    }

    void OnDisable()
    {
        CountDownManager.ClearEvents();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        //実際はイントロを実行
        ChangeState(GameState.CountDown);

    }


    async public void ChangeState(GameState newState)
    {
        if(CurrentState == newState) return;

        CurrentState = newState;

        switch (CurrentState)
        {
            case GameState.Intro:
                break;
            case GameState.CountDown:
                await CountDownManager.StartCountDown();
                break;
            case GameState.Playing:
                IsPlaying = true;
                break;
            case GameState.End:
                IsPlaying = false;
                break;
        }

    }
}
