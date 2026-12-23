using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FarmingEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class ConfirmSellPanel : MonoBehaviour
{
    public static ConfirmSellPanel Instance { get; private set; }

    [Header("UI References")]
    public GameObject panelRoot;
    public TextMeshProUGUI messageText;
    public Button yesButton;
    public Button noButton;

    [Header("Localization")]
    public string messageTable = "UI";
    public string messageKey = "ConfirmSellTxt";

    private AnimalLivestock targetAnimal;
    private int sellPrice;
    private PlayerCharacter currentPlayer;

    // Simpan data untuk refresh saat bahasa berubah
    private string currentAnimalName;
    private bool isOpen;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (panelRoot != null) panelRoot.SetActive(false);

        yesButton.onClick.AddListener(OnConfirmSell);
        noButton.onClick.AddListener(OnCancelSell);
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    public void ShowConfirmation(AnimalLivestock animal, int price, PlayerCharacter player)
    {
        targetAnimal = animal;
        sellPrice = price;
        currentPlayer = player;

        string animalName = animal.name;

        Character charComp = animal.GetComponent<Character>();
        if (charComp != null && charComp.data != null)
            animalName = charComp.data.title;

        currentAnimalName = animalName;
        isOpen = true;

        RefreshMessage();
        panelRoot.SetActive(true);
    }

    private void RefreshMessage()
    {
        if (messageText == null) return;

        // Ambil localized string dengan argumen {0}, {1}
        string localized = LocalizationSettings.StringDatabase.GetLocalizedString(
            messageTable,
            messageKey,
            null, // Locale (null = pakai SelectedLocale)
            FallbackBehavior.UseProjectSettings,
            currentAnimalName,
            sellPrice
        );

        // Fallback kalau key belum ada / tabel belum termuat
        if (string.IsNullOrEmpty(localized) || localized == messageKey)
        {
            localized = $"Apakah kamu yakin ingin menjual {currentAnimalName} seharga {sellPrice} gold?";
        }

        messageText.text = localized;
    }

    private void OnLocaleChanged(Locale _)
    {
        if (isOpen && panelRoot != null && panelRoot.activeSelf)
            RefreshMessage();
    }

    private void OnConfirmSell()
    {
        if (targetAnimal != null && currentPlayer != null)
        {
            currentPlayer.SaveData.gold += sellPrice;

            string animalUID = targetAnimal.GetUID();
            PlayerData.Get().RemoveCharacter(animalUID);
            PlayerData.Get().RemoveObject(animalUID);

            Destroy(targetAnimal.gameObject);
        }

        ClosePanel();
    }

    private void OnCancelSell()
    {
        ClosePanel();
    }

    private void ClosePanel()
    {
        targetAnimal = null;
        currentPlayer = null;
        currentAnimalName = null;
        isOpen = false;
        panelRoot.SetActive(false);
    }
}