using UnityEngine;  
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class StartMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("Settings")]
    [SerializeField] private string mainSceneName = "main";

    private void Start()
    {
        startButton.onClick.AddListener(OnStartButtonClicked);
        quitButton.onClick.AddListener(OnQuitButtonClicked);

        if (string.IsNullOrEmpty(playerNameInput.text))
        {
            playerNameInput.text = "Player";
        }
    }

    public void OnStartButtonClicked()
    {
        GameDataManager.Instance.PlayerName = playerNameInput.text;
        SceneManager.LoadScene(mainSceneName);
    }

    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }

}
