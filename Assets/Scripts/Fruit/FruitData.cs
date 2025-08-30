using UnityEngine;

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// ScriptableObject to hold data for each fruit type.
    /// </summary>
    [CreateAssetMenu(fileName = "FruitData", menuName = "ScriptableObjects/FruitData", order = 1)]
    public class FruitData : ScriptableObject
    {
        [Header("Fruit Properties")]
        public FruitType fruitType;
        public string fruitName;
        public float radius;
        public float mass;
        public int scoreValue;
        public Vector3 scale = Vector3.one; // Default scale is (1,1,1)

        [Header("Visuals")]
        public Sprite sprite;

        [Header("Audio")]
        public AudioClip mergeSfx; // Optional: Specific merge sound for this fruit type

        [Header("Evolution")]
        public FruitType nextFruitType;
        public bool isLastEvolutionStage => fruitType == FruitType.Watermelon;
    }
}