using Unity.AppUI.UI;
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
    public System.Action<Color> ColorApplied;
    private Vector2 sv_vect;
    private Vector2 hue_vect;
    private Texture2D sv_texture;
    private Texture2D hue_texture; 

    private int ui_version = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        panel_renderer = GetComponent<PanelRenderer>();

        if (panel_renderer == null ) return;

        panel_renderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (ui_version == version) return;
        ui_version = version;

        UIEstablish(root);

        
    }
    void OnDestroy()
    {
        if (panel_renderer == null) return;

        panel_renderer.UnregisterUIReloadCallback(OnUIReload);
    }
    void UIEstablish(VisualElement root)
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
            return;
        
        sv_vect = SV_area.layout.size;
        hue_vect = hue_area.layout.size;
    }
    private void MakeHueTex()
    {
    hue_texture = new Texture2D(
        (int)hue_vect.x, (int)hue_vect.y,
        textureFormat: TextureFormat.RGBA32,
        false,
    );
    }
}
