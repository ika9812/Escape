using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ステージ選択用ボタンとシーン名
/// </summary>
[System.Serializable]
 struct StageData
{
    public string SceneName;
    public Button StageButton;
}
/// <summary>
/// ステージ選択用クラス
/// </summary>
public class StageSelect : MonoBehaviour
{
    [SerializeField] StageData[] StageDatas;

    private void OnEnable()
    {
        for (int i = 0; i < StageDatas.Length; i++)
        {
            StageData stageData = StageDatas[i];
            stageData.StageButton.onClick.AddListener(() => SceneManager.LoadScene(stageData.SceneName));
        }
    }

    void OnDisable()
    {
        for (int i = 0; i < StageDatas.Length; i++)
        {
            StageDatas[i].StageButton.onClick.RemoveAllListeners();
        }
    }

}
