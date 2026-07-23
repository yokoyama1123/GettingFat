using UnityEngine;

namespace GettingFat.Food
{
    [CreateAssetMenu(fileName = "Food_", menuName = "GettingFat/Food Data", order = 0)]
    public class FoodData : ScriptableObject
    {
        [Header("表示内容")]
        public string id;
        public string displayName;

        [Header("見た目")]
        public GameObject prefab;

        [Header("スコア")]
        public int scoreValue = 0;

        [Header("SE")]
        public AudioClip eatSE;
        [Range(0f, 1f)]
        public float eatSEVolume = 0.8f;

        [Header("サイズ")]
        public Vector3 prefabLocalScale = Vector3.one;
    }
}
