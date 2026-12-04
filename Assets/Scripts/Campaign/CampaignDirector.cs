using System;
using UnityEngine;

[Serializable]
public class CampaignStoryChoice
{
    public string id;
    public int missionIndex;
    public string prompt;
    public string optionA;
    public string optionB;
}

[Serializable]
public class CampaignOptionalOperation
{
    public string id;
    public int missionIndex;
    public string title;
    public string rewardDescription;
    public int researchReward = 1;
    public int trustReward;
    public int archiveReward;
}

[Serializable]
public class CampaignMission
{
    public int index;
    public string title;
    public string environment;
    [TextArea] public string briefing;
    [TextArea] public string storyBeat;
    public string objective;
    public string recommendedDoctrine;
    public string bossName;
}

public class CampaignDirector : MonoBehaviour
{
    public static CampaignDirector Instance { get; private set; }

    public static readonly string[] CharacterRoster =
    {
        "Rhea Voss — field commander; keeps the Beacon Line connected",
        "Ilyan — signals engineer; restores relay networks under fire",
        "Kade — heavy specialist; holds breach points and convoy lanes",
        "The Hollow Crown — enemy intelligence directing the invasion"
    };

    public CampaignMission[] missions =
    {
        new CampaignMission { index=1, title="Broken Perimeter", environment="Veyra — overgrown forest frontier", briefing="Rhea Voss reaches the first relay fortress. The perimeter is broken and the Hollow Crown is probing the Beacon Line.", storyBeat="The first signal returns, but an unknown command answers from beyond the forest.", objective="Survive five tactical waves and keep the fortress standing.", recommendedDoctrine="Fortress: strengthen the central lane, then add rapid-fire coverage.", bossName="Siege Brute" },
        new CampaignMission { index=2, title="Red Dust Convoy", environment="The Kharon desert", briefing="Ilyan escorts power cells through a desert pass while raiders attack from the dunes.", storyBeat="The convoy survives. Ilyan discovers the enemy is tracking Beacon frequencies.", objective="Hold the convoy route through five escalating waves.", recommendedDoctrine="Ambush: cover bends and use rockets against clustered attackers.", bossName="Convoy Breaker" },
        new CampaignMission { index=3, title="Whiteout Protocol", environment="North Veyra — frozen relay station", briefing="Kade reaches a frozen station whose defenses are failing. The cold slows the defenders as the enemy closes in.", storyBeat="A buried transmission reveals that the Crown is searching for the original Beacon core.", objective="Defend the frozen relay through five waves.", recommendedDoctrine="Rapid Response: use slowing towers to control the fastest approach.", bossName="Frost Warden" },
        new CampaignMission { index=4, title="The Shattered Moon", environment="Lunar fracture zone", briefing="The team crosses a rift-scarred moon to disable the signal source feeding the invasion.", storyBeat="The signal is not a broadcast. It is a map, and the final coordinate is Veyra.", objective="Survive five rift assaults and destroy the final heavy unit.", recommendedDoctrine="Logistics: preserve gold early, then invest in high-impact towers.", bossName="Rift Titan" },
        new CampaignMission { index=5, title="Beacon Reborn", environment="The original Beacon citadel", briefing="Rhea, Ilyan and Kade make their last stand at the first Beacon. The Hollow Crown arrives to claim the network.", storyBeat="The Beacon is restored. The Crown's command falls silent, but distant relays begin to answer.", objective="Defeat the Hollow Crown and preserve the Beacon fortress.", recommendedDoctrine="Layered defense: combine armor, slowing fields and concentrated damage.", bossName="The Hollow Crown" }
    };

    public CampaignMission CurrentMission { get; private set; }

    public CampaignStoryChoice[] storyChoices =
    {
        new CampaignStoryChoice { id="orchard_save_workers", missionIndex=2, prompt="The Orchard pump is failing. What do you protect first?", optionA="Evacuate the workers", optionB="Preserve the water pump" },
        new CampaignStoryChoice { id="refinery_choice", missionIndex=4, prompt="The refinery is under attack. Which asset do you secure?", optionA="The militia workshop", optionB="The fuel stores" },
        new CampaignStoryChoice { id="choir_archive", missionIndex=10, prompt="The Quiet Choir archive is exposed. What do you preserve?", optionA="Civilian recordings", optionB="Tactical signal data" },
        new CampaignStoryChoice { id="last_evacuation", missionIndex=16, prompt="Only two evacuation routes can be defended. Which priority guides the defense?", optionA="Protect the largest civilian group", optionB="Keep the Beacon power station online" }
    };

