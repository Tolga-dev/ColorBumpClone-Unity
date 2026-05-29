using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class ObjectPool<T> : Singleton<ObjectPool<T>> where T : Transform
    {
        [SerializeField] private T poolObject;
        [SerializeField] private int poolSize;
    
        private List<T> _pool;
    
        public override void Awake()
        {
            base.Awake();
            FillThePool();
        }

        private void FillThePool()
        {
            _pool = new List<T>();

            for (int i = 0; i < poolSize; i++)
            {
                var objectForPool = Instantiate(poolObject, transform);
                objectForPool.gameObject.SetActive(false);
                _pool.Add(objectForPool);
            }
        }

        public T GetObject()
        {
            for (int i = 0; i < poolSize; i++)
            {
                if (!_pool[i].gameObject.activeInHierarchy)
                {
                    _pool[i].gameObject.SetActive(true);
                    return _pool[i];
                }
            }

            return null;
        }

        public void BringObject(T bring, float disableTime)
        {
            StartCoroutine(BringObjectRoutine(bring, disableTime));
        }
        public void BringObject(T bring)
        {
            bring.gameObject.SetActive(false);
        }
        private IEnumerator BringObjectRoutine(T bringedObject, float time)
        {
            yield return new WaitForSeconds(time);

            bringedObject.gameObject.SetActive(false);
        }

        public void CallBackAllObjects()
        {
            for (int i = 0; i < poolSize; i++)
            {
                _pool[i].gameObject.SetActive(false);
            }
        }
    }
}

