using UnityEngine;
using System.Collections.Generic;

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// Singleton service to manage fruit data.
    /// </summary>
    [CreateAssetMenu(fileName = "FruitDatabase", menuName = "ScriptableObjects/FruitDatabase", order = 2)]
    public class FruitDatabase : ScriptableObject
    {
        [Header("Fruit Data")]
        [Tooltip("List of all fruit data, ordered by their evolution stage.")]
        public List<FruitData> fruitDataList;

        private Dictionary<FruitType, FruitData> _fruitDataDict;

        private void OnEnable()
        {
            InitializeDictionary();
        }

        private void InitializeDictionary()
        {
            _fruitDataDict = new Dictionary<FruitType, FruitData>();
            foreach (var data in fruitDataList)
            {
                if (!_fruitDataDict.ContainsKey(data.fruitType))
                {
                    _fruitDataDict[data.fruitType] = data;
                }
                else
                {
                    Debug.LogWarning($"Duplicate FruitType found in database: {data.fruitType}. Skipping.");
                }
            }
        }

        /// <summary>
        /// Get the FruitData for a specific fruit type.
        /// </summary>
        /// <param name="type">The type of fruit to get data for.</param>
        /// <returns>The FruitData for the specified type, or null if not found.</returns>
        public FruitData GetFruitData(FruitType type)
        {
            if (_fruitDataDict != null && _fruitDataDict.TryGetValue(type, out FruitData data))
            {
                return data;
            }
            
            Debug.LogWarning($"FruitData not found for type: {type}");
            return null;
        }

        /// <summary>
        /// Get the next evolution stage for a fruit type.
        /// </summary>
        /// <param name="currentType">The current fruit type.</param>
        /// <returns>The next fruit type in the evolution chain, or the same type if it's the final stage.</returns>
        public FruitType GetNextFruitType(FruitType currentType)
        {
            FruitData data = GetFruitData(currentType);
            if (data != null && !data.isLastEvolutionStage)
            {
                return data.nextFruitType;
            }
            return currentType; // Return same type if it's the last stage or data not found
        }
    }
}