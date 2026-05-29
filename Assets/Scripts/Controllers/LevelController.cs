using System;
using System.Collections;
using Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Controllers
{
    [Serializable]
    public class LevelController
    {
        public LevelSpawner levelSpawner;
        protected GameManager GameManager;
        public static UnityAction ActionGameStart, ActionGameOver, ActionLevelPassed;
        public bool gameOver, finish;
        
        public void Starter(GameManager gameManagerInGame)
        {
            GameManager = gameManagerInGame;
            levelSpawner.Starter(gameManagerInGame);
        }

        public void Update()
        {
            if(gameOver || finish) return;
            
            GameManager.playerManager.Updater();
        }
        
        public void NextLevel()
        {
            gameOver = false;
            finish = false;
            
            var playerManager = GameManager.playerManager;
            playerManager.meshRenderer.enabled = false;
            playerManager.collider.enabled = false;
            
            PlayerPrefs.SetInt("Level", PlayerPrefs.GetInt("Level", 1) + 1);
            // yield return new WaitForSeconds(1);
            SceneManager.LoadScene("Level" + PlayerPrefs.GetInt("Level"));
        }

        public void StartGame()
        {
            var playerManager = GameManager.playerManager;
            playerManager.canMove = true;
        }
        
        public void Pause() => Time.timeScale = 0;

        public void Resume() => Time.timeScale = 1;
    }
}