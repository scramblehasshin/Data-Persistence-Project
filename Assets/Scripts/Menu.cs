using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public InputField nameInputField;
    public void OnNameInputEnd(string inputText)
    {
        if (DataManager.Instance != null)
        {
            DataManager.Instance.playerName = inputText;
            Debug.Log($"プレイヤー名を保存: {inputText}");
        }
        else
        {
            Debug.LogError("OnNameInputEnd: MainManager.Instanceがnullです！");
        }
    }
    public void StartButton()
    {

        SceneManager.LoadScene(1);
    }
    public void ExitButton()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(); // original code to quit Unity player
#endif
    }
}
