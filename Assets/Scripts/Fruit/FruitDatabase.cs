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
            // Always initialize the dictionary when the object is enabled
            InitializeDictionary();
        }

        private void OnDisable()
        {
            // Clear the dictionary when the object is disabled
            _fruitDataDict = null;
        }

        private void InitializeDictionary()
        {
            Debug.Log("Initializing FruitDatabase dictionary...");
            
            // Check if the list is assigned to avoid NullReferenceException
            if (fruitDataList == null)
            {
                Debug.LogError("FruitDataList is not assigned in the FruitDatabase. Please assign the list in the inspector.");
                return;
            }

            Debug.Log($"FruitDataList has {fruitDataList.Count} entries.");
            
            _fruitDataDict = new Dictionary<FruitType, FruitData>();
            
            for (int i = 0; i < fruitDataList.Count; i++)
            {
                var data = fruitDataList[i];
                
                // Check for null data in the list
                if (data == null)
                {
                    Debug.LogWarning($"Null FruitData found at index {i} in the list. Skipping.");
                    continue;
                }

                Debug.Log($"Adding fruit data: {data.fruitName} (Type: {data.fruitType}) at index {i}");
                
                if (!_fruitDataDict.ContainsKey(data.fruitType))
                {
                    _fruitDataDict[data.fruitType] = data;
                }
                else
                {
                    Debug.LogWarning($"Duplicate FruitType found in database: {data.fruitType}. Skipping.");
                }
            }
            
            Debug.Log($"FruitDatabase dictionary initialized with {_fruitDataDict.Count} entries.");
        }

        /// <summary>
        /// Get the FruitData for a specific fruit type.
        /// </summary>
        /// <param name="type">The type of fruit to get data for.</param>
        /// <returns>The FruitData for the specified type, or null if not found.</returns>
        public FruitData GetFruitData(FruitType type)
        {
            Debug.Log($"GetFruitData called for type: {type} ({(int)type})");
            
            if (_fruitDataDict == null)
            {
                Debug.LogWarning("FruitData dictionary is null!");
                return null;
            }
            
            Debug.Log($"FruitData dictionary has {_fruitDataDict.Count} entries.");
            
            if (_fruitDataDict.TryGetValue(type, out FruitData data))
            {
                Debug.Log($"Found FruitData for type: {type}");
                return data;
            }
            
            // Log all entries in the dictionary for debugging
            string dictEntries = "Dictionary entries: ";
            foreach (var kvp in _fruitDataDict)
            {
                dictEntries += $"{kvp.Key} ({(int)kvp.Key}): {kvp.Value?.fruitName}, ";
            }
            Debug.Log(dictEntries);
            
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
            Debug.Log($"GetNextFruitType called for type: {currentType} ({(int)currentType})");
            FruitData data = GetFruitData(currentType);
            if (data != null && !data.isLastEvolutionStage)
            {
                Debug.Log($"Next fruit type for {currentType} is {data.nextFruitType}");
                return data.nextFruitType;
            }
            Debug.Log($"Returning same type {currentType} as next fruit type");
            return currentType; // Return same type if it's the last stage or data not found
        }
    }
}