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
        new CampaignMission { index=1, title="Broken Perimeter", environment="Veyra — forest frontier", briefing="Rhea Voss reaches Relay One as the frontier wall collapses. The first defense must hold long enough for civilians to reach the old tram tunnel.", storyBeat="The relay answers with a signal no living operator recognizes.", objective="Hold the perimeter, protect the relay and survive five escalating waves.", recommendedDoctrine="Fortress: anchor the central lane, then cover the exposed flank.", bossName="Siege Brute" },
        new CampaignMission { index=2, title="The Lost Survey Team", environment="Veyra — flooded survey basin", briefing="A survey crew is trapped beyond the tree line. Their beacon is moving, suggesting someone is carrying the transmitter while being hunted.", storyBeat="The recovered map reveals a second route beneath the old aqueduct.", objective="Keep the extraction corridor open and rescue the survey crew.", recommendedDoctrine="Rapid Response: prioritize mobile coverage and slowing fields.", bossName="Tracker Alpha" },
        new CampaignMission { index=3, title="Ashes at Orchard Nine", environment="Veyra — agricultural terraces", briefing="The settlement pump is failing while raiders approach the waterworks. Rhea must decide whether the people or the machinery receive the first protection.", storyBeat="The survivors tell Ilyan that the raiders ignored food and targeted only signal equipment.", objective="Defend the pump station and keep at least one settlement route open.", recommendedDoctrine="Logistics: protect repair income and avoid overspending early.", bossName="Dune-Rig Raider" },
        new CampaignMission { index=4, title="Red Dust Convoy", environment="Kharon — desert pass", briefing="Ilyan escorts power cells through a narrow canyon. Enemy scouts use the dunes to bypass the convoy's forward guns.", storyBeat="A captured scout carries a receiver tuned to the Beacon Line.", objective="Defend the convoy route through five waves and prevent a breach.", recommendedDoctrine="Ambush: cover bends and punish clustered attackers.", bossName="Convoy Breaker" },
        new CampaignMission { index=5, title="Water for Kharon", environment="Kharon — dry reservoir", briefing="The convoy reaches a settlement with almost no water. The local militia will help only if the reservoir can be held through the assault.", storyBeat="Kade recognizes the militia's defensive markings as an old Beacon security oath.", objective="Hold the reservoir gates and secure the militia alliance.", recommendedDoctrine="Fortress: use layered armor and a protected repair pocket.", bossName="Reservoir Mauler" },
        new CampaignMission { index=6, title="The Refinery Choice", environment="Kharon — industrial refinery", briefing="The refinery is burning. The militia workshop can produce defenders, but the fuel stores can power the next relay. Both cannot be saved intact.", storyBeat="The choice changes what support reaches the northern front.", objective="Defend the refinery district and record the commander's decision.", recommendedDoctrine="Balanced defense: split coverage without leaving the core exposed.", bossName="Cinder Engine" },
        new CampaignMission { index=7, title="Whiteout Protocol", environment="North Veyra — frozen relay", briefing="Kade reaches a frozen station where iced mechanisms delay repairs and fast hostiles cross the open snowfield.", storyBeat="A buried transmission identifies the original Beacon core as the invasion's target.", objective="Restore the relay and survive the frozen station assault.", recommendedDoctrine="Rapid Response: slow fast enemies before they reach the core.", bossName="Frost Warden" },
        new CampaignMission { index=8, title="No One Left in the Snow", environment="North Veyra — avalanche shelf", briefing="A storm separates a group of evacuees from their shelter. The team must hold a narrow pass while the rescue route is cleared.", storyBeat="One rescued child carries a fragment of the first Beacon's access key.", objective="Keep the rescue lane secure until the evacuation is complete.", recommendedDoctrine="Ambush: concentrate damage at the pass and protect the retreat lane.", bossName="Whiteout Stalker" },
        new CampaignMission { index=9, title="The Old Security Oath", environment="North Veyra — buried command post", briefing="Kade enters the command post where his unit once guarded the Beacon. The defense grid recognizes his old credentials, but the system has been altered.", storyBeat="Kade discovers the Hollow Crown can imitate trusted command signals.", objective="Defend the command post while Ilyan isolates the false signal.", recommendedDoctrine="Fortress: keep redundant coverage around the command console.", bossName="Oathbreaker" },
        new CampaignMission { index=10, title="Nima's Route", environment="The Quiet Choir — canyon network", briefing="A smuggler named Nima offers a hidden route through the canyon in exchange for protecting her scattered convoy.", storyBeat="Nima reveals that the enemy is not simply invading; it is following a route encoded into the Beacon network.", objective="Escort Nima's convoy and secure the hidden route.", recommendedDoctrine="Logistics: preserve resources for the final convoy push.", bossName="Canyon Hunter" },
        new CampaignMission { index=11, title="The Quiet Choir", environment="The Quiet Choir — archive basin", briefing="The team reaches a silent settlement whose residents stored memories as signal patterns. Its archive is under attack.", storyBeat="The archive contains fragments of a human voice inside the Hollow Crown.", objective="Protect the archive relays and recover the memory core.", recommendedDoctrine="Layered defense: cover multiple approaches and preserve the archive node.", bossName="Choir Breaker" },
        new CampaignMission { index=12, title="The Last Song", environment="The Quiet Choir — resonance towers", briefing="Ilyan attempts to reconstruct the signal while hostile waves disrupt the resonance towers. The team must choose which records to preserve.", storyBeat="The reconstructed voice belongs to the original Beacon architect.", objective="Keep the resonance towers active until the signal is decoded.", recommendedDoctrine="Rapid Response: stop disruptors before they reach the towers.", bossName="Resonance Warden" },
        new CampaignMission { index=13, title="Sera's Ledger", environment="The Quiet Choir — underground vault", briefing="Dr. Sera reveals a ledger documenting the Beacon's original purpose and the cost of its first activation.", storyBeat="The Beacon was built to distribute power, not centralize control.", objective="Secure the vault and extract the original network records.", recommendedDoctrine="Logistics: invest in sustainable defenses for a prolonged assault.", bossName="Vault Sentinel" },
        new CampaignMission { index=14, title="The Shattered Moon", environment="Lunar fracture zone", briefing="The team crosses a moon split by an unstable rift. Enemy formations emerge in irregular bursts from the fracture.", storyBeat="The signal is a map, and its final coordinate is Veyra itself.", objective="Hold the fracture approach and destroy the rift anchor.", recommendedDoctrine="Ambush: concentrate fire when rift groups materialize.", bossName="Rift Titan" },
        new CampaignMission { index=15, title="A Crown of Echoes", environment="Lunar fracture zone — relay ruins", briefing="The Hollow Crown projects false orders through abandoned relays. The team must distinguish real transmissions from decoys.", storyBeat="The Crown's command pattern contains memories taken from the first Beacon crew.", objective="Defend the authentic relay while destroying the decoy signal nodes.", recommendedDoctrine="Tactical control: cover the true route and avoid spreading defenses too thin.", bossName="Echo Marshal" },
        new CampaignMission { index=16, title="The Last Evacuation", environment="Veyra — capital approach", briefing="The capital is evacuating as the Beacon power station begins to overload. Rhea must choose which route receives the final defensive reserve.", storyBeat="The survivors gather behind the original citadel. The final defense begins.", objective="Protect the evacuation route and keep the power station from falling.", recommendedDoctrine="Fortress: build overlapping fields around the most vulnerable objective.", bossName="Crown Vanguard" },
        new CampaignMission { index=17, title="Beacon Reborn", environment="Veyra — original Beacon citadel", briefing="Rhea, Ilyan and Kade reach the first Beacon. The Hollow Crown arrives with the full invasion force.", storyBeat="The team discovers the Crown is the surviving command imprint of the Beacon's first failed activation.", objective="Defend the citadel through the final assault and expose the Crown core.", recommendedDoctrine="Layered defense: combine armor, control effects and concentrated damage.", bossName="The Hollow Crown" },
        new CampaignMission { index=18, title="The Signal Beyond", environment="Veyra — Beacon heart chamber", briefing="The Crown core is exposed. The team must decide what the restored network becomes: a shared commons, a guided defense network, or a silent system no one can weaponize.", storyBeat="The Beacon answers across the stars. The future depends on the commander's accumulated choices.", objective="Survive the final protocol waves and determine the network's fate.", recommendedDoctrine="Adapt to the ending protocol and protect the core until the final choice.", bossName="The First Signal" }
    };

    public CampaignMission CurrentMission { get; private set; }

    public CampaignStoryChoice[] storyChoices =
    {
        new CampaignStoryChoice { id="orchard_save_workers", missionIndex=3, prompt="The Orchard pump is failing. What do you protect first?", optionA="Evacuate the workers", optionB="Preserve the water pump" },
        new CampaignStoryChoice { id="refinery_choice", missionIndex=6, prompt="The refinery is under attack. Which asset do you secure?", optionA="The militia workshop", optionB="The fuel stores" },
        new CampaignStoryChoice { id="choir_archive", missionIndex=11, prompt="The Quiet Choir archive is exposed. What do you preserve?", optionA="Civilian recordings", optionB="Tactical signal data" },
        new CampaignStoryChoice { id="last_evacuation", missionIndex=16, prompt="Only two evacuation routes can be defended. Which priority guides the defense?", optionA="Protect the largest civilian group", optionB="Keep the Beacon power station online" }
    };

    public CampaignOptionalOperation[] optionalOperations =
    {
        new CampaignOptionalOperation { id="lost_survey_team", missionIndex=2, title="The Lost Survey Team", rewardDescription="Map intelligence", researchReward=1, trustReward=5, archiveReward=2 },
        new CampaignOptionalOperation { id="water_for_kharon", missionIndex=5, title="Water for Kharon", rewardDescription="Repair efficiency research", researchReward=2, trustReward=5 },
        new CampaignOptionalOperation { id="names_we_keep", missionIndex=11, title="The Names We Keep", rewardDescription="Archive records", researchReward=1, trustReward=2, archiveReward=8 },
        new CampaignOptionalOperation { id="no_one_left_in_snow", missionIndex=8, title="No One Left in the Snow", rewardDescription="Frostline support squad", researchReward=2, trustReward=8 },
        new CampaignOptionalOperation { id="quiet_choir_song", missionIndex=12, title="The Quiet Choir's Last Song", rewardDescription="Signal scan research", researchReward=1, archiveReward=8 },
        new CampaignOptionalOperation { id="old_security_oath", missionIndex=9, title="The Old Security Oath", rewardDescription="Kade defensive upgrade", researchReward=2 },
        new CampaignOptionalOperation { id="nimas_route", missionIndex=10, title="Nima's Route", rewardDescription="Alternate campaign route", researchReward=1, trustReward=6 },
        new CampaignOptionalOperation { id="seras_ledger", missionIndex=13, title="Sera's Ledger", rewardDescription="Original Beacon records", researchReward=2, archiveReward=12 }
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

    public bool BeginMission(int missionIndex)
    {
        CampaignMission mission = GetMission(missionIndex);
        if (mission == null || mission.index != missionIndex)
            return false;

        CurrentMission = mission;
        CurrentWave = 0;
        TotalWaves = 5;
        EnemiesRemaining = 0;
        ObjectiveStatus = mission.objective;
        OnMissionBriefing?.Invoke(CurrentMission);
        OnObjectiveUpdated?.Invoke(ObjectiveStatus);
        OnStoryBeat?.Invoke(CurrentMission.storyBeat);
        Debug.Log("CAMPAIGN BRIEFING: " + CurrentMission.title + " — " + CurrentMission.briefing, this);
        return true;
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
