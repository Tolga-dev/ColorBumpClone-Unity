using System.ComponentModel;
using Core;
using Managers.Base;
using SoScripts;
using UnityEngine;

namespace Managers
{
    [Description("This script is responsible for the camera movement.")]
    public class CameraManager : ManagerBase
    {
        private GamePlayConfigurations _gamePlayConfigurations;
        private Vector3 _camVel;

        public override void Starter(GameManager gameManager)
        {
            base.Starter(gameManager);
            _gamePlayConfigurations = gameManager.saveManager.GamePlayConfigurations;
        }
    
        private void Update()
        {
            if (GameManager.playerManager.canMove)
                transform.position += Vector3.forward * _gamePlayConfigurations.cameraSpeed;

            _camVel = Vector3.forward * _gamePlayConfigurations.cameraSpeed;
        }
    
        public Vector3 GetCamSpeed() => _camVel;

    }
}
