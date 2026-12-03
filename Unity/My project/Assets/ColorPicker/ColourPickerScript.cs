using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class ColorPickerScript : MonoBehaviour
{
    public enum colourTarget
    {
        BACKGROUND,
        GAME_BORDER,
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
        cancel_button = root.Q<Button>("CancelButtonS");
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

        if (sv_vect.x <= 1f || sv_vect.y <= 1f || hue_vect.x <= 1f || hue_vect.y <= 1f || sv_cursor_vect.x <= 1f || sv_cursor_vect.y <= 1f || hue_cursor_vect.x <= 1f || hue_cursor_vect.y <= 1f)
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
    public void ColourInitialise(Color initial_colour, colourTarget target)
    {
        new_color = prev_colour = initial_colour;
        colour_target = target;

        Color.RGBToHSV(initial_colour, out hue, out saturation, out value);

        if (is_ui_ready) SetColourPrev();
    }
    private void MakeHueTex()
    {
        if (hue_texture != null) Destroy(hue_texture);
        
        hue_texture = new Texture2D(
            1, (int)hue_vect.y,
            textureFormat: TextureFormat.RGBA32,
            false);

        hue_texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[(int)hue_vect.y];

        for (int i = 0; i < hue_vect.y; i++)
        {
            float h = i / (hue_vect.y - 1f);

            pixels[i] = Color.HSVToRGB(h, 1f, 1f);
        }
        hue_texture.SetPixels(pixels);
        hue_texture.Apply();
    }

    private void MakeSVTex()
    {
        if (sv_texture != null) Destroy(sv_texture);
        sv_texture = new Texture2D(
            (int)sv_vect.x, (int)sv_vect.y, 
            textureFormat: TextureFormat.RGBA32, 
            false);
    
        sv_texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[(int)(sv_vect.x * sv_vect.y)];

        for (int y = 0; y < sv_vect.y; y++)
        {
            for (int x = 0; x < sv_vect.x; x++)
            {
                float s = x / (sv_vect.x - 1);
                float v = 1f - (y / (sv_vect.y - 1));
            
                pixels[(y * (int)sv_vect.x) + x ] = Color.HSVToRGB(hue, s, v);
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

        float hue_y = hue * hue_vect.y;

        SV_cursor.style.left = SV_x - (sv_cursor_vect.x / 2f);
        SV_cursor.style.top = SV_y - (sv_cursor_vect.y / 2f); 

        hue_cursor.style.top = hue_y - (hue_cursor_vect.y / 2f);

    }
    // Button handlers
    private void OnApply()
    {
        ApplyColour();
        
    }
    private void OnCancel()
    {
        ColourAction?.Invoke(prev_colour, colour_target);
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
    private void HueUpdate(Vector2 pos)
    {
        hue = Mathf.Clamp01(pos.y / hue_vect.y);

        MakeSVTex();
        SV_area.style.backgroundImage = new StyleBackground(sv_texture);
        SetColourPrev();

    }
    private void SVUpdate(Vector2 pos)
    {
        float x = Mathf.Clamp01(pos.x / sv_vect.x);
        float y = Mathf.Clamp01(pos.y / sv_vect.y);

        saturation = x;
        value = 1f - y;
        
        SetColourPrev();

    }
    private void ApplyColour()
    {
        ColourAction?.Invoke(new_color, colour_target);
        print("Selected colour: " + new_color);
    }
}
