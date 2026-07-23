using System.Collections.Generic;
using UnityEngine;

namespace GettingFat.Food
{
    [CreateAssetMenu(fileName = "FoodDatabase", menuName = "GettingFat/Food Database")]
    public class FoodDatabase : ScriptableObject
    {
        public List<FoodData> foods = new List<FoodData>();

        public FoodData GetRandom()
        {
            if (foods == null || foods.Count == 0)
            {
                Debug.LogWarning("FoodDatabase ‚ª‹ó‚Å‚·");
                return null;
            }

            int index = Random.Range(0, foods.Count);
            return foods[index];
        }
    }
}
