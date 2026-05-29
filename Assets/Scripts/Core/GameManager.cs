using System.Collections;
using Controllers;
using Managers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Core
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Managers")]
        public PlayerManager playerManager;
        public SaveManager saveManager;
        public CameraManager cameraManager;
        
        [Header("Controllers")]
        public LevelController levelController;
        public GameUIController gameUIController;
        
        private void Start()
        {
            cameraManager.Starter(this);
            levelController.Starter(this);
            gameUIController.Starter(this);
            saveManager.Starter();
        }
        
    }
}

