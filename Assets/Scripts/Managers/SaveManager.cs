using Core;
using SoScripts;
using UnityEngine;

// save player data, current states, and ui properties
namespace Managers
{
    public class SaveManager : Singleton<SaveManager>
    {
        [SerializeField] private GamePlayConfigurations gamePlayConfigurations;
        public GamePlayConfigurations GamePlayConfigurations => gamePlayConfigurations;
        
        public void Starter()
        {
            LoadGamePlayConfigurations();
        }
        public void SaveGamePlayConfigurations()
        {
            string json = JsonUtility.ToJson(GamePlayConfigurations);
            PlayerPrefs.SetString(gamePlayConfigurations.configKey, json);
            PlayerPrefs.Save();
            Debug.Log("GamePlayConfigurations saved!");
        }

        public void LoadGamePlayConfigurations()
        {
            var configKey = gamePlayConfigurations.configKey;
            if (PlayerPrefs.HasKey(configKey))
            {
                string json = PlayerPrefs.GetString(configKey);
                GamePlayConfigurations configurations = ScriptableObject.CreateInstance<GamePlayConfigurations>();
                JsonUtility.FromJsonOverwrite(json, configurations);
            }
        }
    }
}