[System.Serializable]
public class CraftRecipe
{
    public ItemType itemType;
    public float craftTime; // Время крафта в секундах
    public int outputAmount = 1; // Количество на выходе
}