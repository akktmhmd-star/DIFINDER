using System;
using UnityEngine;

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
