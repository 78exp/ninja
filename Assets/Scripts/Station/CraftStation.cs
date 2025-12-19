using UnityEngine;
using System.Collections.Generic;

public enum CraftStationType
{
    Empty,
    Anvil,
    Quarry,
    Loom,
    ArmorStand,
    Workbench
}

public class CraftStation : MonoBehaviour
{
    [Header("Basic Settings")]
    public CraftStationType StationType;
    public bool IsOccupied = false;

    [Header("Crafting")]
    public ItemType currentCraftItem;
    public float craftTimer = 0f;
    public float currentCraftTime = 0f;
    public bool isCrafting = false;

    [Header("Visuals")]
    public GameObject PlusIcon;

    [Header("Spawn Point")]
    public Transform stationSpawnPoint;

    [Header("Station Prefabs")]
    public GameObject AnvilPrefab;
    public GameObject QuarryPrefab;
    public GameObject LoomPrefab;
    public GameObject ArmorStandPrefab;
    public GameObject WorkbenchPrefab;

    [Header("UI Reference")]
    public StationSelectionUI SelectionUI;

    [Header("References")]
    public ProgressBar craftProgressBar;
    private DragAndDrop currentWorker;
    private GameObject _currentStationVisual;

    // Рецепты для каждой станции
    private Dictionary<CraftStationType, List<(ItemType item, float time)>> recipes = new Dictionary<CraftStationType, List<(ItemType, float)>>
    {
        {
            CraftStationType.Quarry, new List<(ItemType, float)>
            {
                (ItemType.Iron, 3f),
                (ItemType.Gold, 5f),
                (ItemType.Emerald, 8f),
                (ItemType.Diamond, 12f)
            }
        },
        {
            CraftStationType.Loom, new List<(ItemType, float)>
            {
                (ItemType.SimpleCloth, 4f),
                (ItemType.EliteCloth, 7f)
            }
        },
        {
            CraftStationType.Workbench, new List<(ItemType, float)>
            {
                (ItemType.ProcessedWood, 4f),
                (ItemType.EliteProcessedWood, 8f)
            }
        },
        {
            CraftStationType.Anvil, new List<(ItemType, float)>
            {
                (ItemType.IronSheets, 5f),
                (ItemType.GoldSheets, 8f),
                (ItemType.KatanaWithoutScuba0, 10f),
                (ItemType.KatanaWithoutScuba1, 12f),
                (ItemType.KatanaWithoutScuba2, 14f),
                (ItemType.KatanaWithoutScuba3, 16f),
                (ItemType.KatanaWithoutScuba4, 18f),
                (ItemType.KatanaWithScuba0, 15f),
                (ItemType.KatanaWithScuba1, 17f),
                (ItemType.KatanaWithScuba2, 19f),
                (ItemType.KatanaWithScuba3, 21f),
                (ItemType.KatanaWithScuba4, 23f)
            }
        },
        {
            CraftStationType.ArmorStand, new List<(ItemType, float)>
            {
                (ItemType.IronHelmet, 6f),
                (ItemType.IronChestplate, 8f),
                (ItemType.IronLeggings, 7f),
                (ItemType.IronBoots, 5f),
                (ItemType.GoldHelmet, 10f),
                (ItemType.GoldChestplate, 12f),
                (ItemType.GoldLeggings, 11f),
                (ItemType.GoldBoots, 9f),
                (ItemType.EmeraldHelmet, 14f),
                (ItemType.EmeraldChestplate, 16f),
                (ItemType.EmeraldLeggings, 15f),
                (ItemType.EmeraldBoots, 13f),
                (ItemType.DiamondHelmet, 18f),
                (ItemType.DiamondChestplate, 20f),
                (ItemType.DiamondLeggings, 19f),
                (ItemType.DiamondBoots, 17f)
            }
        }
    };

    private void Start()
    {
        UpdateVisuals();
    }

    private void Update()
    {
        if (isCrafting && IsOccupied)
        {
            craftTimer += Time.deltaTime;

            if (craftProgressBar != null)
            {
                float progress = craftTimer / currentCraftTime;
                craftProgressBar.SetProgress(progress);
            }

            if (craftTimer >= currentCraftTime)
            {
                CompleteCraft();
            }
        }
    }

    private void UpdateVisuals()
    {
        if (PlusIcon != null)
            PlusIcon.SetActive(_currentStationVisual == null);
    }

    private void OnMouseDown()
    {
        if (!IsOccupied)
        {
            if (_currentStationVisual == null)
            {
                if (SelectionUI != null)
                {
                    SelectionUI.ShowForStation(this);
                }
            }
            else
            {
                ShowStationMenu();
            }
        }
    }

    public void ChangeStationType(CraftStationType newType)
    {
        StationType = newType;

        if (_currentStationVisual != null)
            Destroy(_currentStationVisual);

        GameObject prefabToSpawn = GetPrefabForType(newType);
        if (prefabToSpawn != null)
        {
            // Используем точку спавна если она назначена, иначе позицию самого объекта
            Vector3 spawnPosition = stationSpawnPoint != null ?
                stationSpawnPoint.position : transform.position;

            _currentStationVisual = Instantiate(prefabToSpawn, spawnPosition, transform.rotation, transform);
        }

        UpdateVisuals();
        Debug.Log($"Station changed to: {newType}");
    }

    private GameObject GetPrefabForType(CraftStationType type)
    {
        switch (type)
        {
            case CraftStationType.Anvil: return AnvilPrefab;
            case CraftStationType.Quarry: return QuarryPrefab;
            case CraftStationType.Loom: return LoomPrefab;
            case CraftStationType.ArmorStand: return ArmorStandPrefab;
            case CraftStationType.Workbench: return WorkbenchPrefab;
            default: return null;
        }
    }

    public void AssignWorker(DragAndDrop worker)
    {
        if (IsOccupied) return;

        currentWorker = worker;
        IsOccupied = true;
        StartCrafting();
    }

    public void StartCrafting()
    {
        if (recipes.ContainsKey(StationType) && recipes[StationType].Count > 0)
        {
            var recipe = recipes[StationType][0];
            currentCraftItem = recipe.item;
            currentCraftTime = recipe.time;
            craftTimer = 0f;
            isCrafting = true;

            if (craftProgressBar != null)
            {
                craftProgressBar.gameObject.SetActive(true);
                Debug.Log("ProgressBar activated!");
            }
            else
            {
                Debug.LogError("ProgressBar is not assigned!");
            }

            Debug.Log($"Started crafting: {currentCraftItem}");
        }
        else
        {
            Debug.LogError($"No recipes for station type: {StationType}");
        }
    }

    private void CompleteCraft()
    {
        Debug.Log($" CRAFTED: {currentCraftItem}");
        OrderManager orderManager = FindAnyObjectByType<OrderManager>();
        if (orderManager != null)
        {
            orderManager.OnItemCrafted(currentCraftItem);
        }
        craftTimer = 0f;
        StartCrafting();
    }

    public void StopCrafting()
    {
        isCrafting = false;
        craftTimer = 0f;

        if (craftProgressBar != null)
            craftProgressBar.slider.gameObject.SetActive(false);
    }

    public void ReleaseWorker()
    {
        currentWorker = null;
        IsOccupied = false;
        StopCrafting();
    }

    private void ShowStationMenu()
    {
        Debug.Log("Show upgrade/speed menu for occupied station");
    }
}