using Core;
using Managers;
using Managers.Base;
using SoScripts;
using UnityEngine;

namespace Objects
{
    public class InGameObject : ManagerBase
    {
        private GamePlayConfigurations _gamePlayConfigurations;
        private float _minX, _maxX;
        private bool _isStopped;
        
        public float distance;
        public bool moveRight;
        public bool isStationary;

        public override void Starter(GameManager gameManager)
        {
            base.Starter(gameManager);
            _gamePlayConfigurations = gameManager.saveManager.GamePlayConfigurations;
            _maxX = transform.position.x + distance;
            _minX = transform.position.x - distance;
        }
        
        private void Update()
        {
            if (_isStopped || isStationary) return;

            var direction = moveRight ? Vector3.right : Vector3.left;
            transform.position += direction * (_gamePlayConfigurations.speed * Time.deltaTime);

            if (transform.position.x >= _maxX)
                moveRight = false;

            if (transform.position.x <= _minX)
                moveRight = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(_gamePlayConfigurations.playerTag))
            {
                var rb = GetComponent<Rigidbody>();

                if (rb.velocity.magnitude > 1)
                {
                    _isStopped = true;
                    rb.freezeRotation = false;
                }
            }
        }
    }
}
