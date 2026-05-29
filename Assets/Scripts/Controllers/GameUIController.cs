using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Controllers
{
    [Serializable]
    public class GameUIController
    {
        protected GameManager GameManager;

        [Header("End Game UI Elements")] 
        public Transform endGamePanel;
        public Button nextLevelButton;
        public TextMeshProUGUI recordText;
        public Button rePlayLevelButton;
        public Button startGame;
        
        [Header("In Game UI Elements")] 
        public Transform inGamePanel;
        public Button reloadLevelButton;
        public TextMeshProUGUI pointText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI levelNameText;
        
        public void Starter(GameManager gameManagerInGame)
        {
            GameManager = gameManagerInGame;
            AssignButtons();
        }

        private void AssignButtons()
        {
            startGame.onClick.AddListener(GameManager.levelController.StartGame);
            reloadLevelButton.onClick.AddListener(ReloadLevel);
            nextLevelButton.onClick.AddListener(NextLevel);
        }

        public void NextLevel()
        {
            GameManager.levelController.NextLevel();
            ResetInGameUI();

        }

        public void RePlayLevel()
        {
            
        }
        public void ReloadLevel()
        {
            
        }
        
        private void ResetInGameUI()
        {
            pointText.text = "0";
            levelText.text = "1";
            levelNameText.text = "Level 1";
        }        
        
    }
    
}