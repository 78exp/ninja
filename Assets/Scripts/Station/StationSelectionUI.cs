using UnityEngine;
using UnityEngine.UI;

public class StationSelectionUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject selectionPanel;
    public Button anvilButton;
    public Button quarryButton;
    public Button loomButton;
    public Button armorStandButton;
    public Button workbenchButton;

    private CraftStation _currentStation;

    private void Start()
    {
        // Скрываем панель при старте
        selectionPanel.SetActive(false);

        // Назначаем обработчики кнопок
        anvilButton.onClick.AddListener(() => SelectStationType(CraftStationType.Anvil));
        quarryButton.onClick.AddListener(() => SelectStationType(CraftStationType.Quarry));
        loomButton.onClick.AddListener(() => SelectStationType(CraftStationType.Loom));
        armorStandButton.onClick.AddListener(() => SelectStationType(CraftStationType.ArmorStand));
        workbenchButton.onClick.AddListener(() => SelectStationType(CraftStationType.Workbench));
    }

    // Показать меню выбора для конкретной станции
    public void ShowForStation(CraftStation station)
    {
        _currentStation = station;
        selectionPanel.SetActive(true);
    }

    // Выбор типа станции
    private void SelectStationType(CraftStationType type)
    {
        if (_currentStation != null)
        {
            _currentStation.ChangeStationType(type);
        }
        Hide();
    }

    // Скрыть меню
    public void Hide()
    {
        selectionPanel.SetActive(false);
        _currentStation = null;
    }
}
