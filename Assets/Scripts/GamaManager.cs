using UnityEngine;
using UnityEngine.Playables;

enum GameState
{
    Intro,
    CountDown,
    Playing,
    End
}



public class GamaManager : MonoBehaviour
{
    public static GamaManager Instance { get; private set; }

    public bool IsPlaying;

    GameState GameState;

    [SerializeField] PlayableDirector Director;

    [Header("Camera")]
    [SerializeField]
    private GameCamera PlayerCamera;

    [Header("Gameplay")]
    [SerializeField]
    private Behaviour[] GameplayBehaviours;


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerCamera.enabled = false;

        SetGameplayEnabled(false);

        Director.stopped += OnTimelineFinished;

        Director.Play();
    }

    // Update is called once per frame
    void Update()
    {
        switch (GameState)
        {
            case GameState.Intro:
                break;
            case GameState.CountDown:
                break;
            case GameState.Playing:

                break;
            case GameState.End:
                break;
        }

    }
    private void OnTimelineFinished(PlayableDirector director)
    {
        // Timeline終了時のカメラ状態を引き継ぐ
        PlayerCamera.InitIntro();

        // 自作カメラを有効化
        PlayerCamera.enabled = true;

        // ゲームプレイ開始
        SetGameplayEnabled(true);

        Director.stopped -= OnTimelineFinished;
    }



    void SetGameplayEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in GameplayBehaviours)
        {
            if(behaviour != null)
            {
                behaviour.enabled = enabled;
            }
        }
    }

    private void OnDestroy()
    {
        if(Director != null)
        {
            Director.stopped -= OnTimelineFinished;
        }
    }
}
