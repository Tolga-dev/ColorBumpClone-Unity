using System;
using Core;
using Objects;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Controllers
{
    [Serializable]
    public class LevelSpawner
    {
        protected GameManager GameManager;
        public Transform spawnPoint;
        public Vector3 offsetPerPlatform;
        public float startPointOffset;

        public void Starter(GameManager gameManagerInGame)
        {
            GameManager = gameManagerInGame;

            SpawnLevel();
        }

        public void SpawnLevel()
        {
            var configurations = GameManager.saveManager.GamePlayConfigurations;

            var startPlatform = configurations.gameObjectPrefabs.GetObjectByName(configurations.startGamePlatformName);
            var endPlatform = configurations.gameObjectPrefabs.GetObjectByName(configurations.endGamePlatformName);
            var groundPlatform = configurations.gameObjectPrefabs.GetObjectByName(configurations.groundGamePlatformName);
            var levelPrefabs = configurations.gameObjectPrefabs.GetObjectByName(configurations.GetLevelPrefabsName());

            var numberOfPrefabAmount = configurations.NumberOfSpawningLevelAmount();
            var currentPosition = spawnPoint.position;

            Object.Instantiate(startPlatform.GetInitElement(), currentPosition, Quaternion.identity);
            currentPosition.z += startPointOffset;

            for (int i = 0; i < numberOfPrefabAmount; i++)
            {
                var currentIndex = UnityEngine.Random.Range(0, levelPrefabs.prefabs.Count);
                var randomPrefab = levelPrefabs.prefabs[currentIndex];
                
                var createdGroundPlatform = Object.Instantiate(groundPlatform.GetInitElement(), currentPosition, Quaternion.identity);
                var platformObject = createdGroundPlatform.GetComponent<PlatformObject>();
                Object.Instantiate(randomPrefab, platformObject.spawnPoint.position, Quaternion.identity);
                
                currentPosition += offsetPerPlatform;
            }
            
            currentPosition -= offsetPerPlatform;
            currentPosition.z += startPointOffset;

            Object.Instantiate(endPlatform.GetInitElement(), currentPosition, Quaternion.identity);
        }
        
        
    }        
}