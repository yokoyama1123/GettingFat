using UnityEngine;
using GettingFat.Food;

public class FoodPickup : MonoBehaviour
{
    [SerializeField] private FoodData food;
    public FoodData Food => food;

    [Header("çÇÇ≥")]
    [SerializeField] private float labelHeight = 1.5f;

    private ScorePopup scorePopupPrefab;
    private ScorePopup labelInstance;

    public void SetFood(FoodData data)
    {
        food = data;
    }

    public void SetPopupPrefab(ScorePopup prefab)
    {
        scorePopupPrefab = prefab;
    }

    public void ShowLabelOnSpawn()
    {
        if (food == null) return;
        if (scorePopupPrefab == null)
        {
            Debug.LogWarning("ScorePopup Prefab Ç™ê›íËÇ≥ÇÍÇƒÇ¢Ç‹ÇπÇÒÅiSpawnerÇ©ÇÁìnÇµÇƒÇÀÅj");
            return;
        }
        if (labelInstance != null) return;

        bool isMeat = CompareTag("Meat");
        int value = isMeat ? food.scoreValue : -food.scoreValue;
        Color color = isMeat ? Color.red : Color.blue;

        labelInstance = Instantiate(scorePopupPrefab, transform);
        labelInstance.transform.localPosition = Vector3.up * labelHeight;
        labelInstance.transform.localRotation = Quaternion.identity;

        labelInstance.Setup(value, color, food.displayName);
    }
}
