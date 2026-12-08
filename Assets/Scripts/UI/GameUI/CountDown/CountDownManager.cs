using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;

/// <summary>
/// カウントダウンの計算からUI表示まで
/// </summary>
public class CountDownManager
{

    private TextMeshProUGUI CountDownText;


    public event Action<int> OnCountDownUpdated;
    public event Action OnCountDownFinished;

    public CountDownManager(TextMeshProUGUI countDownText)
    {
        CountDownText = countDownText;
    }

    public void SetEvents()
    {
        OnCountDownUpdated += UpdateCountDownText;
        OnCountDownFinished += GameStart;

    }

    public void ClearEvents()
    {
        OnCountDownUpdated -= UpdateCountDownText;
        OnCountDownFinished -= GameStart;
    }

    

    /// <summary>
    /// カウントダウン処理
    /// </summary>
    /// <returns></returns>
    async public UniTask StartCountDown()
    {
        for (int i = 3; i > 0; i--)
        {
            OnCountDownUpdated?.Invoke(i); // カウントダウン更新時にイベントを発行
            await UniTask.Delay(1000); // 1秒待機
        }

        OnCountDownFinished?.Invoke(); // カウントダウン終了時にイベントを発行
    }

    /// <summary>
    /// U)Iのカウントダウンテキストを更新する
    /// </summary>
    /// <param name="count"></param>
    void UpdateCountDownText(int count)
    {
        CountDownText.text = count.ToString();
    }
    /// <summary>
    /// カウントダウン終了時に呼び出す
    /// </summary>
    void GameStart()
    {
        CountDownText.text = "Game Start!";


        FalseCountDownText().Forget();
    }
    /// <summary>
    /// カウントダウンテキストの非表示
    /// </summary>
    /// <returns></returns>
    async UniTaskVoid FalseCountDownText()
    {
        await UniTask.Delay(1000);
        CountDownText.enabled = false;
        GamaManager.Instance.ChangeState(GameState.Playing);

    }
}
