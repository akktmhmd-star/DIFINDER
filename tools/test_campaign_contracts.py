from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[1]


def source(path):
    return (ROOT / path).read_text(encoding="utf-8-sig")


class CampaignContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.director = source("Assets/Scripts/Campaign/CampaignDirector.cs")
        cls.levels = source("Assets/Scripts/Levels/LevelManager.cs")
        cls.waves = source("Assets/Scripts/Core/WaveManager.cs")
        cls.bootstrap = source("Assets/Editor/DIFINDERProjectBootstrap.cs")
        cls.save = source("Assets/Scripts/Progression/SaveSystem.cs")
        cls.ui = source("Assets/Scripts/UI/CampaignProgressUI.cs")

    def test_campaign_has_exactly_18_sequential_missions(self):
        indices = [int(value) for value in re.findall(r"index=(\\d+), title=", self.director)]
        self.assertEqual(indices, list(range(1, 19)))

    def test_wave_profiles_cover_all_18_missions(self):
        role_block = self.waves.split("string[][] roles =", 1)[1].split("int[] counts =", 1)[0]
        self.assertEqual(len(re.findall(r"new\\[\\]\\s*\\{", role_block)), 18)
        self.assertIn("Mathf.Clamp(LevelManager.Instance.currentLevelIndex, 1, 18)", self.waves)

    def test_bootstrap_has_18_level_entries(self):
        title_block = self.bootstrap.split("string[] campaignTitles =", 1)[1].split("};", 1)[0]
        self.assertEqual(len(re.findall(r'"[^"]+"', title_block)), 18)

    def test_same_scene_deploy_refreshes_campaign_and_waves(self):
        self.assertIn("activeScene.name == definition.sceneName", self.levels)
        self.assertIn("CampaignDirector.Instance.BeginMission(levelIndex)", self.levels)
        self.assertIn("waveManager.BeginMission()", self.levels)
        self.assertIn("public bool BeginMission(int missionIndex)", self.director)
        self.assertIn("public void BeginMission()", self.waves)
        self.assertIn("activeEnemies.Clear()", self.waves)

    def test_progression_is_persistent_and_duplicate_safe(self):
        self.assertIn("highestUnlockedLevel", self.save)
        self.assertIn("completedLevels.Contains(levelId)", self.save)
        self.assertIn("completedOperations.Contains(operationId)", self.save)
        self.assertIn("campaignFlags.Contains(choiceId)", self.save)
        self.assertIn("SaveGame();", self.save)

    def test_locked_missions_cannot_be_deployed_from_ui(self):
        self.assertIn("mission.index <= data.highestUnlockedLevel", self.ui)
        self.assertIn("GUI.enabled = unlocked && !current", self.ui)

    def test_choices_are_bound_to_their_assigned_mission(self):
        self.assertIn("CurrentMission.index != choice.missionIndex", self.director)
        self.assertIn("HasCampaignFlag(choiceId)", self.director)


if __name__ == "__main__":
    unittest.main(verbosity=2)
