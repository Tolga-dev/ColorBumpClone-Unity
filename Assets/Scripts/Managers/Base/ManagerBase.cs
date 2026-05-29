using Core;
using UnityEngine;

namespace Managers.Base
{
    public class ManagerBase : MonoBehaviour
    {
        protected GameManager GameManager;
        public virtual void Starter(GameManager gameManager)
        {
            GameManager = gameManager;
        }
        
    }
}