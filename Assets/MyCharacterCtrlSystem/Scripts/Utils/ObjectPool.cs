using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyCharacterCtrlSystem.Utils
{
    /// <summary>
    /// 对象池 - 用于重用游戏对象，减少实例化和销毁的开销
    /// </summary>
    public class ObjectPool : Singleton<ObjectPool>
    {
        // 存储所有对象池的字典，键为预制体名称
        private Dictionary<string, Queue<GameObject>> objectPools = new Dictionary<string, Queue<GameObject>>();
        
        // 存储预制体引用的字典
        private Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        
        // 存储对象池配置的字典
        private Dictionary<string, PoolConfig> poolConfigs = new Dictionary<string, PoolConfig>();

        /// <summary>
        /// 对象池配置
        /// </summary>
        [Serializable]
        public class PoolConfig
        {
            public string poolName;
            public GameObject prefab;
            public int initialSize = 5;
            public int maxSize = 20;
            public bool autoExpand = true;
        }

        #region 公共方法

        /// <summary>
        /// 初始化对象池
        /// </summary>
        /// <param name="configs">对象池配置列表</param>
        public void InitializePools(List<PoolConfig> configs)
        {
            foreach (var config in configs)
            {
                CreatePool(config);
            }
            Debug.Log($"[ObjectPool] Initialized {configs.Count} pools");
        }

        /// <summary>
        /// 创建单个对象池
        /// </summary>
        /// <param name="config">对象池配置</param>
        public void CreatePool(PoolConfig config)
        {
            if (config.prefab == null)
            {
                Debug.LogError($"[ObjectPool] Prefab is null for pool {config.poolName}");
                return;
            }

            string poolName = config.poolName;
            
            // 如果池已存在，先清理
            if (objectPools.ContainsKey(poolName))
            {
                ClearPool(poolName);
            }

            // 创建新的队列
            objectPools[poolName] = new Queue<GameObject>();
            prefabs[poolName] = config.prefab;
            poolConfigs[poolName] = config;

            // 预创建对象
            for (int i = 0; i < config.initialSize; i++)
            {
                GameObject obj = CreateNewObject(poolName);
                objectPools[poolName].Enqueue(obj);
            }

            Debug.Log($"[ObjectPool] Created pool '{poolName}' with {config.initialSize} objects");
        }

        /// <summary>
        /// 从对象池获取对象
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        /// <param name="position">位置</param>
        /// <param name="rotation">旋转</param>
        /// <returns>获取到的游戏对象</returns>
        public GameObject GetObject(string poolName, Vector3 position = default, Quaternion rotation = default)
        {
            if (!objectPools.ContainsKey(poolName))
            {
                Debug.LogError($"[ObjectPool] Pool '{poolName}' does not exist");
                return null;
            }

            GameObject obj = null;
            Queue<GameObject> pool = objectPools[poolName];

            // 如果池中有对象，取出一个
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            // 如果池为空但允许自动扩展，创建新对象
            else if (poolConfigs[poolName].autoExpand)
            {
                obj = CreateNewObject(poolName);
                Debug.Log($"[ObjectPool] Expanded pool '{poolName}' with new object");
            }
            // 如果池为空且不允许自动扩展
            else
            {
                Debug.LogWarning($"[ObjectPool] Pool '{poolName}' is empty and auto-expand is disabled");
                return null;
            }

            // 设置对象状态
            obj.SetActive(true);
            obj.transform.position = position;
            obj.transform.rotation = rotation;

            // 调用对象的IPoolable接口（如果有）
            IPoolable poolable = obj.GetComponent<IPoolable>();
            poolable?.OnObjectSpawn();

            return obj;
        }

        /// <summary>
        /// 将对象返回到对象池
        /// </summary>
        /// <param name="obj">要返回的游戏对象</param>
        /// <param name="poolName">对象池名称（可选，会自动检测）</param>
        public void ReturnObject(GameObject obj, string poolName = null)
        {
            if (obj == null) return;

            // 如果没有提供池名称，尝试从对象获取
            if (string.IsNullOrEmpty(poolName))
            {
                poolName = GetPoolNameForObject(obj);
            }

            if (string.IsNullOrEmpty(poolName))
            {
                Debug.LogError("[ObjectPool] Cannot determine pool for object");
                return;
            }

            if (!objectPools.ContainsKey(poolName))
            {
                Debug.LogError($"[ObjectPool] Pool '{poolName}' does not exist");
                return;
            }

            Queue<GameObject> pool = objectPools[poolName];
            PoolConfig config = poolConfigs[poolName];

            // 如果池已满且不允许扩展，销毁对象
            if (pool.Count >= config.maxSize && !config.autoExpand)
            {
                Destroy(obj);
                Debug.Log($"[ObjectPool] Pool '{poolName}' is full, destroyed excess object");
                return;
            }

            // 调用对象的IPoolable接口（如果有）
            IPoolable poolable = obj.GetComponent<IPoolable>();
            poolable?.OnObjectReturn();

            // 重置对象状态
            obj.SetActive(false);
            obj.transform.SetParent(transform); // 将对象设置为池的子对象

            // 返回到池中
            pool.Enqueue(obj);
        }

        /// <summary>
        /// 预热对象池
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        /// <param name="count">预创建的对象数量</param>
        public void WarmPool(string poolName, int count)
        {
            if (!objectPools.ContainsKey(poolName))
            {
                Debug.LogError($"[ObjectPool] Pool '{poolName}' does not exist");
                return;
            }

            Queue<GameObject> pool = objectPools[poolName];
            PoolConfig config = poolConfigs[poolName];

            for (int i = 0; i < count && pool.Count < config.maxSize; i++)
            {
                GameObject obj = CreateNewObject(poolName);
                pool.Enqueue(obj);
            }

            Debug.Log($"[ObjectPool] Warmed pool '{poolName}' with {count} objects");
        }

        /// <summary>
        /// 清空对象池
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        public void ClearPool(string poolName)
        {
            if (!objectPools.ContainsKey(poolName)) return;

            Queue<GameObject> pool = objectPools[poolName];
            while (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                if (obj != null)
                {
                    Destroy(obj);
                }
            }

            objectPools.Remove(poolName);
            prefabs.Remove(poolName);
            poolConfigs.Remove(poolName);

            Debug.Log($"[ObjectPool] Cleared pool '{poolName}'");
        }

        /// <summary>
        /// 清空所有对象池
        /// </summary>
        public void ClearAllPools()
        {
            List<string> poolNames = new List<string>(objectPools.Keys);
            foreach (string poolName in poolNames)
            {
                ClearPool(poolName);
            }
            Debug.Log("[ObjectPool] Cleared all pools");
        }

        /// <summary>
        /// 获取对象池状态信息
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        /// <returns>状态信息字符串</returns>
        public string GetPoolStatus(string poolName)
        {
            if (!objectPools.ContainsKey(poolName)) return $"Pool '{poolName}' does not exist";

            Queue<GameObject> pool = objectPools[poolName];
            PoolConfig config = poolConfigs[poolName];

            return $"Pool '{poolName}': {pool.Count}/{config.maxSize} objects (Max: {config.maxSize}, AutoExpand: {config.autoExpand})";
        }

        /// <summary>
        /// 获取所有对象池状态信息
        /// </summary>
        /// <returns>所有状态信息字符串</returns>
        public string GetAllPoolsStatus()
        {
            string status = "=== Object Pool Status ===\n";
            foreach (string poolName in objectPools.Keys)
            {
                status += GetPoolStatus(poolName) + "\n";
            }
            return status;
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 创建新对象
        /// </summary>
        /// <param name="poolName">对象池名称</param>
        /// <returns>新创建的游戏对象</returns>
        private GameObject CreateNewObject(string poolName)
        {
            if (!prefabs.ContainsKey(poolName))
            {
                Debug.LogError($"[ObjectPool] No prefab found for pool '{poolName}'");
                return null;
            }

            GameObject obj = Instantiate(prefabs[poolName]);
            obj.SetActive(false);
            obj.transform.SetParent(transform); // 将对象设置为池的子对象
            
            // 添加PoolIdentifier组件用于标识对象属于哪个池
            PoolIdentifier identifier = obj.GetComponent<PoolIdentifier>();
            if (identifier == null)
            {
                identifier = obj.AddComponent<PoolIdentifier>();
            }
            identifier.poolName = poolName;
            
            return obj;
        }

        /// <summary>
        /// 获取对象所属的池名称
        /// </summary>
        /// <param name="obj">游戏对象</param>
        /// <returns>池名称</returns>
        private string GetPoolNameForObject(GameObject obj)
        {
            PoolIdentifier identifier = obj.GetComponent<PoolIdentifier>();
            return identifier?.poolName;
        }

        #endregion

        protected override void OnSingletonAwake()
        {
            Debug.Log("[ObjectPool] Object Pool initialized");
        }
    }

    /// <summary>
    /// 对象池标识组件 - 用于标识对象属于哪个池
    /// </summary>
    public class PoolIdentifier : MonoBehaviour
    {
        [HideInInspector]
        public string poolName;
    }

    /// <summary>
    /// 可池化对象接口 - 实现此接口的对象可以在从池中获取和返回时执行特定逻辑
    /// </summary>
    public interface IPoolable
    {
        /// <summary>
        /// 对象从池中获取时调用
        /// </summary>
        void OnObjectSpawn();
        
        /// <summary>
        /// 对象返回到池时调用
        /// </summary>
        void OnObjectReturn();
    }

    /// <summary>
    /// 对象池扩展方法 - 提供便捷的对象池操作
    /// </summary>
    public static class ObjectPoolExtensions
    {
        /// <summary>
        /// 从对象池获取对象并设置父对象
        /// </summary>
        public static GameObject GetObjectWithParent(this ObjectPool pool, string poolName, Transform parent)
        {
            GameObject obj = pool.GetObject(poolName);
            if (obj != null && parent != null)
            {
                obj.transform.SetParent(parent);
            }
            return obj;
        }

        /// <summary>
        /// 从对象池获取对象并设置位置
        /// </summary>
        public static GameObject GetObjectAtPosition(this ObjectPool pool, string poolName, Vector3 position)
        {
            return pool.GetObject(poolName, position, Quaternion.identity);
        }

        /// <summary>
        /// 从对象池获取对象并设置位置和旋转
        /// </summary>
        public static GameObject GetObjectAtPositionAndRotation(this ObjectPool pool, string poolName, Vector3 position, Quaternion rotation)
        {
            return pool.GetObject(poolName, position, rotation);
        }

        /// <summary>
        /// 延迟返回对象到池
        /// </summary>
        public static void ReturnObjectDelayed(this ObjectPool pool, GameObject obj, float delay)
        {
            if (obj == null) return;
            
            MonoManager.Instance.AddLateUpdateHandler(() =>
            {
                delay -= Time.deltaTime;
                if (delay <= 0)
                {
                    pool.ReturnObject(obj);
                    
                }
                
            });
        }
    }
}