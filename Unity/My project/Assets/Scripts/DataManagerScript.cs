using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public int difficulty;
    public int zoom;
    public int grid_size;
    public List<int> ordered_scores = new List<int>();

    public SavedColor background_colour;
    public SavedColor wall_colour;
    public SavedColor food_colour;
    public SavedColor snake_head_fill;
    public SavedColor snake_head_outline;
    public SavedColor snake_body_fill;
    public SavedColor snake_body_outline;

    public bool is_food_sprite;
    public bool is_snake_sprite;
    
    public string food_image_path;
    public string head_image_path;
    public string body_image_path;
}
[Serializable]
public struct SavedColor
{
    public float r, g, b, a;

    public SavedColor(Color color)
    {
        r = color.r;
        g = color.g;
        b = color.b;
        a = color.a;
    }

    public Color ToColor() => new Color(r, g, b, a);

    public bool IsValid =>
    IsValidChannel(r) && IsValidChannel(g) &&
    IsValidChannel(b) && IsValidChannel(a);

    private static bool IsValidChannel(float value) =>
    !float.IsNaN(value) &&
    !float.IsInfinity(value) &&
    value >= 0f &&
    value <= 1f;
}

public class DataManagerScript : MonoBehaviour
{

    public enum autopsy
    {
        RESTART,
        WALL,
        Self,
    }
    private static DataManagerScript _instance;
    [SerializeField] private GameObject start_cam_obj;
    [SerializeField] private Color _background_color;
    private static string SavePath =>
        Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Assets", "unitydata.json"));
    public static DataManagerScript Instance {get => _instance; private set => _instance = value; }
    public bool is_initialised = false;
    public int difficulty = 3;
    public int zoom = 10;
    public int grid_size = 14;
    // Scores ordered ascending
    public List<int> ordered_scores;
    public int last_game_score;
    public autopsy cause_of_death;
    private Color def_start_bg_col = new Color(0.4f, 0.4f, 0.7f);
    public bool custom_start_bg_col = false;


    // Colours
    public Color background_colour
    {
        get => _background_color;
        set
        {
            if (custom_start_bg_col)
                _background_color = value;
            else
                _background_color = def_start_bg_col;
            if (start_cam_obj != null && start_cam_obj.TryGetComponent(out Camera cam))
                cam.backgroundColor = value;
        }   
    }

    public Color wall_colour = Color.white;
    public Color food_colour = Color.red;
    public Color snake_head_fill = Color.black;
    public Color snake_head_outline = Color.white;
    public Color snake_body_fill = Color.black;
    public Color snake_body_outline = Color.white;
    public bool is_food_sprite = true;
    public bool is_snake_sprite = true;

    // Sprites

    public Sprite head_col_sprite;
    public Sprite body_col_sprite;
    public Sprite food_col_sprite;
    
    public Sprite head_sprite_sprite;
    public Sprite body_sprite_sprite;
    public Sprite food_sprite_sprite;

    // Paths

    public string food_image_path;
    public string head_image_path;
    public string body_image_path;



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
        if (_instance == this)
        {
            PushSaveData();
            _instance = null;
        } 
    }
private void PullSaveData()
    {
        ReadSaveData();

        food_col_sprite = CreateSpriteFromColours(food_colour, food_colour);
        head_col_sprite = CreateSpriteFromColours(snake_head_fill, snake_head_outline);
        body_col_sprite = CreateSpriteFromColours(snake_body_fill, snake_body_outline);

        LoadSpriteFromFilePath(food_image_path, ref food_sprite_sprite);
        LoadSpriteFromFilePath(head_image_path, ref head_sprite_sprite);
        LoadSpriteFromFilePath(body_image_path, ref body_sprite_sprite);

    }
public void PushSaveData()
    {
        ordered_scores ??= new List<int>();
        if (background_colour == null)
            background_colour = Color.deepSkyBlue;
        
        if (wall_colour == null)
            wall_colour = Color.white;
        
        if (food_colour == null)
            food_colour = Color.red;

        if (snake_head_fill == null)
            snake_head_fill = Color.black;
        
        if (snake_head_outline == null)
            snake_head_outline = Color.white;
        
        if (snake_body_fill == null)
            snake_body_fill = Color.black;
        
        if (snake_body_outline == null)
            snake_body_outline = Color.white;
        
        if (!HasSupportedImageExtension(food_image_path))
            food_image_path = "";
        if (!HasSupportedImageExtension(head_image_path))
            head_image_path = "";
        if (!HasSupportedImageExtension(body_image_path))
            body_image_path = "";
        
        WriteSaveData();
        

    }
//Give score to add to list, returns whether score is new highscore
public bool NewScore(int score)
    {
        ordered_scores.Add(score);
        ordered_scores.Sort();
        if (ordered_scores[ordered_scores.Count - 1] == score && ordered_scores[ordered_scores.Count - 2] != score) return true;
        else return false;
    }

