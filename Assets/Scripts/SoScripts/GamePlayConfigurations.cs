using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace SoScripts
{
    [CreateAssetMenu(fileName = "GamePlayConfigurations", menuName = "Configurations/GamePlayConfigurations", order = 0)]
    public class GamePlayConfigurations : ScriptableObject
    {
        // colors
        public List<ColorMaterial> colorMaterials = new List<ColorMaterial>();

        // game objects 
        public GameObjectPrefabs gameObjectPrefabs = new GameObjectPrefabs();
        // cam
        public float cameraSpeed;

        // npc
        public float speed;
        public string playerTag;
        
        // general game
        public string gameFinishedTag;
        public string obstacleTag;
        public int currentLevelIndex = 0;
        
        // Save key
        public string configKey = "GamePlayConfigurations";
        public string startGamePlatformName;
        public string endGamePlatformName;
        public string easyPlatformsName;
        public string mediumPlatformsName;
        public string hardPlatformsName;
        public string groundGamePlatformName;

        public ColorMaterial GetColorByName(string colorName)
        {
            foreach (var colorMaterial in colorMaterials)
            {
                if(colorMaterial.key == colorName)
                    return colorMaterial;
            }
            return null;
        }
        public string GetLevelPrefabsName()
        {
            return currentLevelIndex switch
            {
                < 25 => easyPlatformsName,
                < 50 => mediumPlatformsName,
                _ => hardPlatformsName
            };
        }

        public int NumberOfSpawningLevelAmount()
        {
            return currentLevelIndex + 2;
        }
    }
    [Serializable]
    public class GameObjectPrefabs
    {
        public GameObjectPrefabDataBase startPrefab;
        public GameObjectPrefabDataBase groundPrefab;
        public GameObjectPrefabDataBase endPrefab;
        
        public GameObjectPrefabDataBase easyPrefabs;
        public GameObjectPrefabDataBase mediumPrefabs;
        public GameObjectPrefabDataBase hardPrefabs;
        
        public GameObjectPrefabDataBase GetObjectByName(string objectName)
        {
            if (objectName == startPrefab.key)
                return startPrefab;
            if(objectName == endPrefab.key)
                return endPrefab;
            if(objectName == groundPrefab.key)
                return groundPrefab;
            
            if(objectName == easyPrefabs.key)
                return easyPrefabs;
            if(objectName == mediumPrefabs.key)
                return easyPrefabs;
            if(objectName == hardPrefabs.key)
                return easyPrefabs;
            return null;
        }
    }
    
    [Serializable]
    public class GameObjectPrefabDataBase : DataBase
    {
        public List<GameObject> prefabs;

        public GameObject GetInitElement()
        {
            return prefabs[0];
        }
    }
    
    [Serializable]
    public class ColorMaterial : DataBase
    {
        public Material colorMaterial;
    }
    
    [Serializable]
    public class DataBase
    {
        public string key;
    }
    
    
}