using System;
using Managers;
using UnityEngine;
using UnityEngine.Serialization;

namespace Controllers
{
    [Serializable]
    public class PlayerInputController
    {
        protected PlayerManager PlayerManager;

        public Vector3 lastMousePos;
        public Vector3 direction;
        
        public float sensivity = .16f, clampDelta = 42f;

        public bool isPressedDown;
        public bool isPressed;
        
        public PlayerInputController(PlayerManager playerManager)
        {
            PlayerManager = playerManager;
        }

        public void Update()
        {
            isPressedDown = Input.GetMouseButtonDown(0);
            isPressed = Input.GetMouseButton(0);
            
            if (isPressedDown)
            {
                lastMousePos = Input.mousePosition;
            }
            if (isPressed)
            {
                var mouseDelta = lastMousePos - Input.mousePosition;
                lastMousePos = Input.mousePosition; // Update last position
                direction = new Vector3(mouseDelta.x, 0, mouseDelta.y);
            }
        }
    }
}