private void WriteSaveData()
    {
        var data = new GameSaveData
        {
            difficulty = this.difficulty,
            zoom = this.zoom,
            grid_size = this.grid_size,
            ordered_scores = new List<int>(this.ordered_scores),

            background_colour = new SavedColor(this.background_colour),
            wall_colour = new SavedColor(this.wall_colour),
            food_colour = new SavedColor(this.food_colour),
            snake_head_fill = new SavedColor(this.snake_head_fill),
            snake_head_outline = new SavedColor(this.snake_head_outline),
            snake_body_fill = new SavedColor(this.snake_body_fill),
            snake_body_outline = new SavedColor(this.snake_body_outline),

            is_food_sprite = this.is_food_sprite,
            is_snake_sprite = this.is_snake_sprite,

            food_image_path = this.food_image_path,
            head_image_path = this.head_image_path,
            body_image_path = this.body_image_path,


        };

        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            print($"Data sucessfully saved to {SavePath}");
        }
        catch (IOException ex)
        {
            Debug.LogError($"Could not write savefile to {SavePath}, {ex}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Debug.LogError($"No permission to access {SavePath}, {ex}");
        }
    }

private void ReadSaveData()
    {
       if (!File.Exists(SavePath)) return;

       GameSaveData data;

       try
        {
            string json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<GameSaveData>(json);
        }
        catch (IOException ex)
        {
            Debug.LogError($"Could not read savefile at {SavePath}, {ex}");
            return;
        }
        catch (UnauthorizedAccessException ex)
        {
            Debug.LogError($"No permission to read savefile at {SavePath}, {ex}");
            return;
        }
        catch (ArgumentException ex)
        {
            Debug.LogError($"Safe file invalid, {ex}");
            return;
        } 
        if (data == null)
        {
            Debug.LogError($"Savefile has no valid data at {SavePath}");
            return;
        }

        difficulty = data.difficulty;
        zoom = data.zoom;
        grid_size = data.grid_size;
        ordered_scores = data.ordered_scores ?? new List<int>();

        background_colour = ReadColor(data.background_colour, Color.deepSkyBlue);
        wall_colour = ReadColor(data.wall_colour, Color.white);
        food_colour = ReadColor(data.food_colour, Color.red);
        snake_head_fill = ReadColor(data.snake_head_fill, Color.black);
        snake_head_outline = ReadColor(data.snake_head_outline, Color.white);
        snake_body_fill = ReadColor(data.snake_body_fill, Color.black);
        snake_body_outline = ReadColor(data.snake_body_outline, Color.white);

        is_food_sprite = data.is_food_sprite;
        is_snake_sprite = data.is_snake_sprite;

        food_image_path = data.food_image_path ?? "";
        head_image_path = data.head_image_path ?? ""; 
        body_image_path = data.body_image_path ?? "";
    }
    private static bool HasSupportedImageExtension(string path)
{
    if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        return false;

    string extension = Path.GetExtension(path);

    return extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
           extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
           extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
}
private static Color ReadColor(SavedColor saved, Color fallback)
{
    if (saved.IsValid)
        return saved.ToColor();

    Debug.LogWarning($"Invalid saved color '{nameof(saved)}'; using its default.");
    return fallback;
}

public Sprite CreateSpriteFromColours(Color fill_col, Color border_col)
    {
        int border_width = 4;
        int sprite_size = 50;

        Texture2D texture = new Texture2D(
            50, 50, TextureFormat.RGBA32, false
        );

        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[sprite_size * sprite_size];

        for (int y = 0; y < sprite_size; y++)
        {
            for (int x = 0; x < sprite_size; x++)
            {
                if (x < border_width || x >= (sprite_size - border_width) || y < border_width || y >= (sprite_size - border_width))
                {
                    pixels[(y * sprite_size) + x] = border_col;
                }
                else
                    pixels[(y*sprite_size) + x] = fill_col;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, sprite_size, sprite_size),
            new Vector2(0.5f, 0.5f),
            100f
        );
}
public bool LoadSpriteFromFilePath(string path, ref Sprite sprite)
    {
        if (!HasSupportedImageExtension(path))
            return false;
        
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

        try
        {
            if (!texture.LoadImage(File.ReadAllBytes(path)))
            {
                Destroy(texture);
                return false;
            }
        }
        catch (IOException ex)
        {
            Destroy(texture);
            Debug.LogError($"File could not be read at {path}, {ex}");
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Destroy(texture);
            Debug.LogError($"File could not be read at {path}, {ex}");
            return false;
        }

        int tex_max = Mathf.Max(texture.width, texture.height);
        sprite = Sprite.Create(
            texture,
            new Rect(0, 0, tex_max, tex_max),
            new Vector2(0.5f, 0.5f),
            100f
        );

        return true;
    }
}