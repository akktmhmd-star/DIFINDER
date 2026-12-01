using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroSelectionUI : MonoBehaviour
{
    [Header("Hero Buttons")]
    public Button commandoButton;
    public Button sniperButton;

    [Header("Optional Status Labels")]
    public TMP_Text selectedHeroText;
    public GameObject commandoSelectedBadge;
    public GameObject sniperSelectedBadge;

    private void OnEnable()
    {
        if (commandoButton != null)
        {
            commandoButton.onClick.RemoveAllListeners();
            commandoButton.onClick.AddListener(() => SelectHero("Commando"));
        }

        if (sniperButton != null)
        {
            sniperButton.onClick.RemoveAllListeners();
            sniperButton.onClick.AddListener(() => SelectHero("Sniper"));
        }

        RefreshUI();
    }

    public void SelectHero(string heroId)
    {
        if (string.IsNullOrWhiteSpace(heroId)) return;

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.CurrentData.selectedHeroId = heroId;
            SaveSystem.Instance.SaveGame();
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        string currentHero = SaveSystem.Instance != null
            ? SaveSystem.Instance.CurrentData.selectedHeroId
            : "Commando";

        if (selectedHeroText != null)
        {
            selectedHeroText.text = $"Selected Hero: {currentHero}";
        }

        if (commandoSelectedBadge != null)
            commandoSelectedBadge.SetActive(currentHero == "Commando");

        if (sniperSelectedBadge != null)
            sniperSelectedBadge.SetActive(currentHero == "Sniper");
    }
}