    public CampaignOptionalOperation[] optionalOperations =
    {
        new CampaignOptionalOperation { id="lost_survey_team", missionIndex=1, title="The Lost Survey Team", rewardDescription="Map intelligence", researchReward=1, trustReward=5, archiveReward=2 },
        new CampaignOptionalOperation { id="water_for_kharon", missionIndex=3, title="Water for Kharon", rewardDescription="Repair efficiency research", researchReward=2, trustReward=5 },
        new CampaignOptionalOperation { id="names_we_keep", missionIndex=5, title="The Names We Keep", rewardDescription="Archive records", researchReward=1, trustReward=2, archiveReward=8 },
        new CampaignOptionalOperation { id="no_one_left_in_snow", missionIndex=7, title="No One Left in the Snow", rewardDescription="Frostline support squad", researchReward=2, trustReward=8 },
        new CampaignOptionalOperation { id="quiet_choir_song", missionIndex=10, title="The Quiet Choir's Last Song", rewardDescription="Signal scan research", researchReward=1, archiveReward=8 },
        new CampaignOptionalOperation { id="old_security_oath", missionIndex=8, title="The Old Security Oath", rewardDescription="Kade defensive upgrade", researchReward=2 },
        new CampaignOptionalOperation { id="nimas_route", missionIndex=9, title="Nima's Route", rewardDescription="Alternate campaign route", researchReward=1, trustReward=6 },
        new CampaignOptionalOperation { id="seras_ledger", missionIndex=12, title="Sera's Ledger", rewardDescription="Original Beacon records", researchReward=2, archiveReward=12 }
    };
    public int CurrentWave { get; private set; }
    public int TotalWaves { get; private set; } = 5;
    public int EnemiesRemaining { get; private set; }
    public string ObjectiveStatus { get; private set; } = "Prepare defenses";
    public event Action<CampaignMission> OnMissionBriefing;
    public event Action<string> OnObjectiveUpdated;
    public event Action<string> OnStoryBeat;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        int index = LevelManager.Instance != null ? LevelManager.Instance.currentLevelIndex : 1;
        CurrentMission = GetMission(index);
    }

    private void Start()
    {
        if (CurrentMission == null) return;
        ObjectiveStatus = CurrentMission.objective;
        OnMissionBriefing?.Invoke(CurrentMission);
        OnObjectiveUpdated?.Invoke(ObjectiveStatus);
        OnStoryBeat?.Invoke(CurrentMission.storyBeat);
        Debug.Log("CAMPAIGN BRIEFING: " + CurrentMission.title + " — " + CurrentMission.briefing, this);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static CampaignMission GetMission(int index)
    {
        CampaignMission[] catalog = Instance != null ? Instance.missions : null;
        if (catalog == null || catalog.Length == 0)
            return null;
        for (int i = 0; i < catalog.Length; i++)
            if (catalog[i] != null && catalog[i].index == index)
                return catalog[i];
        return catalog[0];
    }

    public bool ApplyStoryChoice(string choiceId, bool chooseOptionA)
    {
        if (SaveSystem.Instance == null || string.IsNullOrWhiteSpace(choiceId))
            return false;
        CampaignStoryChoice choice = Array.Find(storyChoices, item => item != null && item.id == choiceId);
        if (choice == null || CurrentMission == null || CurrentMission.index != choice.missionIndex ||
            SaveSystem.Instance.HasCampaignFlag(choiceId))
            return false;

        int trust = 0, stability = 0, companion = 0, archive = 0;
        switch (choiceId)
        {
            case "orchard_save_workers": trust = chooseOptionA ? 8 : 2; stability = chooseOptionA ? 0 : 5; break;
            case "refinery_choice": trust = chooseOptionA ? 4 : 0; stability = chooseOptionA ? 0 : 6; break;
            case "choir_archive": archive = chooseOptionA ? 8 : 2; companion = chooseOptionA ? 3 : 0; break;
            case "last_evacuation": trust = chooseOptionA ? 8 : 1; stability = chooseOptionA ? 0 : 8; break;
        }
        SaveSystem.Instance.ApplyCampaignChoice(choiceId, trust, stability, companion, archive);
        OnStoryBeat?.Invoke("Decision recorded: " + (chooseOptionA ? choice.optionA : choice.optionB));
        return true;
    }

    public bool CompleteOptionalOperation(string operationId)
    {
        if (SaveSystem.Instance == null) return false;
        CampaignOptionalOperation operation = Array.Find(optionalOperations, item => item != null && item.id == operationId);
        if (operation == null || CurrentMission == null || CurrentMission.index != operation.missionIndex) return false;
        bool completed = SaveSystem.Instance.CompleteOptionalOperation(
            operation.id, operation.researchReward, operation.trustReward, operation.archiveReward);
        if (completed) OnStoryBeat?.Invoke("Optional operation secured: " + operation.title);
        return completed;
    }

    public string GetRecommendedEnding()
    {
        if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentData == null) return "guided_beacon";
        PlayerSaveData data = SaveSystem.Instance.CurrentData;
        if (data.settlementTrust >= 60 && data.companionBond >= 35) return "distributed_hearth";
        if (data.archiveKnowledge >= 60 && data.networkStability < 35) return "silent_horizon";
        return "guided_beacon";
    }

    public bool SelectEnding(string endingId)
    {
        if (endingId != "distributed_hearth" && endingId != "guided_beacon" && endingId != "silent_horizon")
            return false;
        if (SaveSystem.Instance == null) return false;
        SaveSystem.Instance.SetCampaignEnding(endingId);
        return true;
    }

    public void ReportWaveProgress(int current, int total, int activeEnemies)
    {
        CurrentWave = current;
        TotalWaves = total;
        EnemiesRemaining = activeEnemies;
        if (CurrentMission == null) return;
        ObjectiveStatus = current >= total && activeEnemies == 0
            ? "Objective secured — Beacon stable"
            : "Wave " + Mathf.Min(current + 1, total) + "/" + total + " — hostiles remaining: " + activeEnemies;
        OnObjectiveUpdated?.Invoke(ObjectiveStatus);
    }

    public void ReportMissionComplete()
    {
        if (CurrentMission == null) return;
        ObjectiveStatus = "Mission complete — " + CurrentMission.title;
        OnObjectiveUpdated?.Invoke(ObjectiveStatus);
        OnStoryBeat?.Invoke(CurrentMission.storyBeat);
        Debug.Log("CAMPAIGN COMPLETE: " + CurrentMission.title + ". " + CurrentMission.storyBeat, this);
    }
}
