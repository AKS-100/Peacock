using UnityEngine;
using UnityEngine.SceneManagement;
using Peacock.Utilities;

namespace Peacock.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Cutscene,
        GameOver
    }

    /// <summary>
    /// Central authority over game state. Persists across all scenes.
    /// Other systems query CurrentState or subscribe to GameStateChangedEvent.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("Scene Names")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        public GameState CurrentState { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            // Start in playing state if not in main menu
            ChangeState(GameState.Playing);
        }

        // ── State Management ───────────────────────────────────────────────────

        public void ChangeState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;

            switch (newState)
            {
                case GameState.Playing:
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    break;
                case GameState.Cutscene:
                    Time.timeScale = 1f; // Cutscenes run in real time
                    break;
            }

            EventBus.Publish(new GameStateChangedEvent { NewState = newState });
        }

        public void PauseGame()  => ChangeState(GameState.Paused);
        public void ResumeGame() => ChangeState(GameState.Playing);

        public bool IsPlaying  => CurrentState == GameState.Playing;
        public bool IsPaused   => CurrentState == GameState.Paused;

        // ── Scene Loading ──────────────────────────────────────────────────────

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_mainMenuScene);
        }

        public void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // ── Application ───────────────────────────────────────────────────────

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
