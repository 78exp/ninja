using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    [System.Serializable]
    public class OrderItem
    {
        public ItemType itemType;
        public int requiredAmount;
        [HideInInspector] public int currentAmount;
    }

    [System.Serializable]
    public class WaveOrder
    {
        public int waveNumber;
        public List<OrderItem> requiredItems;
        public float timeLimit;
    }

    [Header("Current Wave")]
    public List<WaveOrder> waves;
    public int currentWaveIndex = 0;
    public float timeRemaining;
    public bool isWaveActive = false;

    [Header("UI References")]
    public Text waveText;
    public Text timerText;
    public List<GameObject> orderSlots; // 5 слотов которые мы создали вручную

    private void Start()
    {
        StartWave(0);
    }

    private void Update()
    {
        if (isWaveActive)
        {
            UpdateTimer();
        }
    }

    public void StartWave(int waveIndex)
    {
        if (waveIndex >= waves.Count) return;

        currentWaveIndex = waveIndex;
        timeRemaining = waves[waveIndex].timeLimit;
        isWaveActive = true;

        // Сбрасываем прогресс
        foreach (var orderItem in waves[waveIndex].requiredItems)
        {
            orderItem.currentAmount = 0;
        }

        UpdateUI();
        Debug.Log($"Started Wave {waves[waveIndex].waveNumber}");
    }

    private void UpdateTimer()
    {
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            FailWave();
        }

        UpdateTimerUI();
    }

    public void OnItemCrafted(ItemType itemType)
    {
        if (!isWaveActive) return;

        var currentWave = waves[currentWaveIndex];

        foreach (var orderItem in currentWave.requiredItems)
        {
            if (orderItem.itemType == itemType && orderItem.currentAmount < orderItem.requiredAmount)
            {
                orderItem.currentAmount++;
                UpdateUI();
                CheckWaveCompletion();
                return;
            }
        }
    }

    private void CheckWaveCompletion()
    {
        var currentWave = waves[currentWaveIndex];
        bool allCompleted = true;

        foreach (var orderItem in currentWave.requiredItems)
        {
            if (orderItem.currentAmount < orderItem.requiredAmount)
            {
                allCompleted = false;
                break;
            }
        }

        if (allCompleted)
        {
            CompleteWave();
        }
    }

    private void CompleteWave()
    {
        isWaveActive = false;
        Debug.Log($" Wave {waves[currentWaveIndex].waveNumber} Completed!");

        if (currentWaveIndex + 1 < waves.Count)
        {
            StartWave(currentWaveIndex + 1);
        }
        else
        {
            Debug.Log(" ALL WAVES COMPLETED!");
        }
    }

    private void FailWave()
    {
        isWaveActive = false;
        Debug.Log($" Wave {waves[currentWaveIndex].waveNumber} Failed!");

        int checkpointWave = (currentWaveIndex / 10) * 10;
        StartWave(checkpointWave);
    }

    private void UpdateUI()
    {
        // Обновляем текст волны
        if (waveText != null)
            waveText.text = $"Wave: {waves[currentWaveIndex].waveNumber}";

        // Обновляем слоты заказов
        UpdateOrderSlots();
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void UpdateOrderSlots()
    {
        var currentWave = waves[currentWaveIndex];

        // Выключаем все слоты
        foreach (var slot in orderSlots)
        {
            slot.SetActive(false);
        }

        // Включаем и настраиваем нужные слоты
        for (int i = 0; i < currentWave.requiredItems.Count && i < orderSlots.Count; i++)
        {
            var orderItem = currentWave.requiredItems[i];
            var slot = orderSlots[i];

            slot.SetActive(true);

            // Находим текстовые компоненты в слоте
            Text[] texts = slot.GetComponentsInChildren<Text>();
            if (texts.Length >= 2)
            {
                texts[0].text = orderItem.itemType.ToString(); // Название
                texts[1].text = $"{orderItem.currentAmount}/{orderItem.requiredAmount}"; // Прогресс
            }
        }
    }
}
