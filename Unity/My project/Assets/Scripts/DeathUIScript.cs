using UnityEngine;
using UnityEngine.UIElements;

public class DeathUIScript : MonoBehaviour
{
    // Variables

    private PanelRenderer panel_renderer;
    private int ui_version;

    private Label death_message_label;
    private Label high_score_label;
    private Label game_score_label;
    private Label hs_notif_label;
    private Button menu_button;
    private Button restart_button;
    private Button quit_button;

    void Awake()
    {
        panel_renderer = GetComponent<PanelRenderer>();

        if (panel_renderer = null ) return;

        panel_renderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (ui_version == version) return;
        ui_version = version;

        death_message_label = root.Q<Label>("DeathMessageLbl");
        high_score_label = root.Q<Label>("HighScoreLbl");
        game_score_label = root.Q<Label>("GameScoreLbl");
        hs_notif_label = root.Q<Label>("OnHighScoreLbl");

        menu_button = root.Q<Button>("MenuButton");
        restart_button = root.Q<Button>("RestartButton");
        quit_button = root.Q<Button>("QuitButton");

        
    }

    void OnMenuButton()
    {
        
    }
    void OnRestartButton()
    {
        
    }
    void OnQuitButton()
    {
        
    }
}
