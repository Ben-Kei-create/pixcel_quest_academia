
using UnityEngine;
using UnityEngine.SceneManagement;
using DataModels;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Hero CurrentHero { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        // Load game data or initialize new game
        LoadGameData();
        // For now, let's create a dummy hero if none exists
        if (CurrentHero == null)
        {
            CurrentHero = new Hero { HeroName = "勇者", Level = 1, Experience = 0, EquippedWeapon = "木刀" };
        }
        SceneManager.LoadScene("TitleScene");
    }

    public void StartGame()
    {
        // Transition to the main game scene (e.g., DungeonSelectionScene)
        Debug.Log("Starting game...");
        // SceneManager.LoadScene("DungeonSelectionScene"); // To be created later
    }

    private void LoadGameData()
    {
        // Implement data loading (e.g., from PlayerPrefs or a save file)
        Debug.Log("Loading game data...");
    }

    public void SaveGameData()
    {
        // Implement data saving
        Debug.Log("Saving game data...");
    }
}
