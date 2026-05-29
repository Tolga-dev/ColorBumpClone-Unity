using Controllers;
using Core;
using Managers.Base;
using SoScripts;
using UnityEngine;

namespace Managers
{
    public class PlayerManager : ManagerBase
    {
        public PlayerInputController playerInputController;
        private GamePlayConfigurations _gamePlayConfigurations;

        public GameObject breakablePlayer;
        public float bounds = 5;

        public Rigidbody rb;
        public MeshRenderer meshRenderer;
        public Collider collider;
        
        public bool canMove;

        public override void Starter(GameManager gameManager)
        {
            base.Starter(gameManager);
            _gamePlayConfigurations = gameManager.saveManager.GamePlayConfigurations;
            playerInputController = new PlayerInputController(this);
        }
        public void Updater()
        {
            PlayerMovement();
            playerInputController.Update();
        }

        private void PlayerMovement()
        {
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, -bounds, bounds), 
                transform.position.y, transform.position.z);
            
            if (canMove)       
                transform.position += GameManager.cameraManager.GetCamSpeed();
            
            if (playerInputController.isPressed)
            {
                var moveForce = Vector3.ClampMagnitude(playerInputController.direction
                    , playerInputController.clampDelta);
                rb.AddForce(-moveForce * playerInputController.sensivity - rb.velocity / 5f, ForceMode.VelocityChange);

                canMove = true;
            }
            else
            {
                canMove = false;
            }
            
            rb.velocity.Normalize();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(_gamePlayConfigurations.gameFinishedTag))
            {
                GameFinished();
            }
            if (other.CompareTag(_gamePlayConfigurations.obstacleTag))
            {
                GameOver();
            }
        }

        private void GameFinished()
        {
            var level = GameManager.levelController;

            canMove = false;
            level.finish = true;
            level.NextLevel();
        }

        private void GameOver()
        {
            GameManager.levelController.gameOver = true;

            meshRenderer.enabled = false;
            collider.enabled = false;
            
            GameObject shatterSphere = Instantiate(breakablePlayer, transform.position, Quaternion.identity);
            foreach (Transform item in shatterSphere.transform)
            {
                item.GetComponent<Rigidbody>().AddForce(Vector3.forward * 5, ForceMode.Impulse);
            }
        }
        
        
    }
}
