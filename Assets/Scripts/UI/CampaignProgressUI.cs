using UnityEngine;

public class CampaignProgressUI : MonoBehaviour
{
    private bool isOpen;
    private Vector2 scroll;

    private void OnGUI()
    {
        CampaignDirector campaign = CampaignDirector.Instance;
        SaveSystem save = SaveSystem.Instance;
        if (campaign == null || save == null || save.CurrentData == null)
            return;

        const float panelWidth = 340f;
        const float panelHeight = Mathf.Min(650f, Screen.height - 70f);
        Rect toggle = new Rect(Screen.width - 154f, 12f, 142f, 30f);
        if (GUI.Button(toggle, isOpen ? "Close Campaign" : "Campaign Log"))
            isOpen = !isOpen;
        if (!isOpen)
            return;

        Rect panel = new Rect(Screen.width - panelWidth - 12f, 48f, panelWidth, panelHeight);
        GUI.Box(panel, "CAMPAIGN COMMAND");
        GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 28f, panel.width - 20f, panel.height - 38f));
        scroll = GUILayout.BeginScrollView(scroll);

        PlayerSaveData data = save.CurrentData;
        GUILayout.Label("Settlement Trust: " + data.settlementTrust + "/100");
        GUILayout.Label("Network Stability: " + data.networkStability + "/100");
        GUILayout.Label("Companion Bond: " + data.companionBond + "/100");
        GUILayout.Label("Archive Knowledge: " + data.archiveKnowledge + "/100");
        GUILayout.Space(8f);
        GUILayout.Label("CAMPAIGN — 18 OPERATIONS");
        if (campaign.missions != null)
        {
            for (int i = 0; i < campaign.missions.Length; i++)
            {
                CampaignMission mission = campaign.missions[i];
                if (mission == null) continue;
                bool unlocked = mission.index <= data.highestUnlockedLevel;
                bool current = campaign.CurrentMission != null && campaign.CurrentMission.index == mission.index;
                GUILayout.BeginHorizontal("box");
                GUILayout.BeginVertical();
                GUILayout.Label(mission.index.ToString("00") + " — " + mission.title);
                GUILayout.Label(mission.environment);
                GUILayout.EndVertical();
                GUI.enabled = unlocked && !current && LevelManager.Instance != null;
                if (GUILayout.Button(current ? "Current" : (unlocked ? "Deploy" : "Locked"), GUILayout.Width(82f)))
                    LevelManager.Instance.LoadLevelByIndex(mission.index);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
        }
        GUILayout.Space(8f);
        GUILayout.Label("STORY DECISIONS");
        // Story decisions are only offered in their assigned mission.
        if (campaign.missions == null || campaign.missions.Length < 18)
        {
            GUILayout.Label("Story choices unlock when the full 18-mission campaign is connected.");
        }
        else
        {
            CampaignStoryChoice[] choices = campaign.storyChoices;
            if (choices != null)
            {
                for (int i = 0; i < choices.Length; i++)
                {
                    CampaignStoryChoice choice = choices[i];
                    if (choice == null || campaign.CurrentMission == null ||
                        campaign.CurrentMission.index != choice.missionIndex) continue;
                    bool completed = save.HasCampaignFlag(choice.id);
                    GUILayout.BeginVertical("box");
                    GUILayout.Label(choice.prompt);
                    if (completed) GUILayout.Label("Decision saved");
                    else
                    {
                        if (GUILayout.Button(choice.optionA)) campaign.ApplyStoryChoice(choice.id, true);
                        if (GUILayout.Button(choice.optionB)) campaign.ApplyStoryChoice(choice.id, false);
                    }
                    GUILayout.EndVertical();
                }
            }
        }

        GUILayout.Space(8f);
        GUILayout.Label("OPTIONAL OPERATIONS");
        GUILayout.Label("Side operations are listed in the campaign bible; playable operation scenes are not connected yet.");
        GUILayout.Space(8f);
        if (campaign.CurrentMission != null && campaign.CurrentMission.index >= 18)
        {
            GUILayout.Label("Suggested ending: " + campaign.GetRecommendedEnding());
            if (GUILayout.Button("Select Distributed Hearth")) campaign.SelectEnding("distributed_hearth");
            if (GUILayout.Button("Select Guided Beacon")) campaign.SelectEnding("guided_beacon");
            if (GUILayout.Button("Select Silent Horizon")) campaign.SelectEnding("silent_horizon");
        }
        else
        {
            GUILayout.Label("Final network protocols unlock at the campaign finale.");
        }
        GUILayout.Label("Selected ending: " + (string.IsNullOrEmpty(data.selectedEnding) ? "Not selected" : data.selectedEnding));

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}
