using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class GameManagerScript : MonoBehaviour
{
    private static GameManagerScript _instance;
    public static GameManagerScript Instance { get => _instance; private set => _instance = value; }
    public int score {get; private set;} = 0;
    public int difficulty => DataManagerScript.Instance.difficulty;
    private float base_cps;
    public float true_cps {get; private set;} = 1.0f;
    private float cps_inc;
    public bool is_paused =>
        SceneManager.GetSceneByName("Pause").isLoaded;
    public bool is_options =>
        SceneManager.GetSceneByName("Options").isLoaded;
    public bool is_dying_started = false;
    public bool is_dying_finished = false;
private void Awake()
{
    Debug.Log("START BEGIN");
    Instance = this;
    DifficultyCalculator();
    true_cps = base_cps;
    Debug.Log("START END");
}
private void Update()
    {
        if (!is_options)
            key_inputs();
    }
    public void SurvivalScore()
    {
        score += Mathf.RoundToInt(Mathf.Max(1, difficulty * 2));
    }

    public void FoodScoreCPS()
    {
        score += Mathf.RoundToInt(Mathf.Max(100, (difficulty * 2) + (true_cps * 50) ));
        true_cps += cps_inc;
    }
    private void DeathScore()
    {
        score += (int)(true_cps * 300);
    }
    public void OpenPauseMenu()
    {
        if (is_paused) return;
        else SceneManager.LoadSceneAsync("Pause", LoadSceneMode.Additive);    
    }
    public void ClosePauseMenu()
    {
        if (!is_paused) return;
        else 
        {
            SceneManager.UnloadSceneAsync("Pause");
            if (is_options) SceneManager.UnloadSceneAsync("Options");
        }
    }
    private void key_inputs()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (!is_paused ) OpenPauseMenu();
            else ClosePauseMenu();
        }
    }
    public void OnDeath()
    {
        is_dying_started = true;
        DeathScore();
        DataManagerScript.Instance.last_game_score = score;
        ClosePauseMenu();
        SceneManager.LoadSceneAsync("Death", LoadSceneMode.Additive);
        is_dying_finished = true;
        this.enabled = false;

    }
    private void DifficultyCalculator()
    {
        switch (difficulty)
        {
            case 0:
                base_cps = 1;
                cps_inc = 0;
                break;
            case 1:
                base_cps = 1;
                cps_inc = 0.01f;
                break;
            case 2:
                base_cps = 1.5f;
                cps_inc = 0.01f;
                break;
            case 3:
                base_cps = 1.5f;
                cps_inc = 0.025f;
                break;
            case 4:
                base_cps = 1.5f;
                cps_inc = 0.04f;
                break;
            case 5:
                base_cps = 2f;
                cps_inc = 0.05f;
                break;
            case 6:
                base_cps = 2f;
                cps_inc = 0.075f;
                break;
            case 7:
                base_cps = 3;
                cps_inc = 0.075f;
                break;
            case 8:
                base_cps = 5;
                cps_inc = 0.1f;
                break;
            case 9:
                base_cps = 6;
                cps_inc = 0.1f;
                break;
            case 10:
                base_cps = 7;
                cps_inc = 0.2f;
                break;
        }
    }
}
