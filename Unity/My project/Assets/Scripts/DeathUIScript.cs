using System;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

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
    private List<int> scores;
    private List<string> death_message_list = new List<string>() 
    {
        //Restart messages
        "Giving up so quickly?",
        "Chiquitita what's wrong?",
        "Here we go again...",
        "Leaving so soon?",
        "I guess things weren't going too well for you",
        //Walls messages
        "It happens sometimes",
        "Watch where you're going!",
        "Don't run off the map!",
        "Was that on purpose?",
        "Try to avoid doing that",
        //eating self messages
        "How Ouroboric!",
        "Someone got peckish...",
        "Talk about tongue in foot disease...",
        "Mmmmm yummy..?",
        "Did that taste nice?",
    };



    void Start()
    {
        // startup routine
        panel_renderer = GetComponent<PanelRenderer>();

        if (panel_renderer == null ) return;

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

        menu_button.clicked += OnMenuButton;
        restart_button.clicked += OnRestartButton;
        quit_button.clicked += OnQuitButton;
        
        GenerateSetDeathMessage();
        SetScores();
    }

    void OnMenuButton()
    {
        SceneManager.LoadScene("Start");
    }
    void OnRestartButton()
    {
        SceneManager.LoadSceneAsync("Snake");   
    }
    void OnQuitButton()
    {
        Application.Quit();
    }
    void GenerateSetDeathMessage()
    {
        int randint = UnityEngine.Random.Range(0, 10);
        int death_message_index = 0;

        if (DataManagerScript.Instance.cause_of_death == DataManagerScript.autopsy.RESTART)
        {
            if (randint == 0) death_message_index = 0;
            else if (randint <= 3) death_message_index = 1;
            else if (randint <= 6) death_message_index = 2;
            else if (randint <= 8) death_message_index = 3;
            else if (randint <= 10) death_message_index = 4;
            death_message_label.SetText(death_message_list[death_message_index]);
            return;
        }
        else if (DataManagerScript.Instance.cause_of_death == DataManagerScript.autopsy.WALL)
        {
            if (randint == 0) death_message_index = 5;
            else if (randint <= 3) death_message_index = 6;
            else if (randint <= 6) death_message_index = 7;
            else if (randint <= 8) death_message_index = 8;
            else if (randint <= 10) death_message_index = 9;
            death_message_label.SetText(death_message_list[death_message_index]);
            return;
        }
        else if (DataManagerScript.Instance.cause_of_death == DataManagerScript.autopsy.Self)
        {
            if (randint == 0) death_message_index = 10;
            else if (randint <= 3) death_message_index = 11;
            else if (randint <= 6) death_message_index = 12;
            else if (randint <= 8) death_message_index = 13;
            else if (randint <= 10) death_message_index = 14;
            death_message_label.SetText(death_message_list[death_message_index]);
            return;
        }
    }

    void SetScores()
    {
        DataManagerScript.Instance.ordered_scores.Add(DataManagerScript.Instance.last_game_score);
        DataManagerScript.Instance.ordered_scores.Sort();
        if (DataManagerScript.Instance.ordered_scores[^1] == DataManagerScript.Instance.last_game_score)
        {
            if (DataManagerScript.Instance.ordered_scores.Count != 1)
            {
                if (DataManagerScript.Instance.ordered_scores[^2] != DataManagerScript.Instance.last_game_score)
                {
                    hs_notif_label.SetEnabled(true);
                    hs_notif_label.visible = true; 
                }
            }
            else if (DataManagerScript.Instance.ordered_scores.Count == 1)
            {
            hs_notif_label.SetEnabled(true);
            hs_notif_label.visible = true;                 
            }
        }

        DataManagerScript.Instance.PushSaveData();

        high_score_label.text = $"High Score: {DataManagerScript.Instance.ordered_scores[DataManagerScript.Instance.ordered_scores.Count - 1]}";
        game_score_label.text = $"Score: {DataManagerScript.Instance.last_game_score}";

    }
}
