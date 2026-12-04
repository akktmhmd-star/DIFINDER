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
        const float panelHeight = 430f;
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
        GUILayout.Label("STORY DECISIONS");

        CampaignStoryChoice[] choices = campaign.storyChoices;
        if (choices != null)
        {
            for (int i = 0; i < choices.Length; i++)
            {
                CampaignStoryChoice choice = choices[i];
                if (choice == null) continue;
                bool completed = save.HasCampaignFlag(choice.id);
                bool available = campaign.CurrentMission != null && campaign.CurrentMission.index >= choice.missionIndex;
                GUILayout.BeginVertical("box");
                GUILayout.Label(choice.prompt);
                if (!available)
                {
                    GUILayout.Label("Unlocks at mission " + choice.missionIndex);
                }
                else if (completed)
                {
                    GUILayout.Label("Decision saved");
                }
                else
                {
                    if (GUILayout.Button(choice.optionA))
                        campaign.ApplyStoryChoice(choice.id, true);
                    if (GUILayout.Button(choice.optionB))
                        campaign.ApplyStoryChoice(choice.id, false);
                }
                GUILayout.EndVertical();
            }
        }

        GUILayout.Space(8f);
        GUILayout.Label("OPTIONAL OPERATIONS");
        CampaignOptionalOperation[] operations = campaign.optionalOperations;
        if (operations != null)
        {
            for (int i = 0; i < operations.Length; i++)
            {
                CampaignOptionalOperation operation = operations[i];
                if (operation == null) continue;
                bool completed = data.completedOperations != null && data.completedOperations.Contains(operation.id);
                bool available = campaign.CurrentMission != null && campaign.CurrentMission.index >= operation.missionIndex;
                GUILayout.BeginHorizontal("box");
                GUILayout.BeginVertical();
                GUILayout.Label(operation.title);
                GUILayout.Label(operation.rewardDescription);
                GUILayout.EndVertical();
                GUI.enabled = available && !completed;
                if (GUILayout.Button(completed ? "Done" : (available ? "Complete" : "Locked"), GUILayout.Width(76f)))
                    campaign.CompleteOptionalOperation(operation.id);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
        }

        GUILayout.Space(8f);
        GUILayout.Label("Suggested ending: " + campaign.GetRecommendedEnding());
        if (GUILayout.Button("Select Distributed Hearth") && campaign.SelectEnding("distributed_hearth")) { }
        if (GUILayout.Button("Select Guided Beacon") && campaign.SelectEnding("guided_beacon")) { }
        if (GUILayout.Button("Select Silent Horizon") && campaign.SelectEnding("silent_horizon")) { }
        GUILayout.Label("Selected ending: " + (string.IsNullOrEmpty(data.selectedEnding) ? "Not selected" : data.selectedEnding));

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}
