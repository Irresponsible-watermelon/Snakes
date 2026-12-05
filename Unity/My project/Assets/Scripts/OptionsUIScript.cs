using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Unity.AppUI.UI;
using System.IO;
using SFB;

public class OptionsUIScript : MonoBehaviour
{
    private PanelRenderer panel_renderer;

    [SerializeField] private ColorPickerScript colour_picker;
    private int ui_version = -1;
    private DataManagerScript singleton;
    private Snake snake_script;
    private Food food_script;
    private GameCameraScript camera_script;
    private MapEdge wall_script;

    private UnityEngine.UIElements.Button close_button;
    private UnityEngine.UIElements.Button apply_button;
    private UnityEngine.UIElements.Button background_button;
    private UnityEngine.UIElements.Button wall_button;
    private UnityEngine.UIElements.Button food_button;
    private UnityEngine.UIElements.Button body_fill_button;
    private UnityEngine.UIElements.Button body_outline_button;
    private UnityEngine.UIElements.Button head_fill_button;
    private UnityEngine.UIElements.Button head_outline_button;
    private UnityEngine.UIElements.Button food_select_button;
    private UnityEngine.UIElements.SliderInt difficulty_slider;
    private UnityEngine.UIElements.SliderInt grid_input;
    private UnityEngine.UIElements.SliderInt zoom_input;
    private UnityEngine.UIElements.SliderInt food_slider;
    private UnityEngine.UIElements.SliderInt body_slider;
    private UnityEngine.UIElements.HelpBox grid_alert;
    private UnityEngine.UIElements.Button alert_button;
    private string assets_dir;
    public int difficulty;
    public int grid_size;
    public int zoom;
    private Color background_colour;
    private Color wall_colour;
    private Color food_colour;
    private Color snake_head_fill;
    private Color snake_head_outline;
    private Color snake_body_fill;
    private Color snake_body_outline;
    private bool is_food_sprite;
    private bool is_snake_sprite;

    private bool has_background_changed;
    private bool has_wall_changed;
    private bool has_food_changed;
    private bool has_head_changed;
    private bool has_body_changed;

    private bool is_game_loaded => SceneManager.GetSceneByName("Snake").isLoaded;
    // Zoom range: 5 to 40, grid size range 12 to 72

    private void Awake()
    {
        singleton = DataManagerScript.Instance;
        PullSettings();
        panel_renderer = GetComponent<PanelRenderer>();
        
        if (is_game_loaded)
            {
                snake_script = FindAnyObjectByType<Snake>();
                food_script = FindAnyObjectByType<Food>();
                camera_script = FindAnyObjectByType<GameCameraScript>();
                wall_script = FindAnyObjectByType<MapEdge>();
            }
        else
        {
            snake_script = null;
            food_script = null;
            camera_script = null;
            wall_script = null;
        }

        if (panel_renderer == null) return;

        panel_renderer.RegisterUIReloadCallback(OnUIReload);

        colour_picker = FindAnyObjectByType<ColorPickerScript>();

        if (colour_picker != null)
        {
            colour_picker.ColourAction += OnColourInvoked;
        }
    }

    void OnDestroy()
    {
        if (panel_renderer == null) return;

        panel_renderer.UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == ui_version) return;
        ui_version = version;

        DifficultyReload(root);
        ZoomReload(root);
        GridSizeReload(root);
        CloseReload(root);
        ApplyReload(root);
        AlertReload(root);
        BackgroundReload(root);
        WallsReload(root);
        FoodSpritedReload(root);
        FoodButtonReload(root);
        FoodSelectReload(root);
        SnakeSpritedReload(root);
        HeadFillReload(root);
        HeadOutlineReload(root);
        BodyFillReload(root);
        BodyOutlineReload(root);

        if (grid_alert != null) AlertButtonReload();
    }

