using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DataManagerScript : MonoBehaviour
{
    public enum autopsy
    {
        RESTART,
        WALL,
        Self,
    }
    private static DataManagerScript _instance;
    public static DataManagerScript Instance {get => _instance; private set => _instance = value; }
    public bool is_initialised = false;
    public int difficulty = 3;
    public int zoom = 10;
    public int grid_size = 14;
    // Scores ordered ascending
    public List<int> ordered_scores;
    public int last_game_score;
    public autopsy cause_of_death;

    // Colours
    public Color background_colour = Color.deepSkyBlue;
    public Color wall_colour = Color.white;
    public Color food_colour = Color.red;
    public Color snake_head_fill = Color.black;
    public Color snake_head_outline = Color.white;
    public Color snake_body_fill = Color.black;
    public Color snake_body_outline = Color.white;
    public bool is_food_sprite;
    public bool is_snake_sprite;

    // Sprites

    public Sprite head_col_sprite;
    public Sprite body_col_sprite;
    public Sprite food_col_sprite;
    
    public Sprite head_sprite_sprite;
    public Sprite body_sprite_sprite;
    public Sprite food_sprite_sprite;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        PullSaveData();
        is_initialised = true;
        DontDestroyOnLoad(gameObject);
    }

private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }
private void PullSaveData()
    {
        
    }
public void PushSaveData()
    {
        
    }
//Give score to add to list, returns whether score is new highscore
public bool NewScore(int score)
    {
        ordered_scores.Add(score);
        ordered_scores.Sort();
        if (ordered_scores[ordered_scores.Count - 1] == score && ordered_scores[ordered_scores.Count - 2] != score) return true;
        else return false;
    }
}