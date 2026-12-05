using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class ColorPickerScript : MonoBehaviour
{
    public enum colourTarget
    {
        BACKGROUND,
        GAME_BORDER,
        FOOD_FILL,
        HEAD_BORDER,
        HEAD_FILL,
        BODY_BORDER,
        BODY_FILL,
    }

    private PanelRenderer panel_renderer;

    private VisualElement colour_pre_rect;
    private VisualElement SV_area;
    private VisualElement SV_cursor;
    private VisualElement hue_area;
    private VisualElement hue_cursor;
    private Button apply_button;
    private Button cancel_button;
    private TextField hex_field;

    private float hue = 0f;
    private float saturation = 1f;
    private float value = 1f;

    private Color prev_colour;
    public Color new_color {get; private set; }
    public colourTarget colour_target { get; private set; }
    public System.Action<Color, colourTarget> ColourAction;
    private Vector2 sv_vect;
    private Vector2 hue_vect;
    private int hue_func_height => Mathf.FloorToInt(hue_vect.y - hue_cursor_vect.y);
    private int hue_height => (int)hue_vect.y;
    private int hue_pad_height => (int)hue_cursor_vect.y / 2;
    private Vector2 sv_cursor_vect;
    private Vector2 hue_cursor_vect;
    private Texture2D sv_texture;
    private Texture2D hue_texture; 
    private bool is_ui_ready = false;

    private int ui_version = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        panel_renderer = GetComponent<PanelRenderer>();

        if (panel_renderer == null ) return;

        panel_renderer.RegisterUIReloadCallback(OnUIReload);

        CloseColourPicker();
    }

    void OnDestroy()
    {   
        GeometryWipe();
        InputUnestablish();
        UIUnestablish();

        if (panel_renderer == null) return;

        panel_renderer.UnregisterUIReloadCallback(OnUIReload);

        if (sv_texture != null) Destroy(sv_texture);
        if (hue_texture != null) Destroy(hue_texture);
    }

    public void OpenColourPicker(Color initial_colour, colourTarget target)
    {   
        gameObject.SetActive(true);
        ColourInitialise(initial_colour, target);
        print("Open Colour Picker called");
    }
    public void CloseColourPicker()
    {
        gameObject.SetActive(false);
    }
    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (ui_version == version) return;
        ui_version = version;
        
        GeometryWipe();
        InputUnestablish();
        UIUnestablish();

        bool is_ui_established = UIEstablish(root);
        if (!is_ui_established) return;

        InputEstablish();

        bool is_geometry_established = GeometryPull();
        if (!is_geometry_established)
            SV_area.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        else FinishUIReload();
       
    }
    void FinishUIReload()
    {
        MakeHueTex();
        MakeSVTex();


        hue_area.style.backgroundImage = new StyleBackground(hue_texture);
        SV_area.style.backgroundImage = new StyleBackground(sv_texture);

        SetColourPrev();

        is_ui_ready = true;
    }
    private bool UIEstablish(VisualElement root)
    {
        colour_pre_rect = root.Q<VisualElement>("ColourRect");
        SV_area = root.Q<VisualElement>("SVElement");
        SV_cursor = root.Q<VisualElement>("SVCursor");
        hue_area = root.Q<VisualElement>("HueElement");
        hue_cursor = root.Q<VisualElement>("HueCursor");
        hex_field = root.Q<TextField>("HexField");
        apply_button = root.Q<Button>("ApplyButton");
        cancel_button = root.Q<Button>("CancelButton");
        if (colour_pre_rect == null || SV_area == null || SV_cursor == null || hue_area == null || hue_cursor == null || hex_field == null || apply_button == null || cancel_button == null)
            return false;
        else return true;
    }
    void InputEstablish()
    {
        hue_area.RegisterCallback<PointerDownEvent>(OnHueDown);
        hue_area.RegisterCallback<PointerMoveEvent>(OnHueMove);
        hue_area.RegisterCallback<PointerUpEvent>(OnHueUp);

        SV_area.RegisterCallback<PointerDownEvent>(OnSVDown);
        SV_area.RegisterCallback<PointerMoveEvent>(OnSVMove);
        SV_area.RegisterCallback<PointerUpEvent>(OnSVUp);

        hex_field.RegisterValueChangedCallback(OnHexFieldChange);

        apply_button.clicked += OnApply;
        cancel_button.clicked += OnCancel;


    }
    void UIUnestablish()
    {
        colour_pre_rect = null;
        SV_area = null;
        SV_cursor = null;
        hue_area = null;
        hue_cursor = null;
        hex_field = null;
        apply_button = null;
        cancel_button = null;

        is_ui_ready = false;
    }
    void InputUnestablish()
    {
        if (hue_area != null) hue_area.UnregisterAllRemovableCallbacks();
        if (SV_area != null) SV_area.UnregisterAllRemovableCallbacks();
        if (hex_field != null) hex_field.UnregisterAllRemovableCallbacks();

        if (apply_button != null) apply_button.clicked -= OnApply;
        if (cancel_button != null) cancel_button.clicked -= OnCancel;
    }
    void GeometryWipe()
    {
        sv_vect = Vector2.zero;
        hue_vect = Vector2.zero;

        sv_cursor_vect = Vector2.zero;
        hue_cursor_vect = Vector2.zero;
    }
    private bool GeometryPull()
    {
        sv_vect = SV_area.layout.size;
        hue_vect = hue_area.layout.size;

        sv_cursor_vect = SV_cursor.layout.size;
        hue_cursor_vect = hue_cursor.layout.size;

        if (!HasUsableDimension(sv_vect.x) || !HasUsableDimension(sv_vect.y) || !HasUsableDimension(hue_vect.x) || !HasUsableDimension(hue_vect.y) || !HasUsableDimension(sv_cursor_vect.x) || !HasUsableDimension(sv_cursor_vect.y) || !HasUsableDimension(hue_cursor_vect.x) || !HasUsableDimension(hue_cursor_vect.y))
            return false;
        else return true;
    }
    void OnGeometryChanged(GeometryChangedEvent evnt)
    {
        if (!GeometryPull()) return;
        else
        {
            SV_area.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            FinishUIReload();   
        }
    }
    private static bool HasUsableDimension(float size)
{
    return !float.IsNaN(size)
        && !float.IsInfinity(size)
        && Mathf.FloorToInt(size) > 1;
}
    public void ColourInitialise(Color initial_colour, colourTarget target)
    {
        new_color = prev_colour = initial_colour;
        colour_target = target;

        Color.RGBToHSV(initial_colour, out hue, out saturation, out value);

        if (is_ui_ready)
        {
          MakeSVTex();
          SV_area.style.backgroundImage = new StyleBackground(sv_texture);
          SetColourPrev();
          hex_field.SetValueWithoutNotify(ColorUtility.ToHtmlStringRGB(initial_colour));  
        } 
    }
    private void MakeHueTex()
    {   
        if (hue_texture != null) Destroy(hue_texture);
        int height = hue_height;

        int func_height = hue_func_height;
        int pad_height = hue_pad_height;

        hue_texture = new Texture2D(
            1, height,
            textureFormat: TextureFormat.RGBA32,
            false);

        hue_texture.wrapMode = TextureWrapMode.Clamp;

        Color[] func_pixels = new Color[func_height];

        for (int i = 0; i < func_height; i++)
        {
            float h = 1f - ((float)i / (func_height - 1f));

            func_pixels[i] = Color.HSVToRGB(h, 1f, 1f);
        }
        Color[] disp_pixels = new Color[height];

        for (int i = 0; i < height; i++)
        {   
            int func_index = i - pad_height;
            if (func_index < 0)
            {
                disp_pixels[i] = func_pixels[0];
            }
            else if (func_index >= func_height)
            {
                disp_pixels[i] = func_pixels[^1];
            }
            else
            {
                disp_pixels[i] = func_pixels[func_index];
            }
        }
        
        
        hue_texture.SetPixels(disp_pixels);
        hue_texture.Apply();
    }

    private void MakeSVTex()
    {   
        if (sv_texture != null) Destroy(sv_texture);
        int width = Mathf.FloorToInt(sv_vect.x);
        int height = Mathf.FloorToInt(sv_vect.y);
        
        sv_texture = new Texture2D(
            width, height,
            textureFormat: TextureFormat.RGBA32,
            false);
    
        sv_texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float s = (float)x / (width - 1f);
                float v = (float)y / (height - 1f);

                pixels[(y * width) + x ] = Color.HSVToRGB(hue, s, v);
            }
        }

        sv_texture.SetPixels(pixels);
        sv_texture.Apply();
    }

    private void SetColourPrev()
    {
        new_color = Color.HSVToRGB(hue, saturation, value);
        colour_pre_rect.style.backgroundColor = new_color;

        float SV_x = saturation * sv_vect.x;
        float SV_y = (1f - value) * sv_vect.y;

        float hue_y = hue * hue_func_height;

        SV_cursor.style.left = SV_x - (sv_cursor_vect.x / 2f);
        SV_cursor.style.top = SV_y - (sv_cursor_vect.y / 2f); 

        hue_cursor.style.top = hue_y;

        hex_field.SetValueWithoutNotify(ColorUtility.ToHtmlStringRGB(new_color));

    }
    // Button handlers
    private void OnApply()
    {
        ApplyColour();
        CloseColourPicker();        
    }
    private void OnCancel()
    {
        ColourAction?.Invoke(prev_colour, colour_target);
        CloseColourPicker();
        print("Selected colour: " + prev_colour);
    }
    //input handlers
    private void OnHueDown(PointerDownEvent evnt)
    {
        hue_area.CapturePointer(evnt.pointerId);
        HueUpdate(evnt.localPosition);
    }
    private void OnHueMove(PointerMoveEvent evnt)
    {
        if (hue_area.HasPointerCapture(evnt.pointerId))
            HueUpdate(evnt.localPosition);
    }
    private void OnHueUp(PointerUpEvent evnt)
    {
        if (hue_area.HasPointerCapture(evnt.pointerId))
        {
            HueUpdate(evnt.localPosition);
            hue_area.ReleasePointer(evnt.pointerId);            
        }

    }
    
    private void OnSVDown(PointerDownEvent evnt)
    {
        SV_area.CapturePointer(evnt.pointerId);
        SVUpdate(evnt.localPosition);
    }
    private void OnSVMove(PointerMoveEvent evnt)
    {
        if (SV_area.HasPointerCapture(evnt.pointerId))
            SVUpdate(evnt.localPosition);
    }
    private void OnSVUp(PointerUpEvent evnt)
    {
        if (SV_area.HasPointerCapture(evnt.pointerId))
        {
            SVUpdate(evnt.localPosition);
            SV_area.ReleasePointer(evnt.pointerId);     
        }

    }
    private void OnHexFieldChange(ChangeEvent<string> EventData)
    {
        string hex_in = "#" + EventData.newValue;

        if (ColorUtility.TryParseHtmlString(hex_in, out Color color))
        {
            new_color = color;
            Color.RGBToHSV(color, out hue, out saturation, out value);

            MakeSVTex();
            SV_area.style.backgroundImage = new StyleBackground(sv_texture);
            SetColourPrev();
        }
        else hex_field.value = ColorUtility.ToHtmlStringRGB(new_color);
        
    }
    private void HueUpdate(Vector2 pos)
    {   
        float func_pos = Mathf.Clamp(
            pos.y - hue_pad_height, 
            0f,
            hue_func_height
        );
        hue = func_pos / hue_func_height;

        MakeSVTex();
        SV_area.style.backgroundImage = new StyleBackground(sv_texture);
        SetColourPrev();

    }
    private void SVUpdate(Vector2 pos)
    {
        float x = Mathf.Clamp01(pos.x / sv_vect.x);
        float y = Mathf.Clamp01(pos.y / sv_vect.y);

        saturation = x;
        value = 1f -y;
        
        SetColourPrev();

    }
    private void ApplyColour()
    {
        ColourAction?.Invoke(new_color, colour_target);
        print("Selected colour: " + new_color);
    }
}