// Input registerers
    void CloseReload(VisualElement root)
    {
        close_button = root.Q<UnityEngine.UIElements.Button>("CloseButton");
        close_button.clicked += OnClosePressed;
    }
    void ApplyReload(VisualElement root)
    {
        apply_button = root.Q<UnityEngine.UIElements.Button>("ApplyButton");
        apply_button.clicked += OnApplyPressed;
    }
    void AlertReload(VisualElement root)
    {
        grid_alert = root.Q<UnityEngine.UIElements.HelpBox>("GridAlert");
    }
    void AlertButtonReload()
    {
        alert_button = grid_alert.Q<UnityEngine.UIElements.Button>();
        alert_button.clicked += GridAlertAccept;
    }
    void DifficultyReload(VisualElement root)
    {
        if (difficulty_slider != null)
            difficulty_slider.UnregisterValueChangedCallback(OnDifficultySliderChanged);
        
        difficulty_slider = root.Q<UnityEngine.UIElements.SliderInt>("DifficultySliderInt");

        if (difficulty_slider == null)
        {
            Debug.LogError("DifficultySlider not found");
            return;
        }
        difficulty_slider.value = difficulty;
        difficulty_slider.RegisterValueChangedCallback(OnDifficultySliderChanged);
    }   
    void GridSizeReload(VisualElement root)
    {
        if (grid_input != null)
            grid_input.UnregisterValueChangedCallback(OnGridSizeChanged);

        grid_input = root.Q<UnityEngine.UIElements.SliderInt>("GridSliderInt");

        if (grid_input == null)
        {
            Debug.LogError("Grid size input not found");
            return;
        }
        grid_input.value = grid_size;
        grid_input.RegisterValueChangedCallback(OnGridSizeChanged);
        
    }
    void GridAlertAccept()
    {
        grid_alert.SetEnabled(false);
        grid_alert.visible = false;
    }
    void ZoomReload(VisualElement root)
    {
        if (zoom_input != null)
            zoom_input.UnregisterValueChangedCallback(OnZoomChanged);
        zoom_input = root.Q<UnityEngine.UIElements.SliderInt>("ZoomSliderInt");

        if (zoom_input == null)
        {
            Debug.LogError("Zoom input not found");
            return;
        }
        zoom_input.value = zoom;
        zoom_input.RegisterValueChangedCallback(OnZoomChanged);
            
    }   
    void BackgroundReload(VisualElement root)
    {
        if (background_button != null)
            background_button.clicked -= OnBackgroundPressed;
        background_button = root.Q<UnityEngine.UIElements.Button>("BackgroundColourSelectButton");

        if (background_button == null) return;

        print($"Singleton: {singleton.background_colour}, Local: {background_colour}");
        SetButtonColour(background_button, background_colour);
        background_button.clicked += OnBackgroundPressed;        
    }
    void WallsReload(VisualElement root)
    {
        if (wall_button != null)
            wall_button.clicked -= OnWallPressed;
        wall_button = root.Q<UnityEngine.UIElements.Button>("MapWallSelectButton");

        if (wall_button == null) return;

        SetButtonColour(wall_button, wall_colour);
        wall_button.clicked += OnWallPressed;
    }
    void FoodSpritedReload(VisualElement root)
    {
        if (food_slider != null)
            food_slider.UnregisterValueChangedCallback(OnFoodSliderChange);
        food_slider = root.Q<UnityEngine.UIElements.SliderInt>("IsFoodSprSliderInt");

        if (food_slider == null) return;

        if (is_food_sprite)
            food_slider.value = 1;
        else if (!is_food_sprite)
            food_slider.value = 0;
        food_slider.RegisterValueChangedCallback(OnFoodSliderChange);
    }
    void FoodButtonReload(VisualElement root)
    {
        if (food_button != null)
            food_button.clicked -= OnFoodButtonClicked;
        food_button = root.Q<UnityEngine.UIElements.Button>("FoodColourSelectButton");

        if (food_button == null) return;

        SetButtonColour(food_button, food_colour);
        food_button.clicked += OnFoodButtonClicked;
    }
    void FoodSelectReload(VisualElement root)
    {
        if (food_select_button != null)
            food_select_button.clicked -= OnFoodSelectClicked;
        food_select_button = root.Q<UnityEngine.UIElements.Button>("FoodSpriteSelectButton");

        if (food_select_button == null) return;

        food_select_button.clicked += OnFoodSelectClicked;
    }
    void SnakeSpritedReload(VisualElement root)
    {
        if (body_slider != null)
            body_slider.UnregisterValueChangedCallback(OnBodySliderChange);
        body_slider = root.Q<UnityEngine.UIElements.SliderInt>("IsSnakeSprSliderInt");

        if (body_slider == null) return;

        if (is_snake_sprite)
            body_slider.value = 1;
        else if (!is_snake_sprite)
            body_slider.value = 0;
        body_slider.RegisterValueChangedCallback(OnBodySliderChange);
    }
    void HeadFillReload(VisualElement root)
    {
        if (head_fill_button != null)
            head_fill_button.clicked -= OnHeadFillClicked;
        head_fill_button = root.Q<UnityEngine.UIElements.Button>("HeadFillSelectButton");

        if (head_fill_button == null) return;

        SetButtonColour(head_fill_button, snake_head_fill);
        head_fill_button.clicked += OnHeadFillClicked;
    }
    void HeadOutlineReload(VisualElement root)
    {
        if (head_outline_button != null)
            head_outline_button.clicked -= OnHeadOutlineClicked;
        head_outline_button = root.Q<UnityEngine.UIElements.Button>("HeadOutlineSelectButton");

        if (head_outline_button == null) return;

        SetButtonColour(head_outline_button, snake_head_outline);
        head_outline_button.clicked += OnHeadOutlineClicked;
    }
    void BodyFillReload(VisualElement root)
    {
        if (body_fill_button != null)
            body_fill_button.clicked -= OnBodyFillClicked;
        body_fill_button = root.Q<UnityEngine.UIElements.Button>("BodyFillSelectButton");

        if (body_fill_button == null) return;

        SetButtonColour(body_fill_button, snake_body_fill);
        body_fill_button.clicked += OnBodyFillClicked;
    }
    void BodyOutlineReload(VisualElement root)
    {
        if (body_outline_button != null)
            body_outline_button.clicked -= OnBodyOutlineClicked;
        body_outline_button = root.Q<UnityEngine.UIElements.Button>("BodyOutlineSelectButton");

        if (body_outline_button == null) return;

        SetButtonColour(body_outline_button, snake_body_outline);
        body_outline_button.clicked += OnBodyOutlineClicked;
    }


    // Input handlers
    void OnClosePressed()
    {
        PushSettings();
        SceneManager.UnloadSceneAsync("Options");
    }
    void OnDifficultySliderChanged(ChangeEvent<int> eventData)
    {
        difficulty = eventData.newValue;   
    }
    void OnGridSizeChanged(ChangeEvent<int> eventData)
    {
        int grid_in = ((eventData.newValue + 1) / 2) * 2;
        if (snake_script != null)
        {
            if (IsSnakeInBox(grid_in))
            {   
                grid_size = grid_in;
                grid_input.SetValueWithoutNotify(grid_size);
            }
            else
            {
                grid_input.SetValueWithoutNotify(grid_size);
                if (grid_alert != null)
                {
                    grid_alert.text = "Invalid Grid Size - New grid size must not leave snake outside of grid";
                    grid_alert.SetEnabled(true);
                    grid_alert.visible = true;
                }

            }
        }
        else grid_size = grid_in;
        GridZoomSync(grid_size, true);

    }
    void OnZoomChanged(ChangeEvent<int> eventData)
    {
        zoom = eventData.newValue;
        GridZoomSync(zoom, false);
    }
    void OnBackgroundPressed()
    {
        colour_picker.OpenColourPicker(background_colour, ColorPickerScript.colourTarget.BACKGROUND);
    }
    void OnWallPressed()
    {
        colour_picker.OpenColourPicker(wall_colour, ColorPickerScript.colourTarget.GAME_BORDER);
    }
    void OnFoodSliderChange(ChangeEvent<int> eventData)
    {
        int i = eventData.newValue;

        if (i == 0)
            is_food_sprite = false;
        else if (i == 1)
            is_food_sprite = true;
    }
    void OnFoodButtonClicked()
    {
        colour_picker.OpenColourPicker(food_colour, ColorPickerScript.colourTarget.FOOD_FILL);
    }
    void OnFoodSelectClicked()
    {   
        var filters = new[]
        {
            new ExtensionFilter("Images", "png", "jpg", "jpeg")
        };

        var paths = StandaloneFileBrowser.OpenFilePanel(
            "Choose food image",
            assets_dir + "/Apple sprites",
            filters,
            false);

        Texture2D texture = null;
        
        if (paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
            return;

        try
        {
            texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!texture.LoadImage(File.ReadAllBytes(paths[0])))
            {
                Destroy(texture);
                if (grid_alert != null)
                {
                    grid_alert.text = "Invalid Sprite - Ensure it is a valid image and that the game has access to it";
                    grid_alert.SetEnabled(true);
                    grid_alert.visible = true;
                }
                return;
            }

            int max_dim = Mathf.Max(texture.width, texture.height);
            float pixels_per_unit = max_dim / 1;

            singleton.food_sprite_sprite = Sprite.Create(
                texture,
                new Rect(0, 0, max_dim, max_dim),
                new Vector2(0.5f, 0.5f),
                pixels_per_unit
            );

            food_script.FoodSpriteRefresh();
        }
        catch (IOException)
        {
            if (texture != null) Destroy(texture);
            if (grid_alert != null)
            {
                grid_alert.text = "Invalid Sprite - Ensure it is a valid image and that the game has access to it";
                grid_alert.SetEnabled(true);
                grid_alert.visible = true;
            }
        }
        catch (System.UnauthorizedAccessException)
        {
            if (texture != null) Destroy(texture);
            if (grid_alert != null)
            {
                grid_alert.text = "Invalid Sprite - Ensure it is a valid image and that the game has access to it";
                grid_alert.SetEnabled(true);
                grid_alert.visible = true;
            }
        }
    }
    void OnBodySliderChange(ChangeEvent<int> eventData)
    {
        int i = eventData.newValue;

        if (i == 0)
            is_snake_sprite = false;
        else if (i == 1)
            is_snake_sprite = true;
    }
    void OnHeadFillClicked()
    {
        colour_picker.OpenColourPicker(snake_head_fill, ColorPickerScript.colourTarget.HEAD_FILL);
    }
    void OnHeadOutlineClicked()
    {
        colour_picker.OpenColourPicker(snake_head_outline, ColorPickerScript.colourTarget.HEAD_BORDER);
    }
    void OnBodyFillClicked()
    {
        colour_picker.OpenColourPicker(snake_body_fill, ColorPickerScript.colourTarget.BODY_FILL);
    }
    void OnBodyOutlineClicked()
    {
        colour_picker.OpenColourPicker(snake_body_outline, ColorPickerScript.colourTarget.BODY_BORDER);
    }

    void OnApplyPressed()
    {
        if (has_food_changed)
        {
            CreateFoodSpriteFromColor();
        }
        if (has_head_changed)
        {
            CreateHeadSpriteFromColour();
        }
        if (has_body_changed)
        {
            CreateBodySpriteFromColour();
        }
        PushSettings();
        if (is_game_loaded)
        {
            if (has_wall_changed) wall_script.RefreshWallColours();
            if (has_background_changed) camera_script.BackgroundColourRefresh();
            if (has_food_changed) food_script.FoodSpriteRefresh();
            if (has_head_changed) snake_script.HeadTexRefresh();
            if (has_body_changed) snake_script.BodyTexRefresh();
        }
    }

    // Other functions
    void OnColourInvoked(Color colour, ColorPickerScript.colourTarget target)
    {
        if(target == ColorPickerScript.colourTarget.BACKGROUND && colour != background_colour)
        {
            has_background_changed = true;
            background_colour = colour;
            SetButtonColour(background_button, background_colour);
        }
        else if (target == ColorPickerScript.colourTarget.GAME_BORDER && colour != wall_colour)
        {
            has_wall_changed = true;
            wall_colour = colour;
            SetButtonColour(wall_button, wall_colour);
        }
        else if (target == ColorPickerScript.colourTarget.FOOD_FILL && colour != food_colour)
        {
            has_food_changed = true;
            food_colour = colour;
            SetButtonColour(food_button, food_colour);
        }
        else if (target == ColorPickerScript.colourTarget.HEAD_FILL && colour != snake_head_fill)
        {
            has_head_changed = true;
            snake_head_fill = colour;
            SetButtonColour(head_fill_button, snake_head_fill);
        }
        else if (target == ColorPickerScript.colourTarget.HEAD_BORDER && colour != snake_head_outline)
        {
            has_head_changed = true;
            snake_head_outline = colour;
            SetButtonColour(head_outline_button, snake_head_outline);
        }
        else if (target == ColorPickerScript.colourTarget.BODY_FILL && colour != snake_body_fill)
        {
            has_body_changed = true;
            snake_body_fill = colour;
            SetButtonColour(body_fill_button, snake_body_fill);
        }
        else if (target == ColorPickerScript.colourTarget.BODY_BORDER && colour != snake_body_outline)
        {
            has_body_changed = true;
            snake_body_outline = colour;
            SetButtonColour(body_outline_button, snake_body_outline);
        }
        print($"Colour Selected: {colour}, Target: {target}");
    }   
    void PushSettings()
    {
        singleton.difficulty = difficulty;
        singleton.grid_size = grid_size;
        singleton.zoom = zoom;
        singleton.background_colour = background_colour;
        singleton.wall_colour = wall_colour;
        singleton.is_food_sprite = is_food_sprite;
        singleton.food_colour = food_colour;
        singleton.is_snake_sprite = is_snake_sprite;
        singleton.snake_head_fill = snake_head_fill;
        singleton.snake_head_outline = snake_head_outline;
        singleton.snake_body_fill = snake_body_fill;
        singleton.snake_body_outline = snake_body_outline;

        singleton.PushSaveData();
    }
    void PullSettings()
    {
        difficulty = singleton.difficulty;
        if (difficulty_slider != null)
            difficulty_slider.value = difficulty;
        zoom = singleton.zoom;
        if (zoom_input != null)
            zoom_input.value = zoom;
        grid_size = singleton.grid_size;
        if (grid_input != null)
            grid_input.value = grid_size;
        background_colour = singleton.background_colour;
        if (background_button != null)
            SetButtonColour(background_button, background_colour);
        wall_colour = singleton.wall_colour;
        if (wall_button != null)
            SetButtonColour(wall_button, wall_colour);
        is_food_sprite = singleton.is_food_sprite;
        if (food_slider != null)
        {
            if (is_food_sprite)
                food_slider.value = 1;
            else if (!is_food_sprite)
                food_slider.value = 0;
        }
        food_colour = singleton.food_colour;
        if (food_button != null)
            SetButtonColour(food_button, food_colour);
        is_snake_sprite = singleton.is_snake_sprite;
        if (body_slider != null)
        {
            if (is_snake_sprite)
                body_slider.value = 1;
            if (!is_snake_sprite)
                body_slider.value = 0;
        }
        snake_head_fill = singleton.snake_head_fill;
        if(head_fill_button != null)
            SetButtonColour(head_fill_button, snake_head_fill);
        snake_head_outline = singleton.snake_head_outline;
        if (head_outline_button != null)
            SetButtonColour(head_outline_button, snake_head_outline);
        snake_body_fill = singleton.snake_body_fill;
        if (body_fill_button != null)
            SetButtonColour(body_fill_button, snake_body_fill);
        snake_body_outline = singleton.snake_body_outline;
        if (body_outline_button != null)
            SetButtonColour(body_outline_button, snake_body_outline);
    }
    void GridZoomSync(int value_in, bool is_grid_in)
    {
        if (is_grid_in)
        {
            int new_grid_value = value_in;
            int min_zoom_value = (new_grid_value + 2) / 2;
            if (zoom < min_zoom_value)
            {
                zoom_input.value = min_zoom_value;
            } 
        }
        else
        {
            int new_zoom_value = value_in;
            int max_grid_value = (new_zoom_value * 2) - 2;
            if (grid_size > max_grid_value)
            {
                grid_input.value = max_grid_value;
            }
        }
        
    }
    bool IsSnakeInBox(int grid_in)
    {
        float min = 0 - ((grid_in - 1f) / 2f);
        float max = 0 + ((grid_in - 1f) / 2f);
 
        for (int i = 0; i < snake_script.body_parts.Count; i++)
        {
            float x = snake_script.body_parts[i].transform.position.x;
            float y = snake_script.body_parts[i].transform.position.y;

            if (x < min || x > max || y < min || y > max)
                return false;
        }
        return true;
    }
    void SetButtonColour(UnityEngine.UIElements.Button button, Color color)
    {
        button.style.backgroundColor = color;
    }
    void CreateBodySpriteFromColour()
    {
        singleton.body_col_sprite = CreateSpriteFromColours(snake_body_fill, snake_body_outline);
    }
    void CreateHeadSpriteFromColour()
    {
        singleton.head_col_sprite = CreateSpriteFromColours(snake_head_fill, snake_head_outline);
    }
    void CreateFoodSpriteFromColor()
    {
        Texture2D texture = new Texture2D(
            1, 1, TextureFormat.RGBA32, false
        );
        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixel = new Color[1];
        pixel[0] = food_colour;

        texture.SetPixels(pixel);
        texture.Apply();

        singleton.food_col_sprite = Sprite.Create(
            texture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            2f
        );

    }
    Sprite CreateSpriteFromColours(Color fill_col, Color border_col)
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
}