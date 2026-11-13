using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace VirtualOnRevived.UI
{
    /// <summary>
    /// Controls the Main Menu navigation, controller focus, and safe scene transitions.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button trainingButton;
        [SerializeField] private Button mechHangarButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private TextMeshProUGUI statusText;

        [Header("Scene Navigation")]
        [SerializeField] private string selectionSceneName = "SelectionScene";

        private void Start()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
                if (EventSystem.current != null)
                {
                    EventSystem.current.SetSelectedGameObject(playButton.gameObject);
                }
            }

            if (trainingButton != null) trainingButton.onClick.AddListener(OnTrainingClicked);
            if (mechHangarButton != null) mechHangarButton.onClick.AddListener(OnMechHangarClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);

            SetStatus(string.Empty);
        }

        private void OnDestroy()
        {
            if (playButton != null) playButton.onClick.RemoveListener(OnPlayClicked);
            if (trainingButton != null) trainingButton.onClick.RemoveListener(OnTrainingClicked);
            if (mechHangarButton != null) mechHangarButton.onClick.RemoveListener(OnMechHangarClicked);
            if (settingsButton != null) settingsButton.onClick.RemoveListener(OnSettingsClicked);
            if (quitButton != null) quitButton.onClick.RemoveListener(OnQuitClicked);
        }

        private void OnPlayClicked()
        {
            if (Application.CanStreamedLevelBeLoaded(selectionSceneName))
            {
                SceneManager.LoadScene(selectionSceneName);
                return;
            }

            SetStatus($"SCENE '{selectionSceneName}' NOT IN BUILD SETTINGS");
        }

        private void OnTrainingClicked() => SetStatus("TRAINING MODE — SCENE NOT YET AVAILABLE");

        private void OnMechHangarClicked() => SetStatus("MECH HANGAR — SCENE NOT YET AVAILABLE");

        private void OnSettingsClicked() => SetStatus("SETTINGS — PANEL NOT YET AVAILABLE");

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private void OnQuitClicked()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
