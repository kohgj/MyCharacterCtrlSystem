using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyCharacterCtrlSystem.Utils
{
    /// <summary>
    /// MonoManager - 允许普通 C# 类订阅 MonoBehaviour 生命周期事件
    /// </summary>
    public class MonoManager : Singleton<MonoManager>
    {
        private List<Action> updateHandlers = new List<Action>();
        private List<Action> lateUpdateHandlers = new List<Action>();
        private List<Action> fixedUpdateHandlers = new List<Action>();
        private List<Action> onEnableHandlers = new List<Action>();
        private List<Action> onDisableHandlers = new List<Action>();
        private List<Action> onDestroyHandlers = new List<Action>();

        private List<Action> updateHandlersToAdd = new List<Action>();
        private List<Action> lateUpdateHandlersToAdd = new List<Action>();
        private List<Action> fixedUpdateHandlersToAdd = new List<Action>();

        private List<Action> updateHandlersToRemove = new List<Action>();
        private List<Action> lateUpdateHandlersToRemove = new List<Action>();
        private List<Action> fixedUpdateHandlersToRemove = new List<Action>();

        #region Lifecycle Events

        private void Update()
        {
            ProcessUpdateHandlers();
        }

        private void LateUpdate()
        {
            ProcessLateUpdateHandlers();
        }

        private void FixedUpdate()
        {
            ProcessFixedUpdateHandlers();
        }

        private void OnEnable()
        {
            ProcessOnEnableHandlers();
        }

        private void OnDisable()
        {
            ProcessOnDisableHandlers();
        }

        private void OnDestroy()
        {
            ProcessOnDestroyHandlers();
        }

        #endregion

        #region Update Handlers

        private void ProcessUpdateHandlers()
        {
            // 添加新处理器
            if (updateHandlersToAdd.Count > 0)
            {
                updateHandlers.AddRange(updateHandlersToAdd);
                updateHandlersToAdd.Clear();
            }

            // 移除处理器
            if (updateHandlersToRemove.Count > 0)
            {
                foreach (var handler in updateHandlersToRemove)
                {
                    updateHandlers.Remove(handler);
                }
                updateHandlersToRemove.Clear();
            }

            // 执行所有处理器
            for (int i = updateHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    updateHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in Update handler: {ex.Message}");
                }
            }
        }

        private void ProcessLateUpdateHandlers()
        {
            // 添加新处理器
            if (lateUpdateHandlersToAdd.Count > 0)
            {
                lateUpdateHandlers.AddRange(lateUpdateHandlersToAdd);
                lateUpdateHandlersToAdd.Clear();
            }

            // 移除处理器
            if (lateUpdateHandlersToRemove.Count > 0)
            {
                foreach (var handler in lateUpdateHandlersToRemove)
                {
                    lateUpdateHandlers.Remove(handler);
                }
                lateUpdateHandlersToRemove.Clear();
            }

            // 执行所有处理器
            for (int i = lateUpdateHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    lateUpdateHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in LateUpdate handler: {ex.Message}");
                }
            }
        }

        private void ProcessFixedUpdateHandlers()
        {
            // 添加新处理器
            if (fixedUpdateHandlersToAdd.Count > 0)
            {
                fixedUpdateHandlers.AddRange(fixedUpdateHandlersToAdd);
                fixedUpdateHandlersToAdd.Clear();
            }

            // 移除处理器
            if (fixedUpdateHandlersToRemove.Count > 0)
            {
                foreach (var handler in fixedUpdateHandlersToRemove)
                {
                    fixedUpdateHandlers.Remove(handler);
                }
                fixedUpdateHandlersToRemove.Clear();
            }

            // 执行所有处理器
            for (int i = fixedUpdateHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    fixedUpdateHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in FixedUpdate handler: {ex.Message}");
                }
            }
        }

        private void ProcessOnEnableHandlers()
        {
            for (int i = onEnableHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    onEnableHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in OnEnable handler: {ex.Message}");
                }
            }
        }

        private void ProcessOnDisableHandlers()
        {
            for (int i = onDisableHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    onDisableHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in OnDisable handler: {ex.Message}");
                }
            }
        }

        private void ProcessOnDestroyHandlers()
        {
            for (int i = onDestroyHandlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    onDestroyHandlers[i]?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[MonoManager] Error in OnDestroy handler: {ex.Message}");
                }
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// 订阅 Update 事件
        /// </summary>
        public void AddUpdateHandler(Action handler)
        {
            if (handler == null || updateHandlers.Contains(handler)) return;
            updateHandlersToAdd.Add(handler);
        }

        /// <summary>
        /// 取消订阅 Update 事件
        /// </summary>
        public void RemoveUpdateHandler(Action handler)
        {
            if (handler == null) return;
            updateHandlersToRemove.Add(handler);
        }

        /// <summary>
        /// 订阅 LateUpdate 事件
        /// </summary>
        public void AddLateUpdateHandler(Action handler)
        {
            if (handler == null || lateUpdateHandlers.Contains(handler)) return;
            lateUpdateHandlersToAdd.Add(handler);
        }

        /// <summary>
        /// 取消订阅 LateUpdate 事件
        /// </summary>
        public void RemoveLateUpdateHandler(Action handler)
        {
            if (handler == null) return;
            lateUpdateHandlersToRemove.Add(handler);
        }

        /// <summary>
        /// 订阅 FixedUpdate 事件
        /// </summary>
        public void AddFixedUpdateHandler(Action handler)
        {
            if (handler == null || fixedUpdateHandlers.Contains(handler)) return;
            fixedUpdateHandlersToAdd.Add(handler);
        }

        /// <summary>
        /// 取消订阅 FixedUpdate 事件
        /// </summary>
        public void RemoveFixedUpdateHandler(Action handler)
        {
            if (handler == null) return;
            fixedUpdateHandlersToRemove.Add(handler);
        }

        /// <summary>
        /// 订阅 OnEnable 事件
        /// </summary>
        public void AddOnEnableHandler(Action handler)
        {
            if (handler == null || onEnableHandlers.Contains(handler)) return;
            onEnableHandlers.Add(handler);
        }

        /// <summary>
        /// 取消订阅 OnEnable 事件
        /// </summary>
        public void RemoveOnEnableHandler(Action handler)
        {
            if (handler == null) return;
            onEnableHandlers.Remove(handler);
        }

        /// <summary>
        /// 订阅 OnDisable 事件
        /// </summary>
        public void AddOnDisableHandler(Action handler)
        {
            if (handler == null || onDisableHandlers.Contains(handler)) return;
            onDisableHandlers.Add(handler);
        }

        /// <summary>
        /// 取消订阅 OnDisable 事件
        /// </summary>
        public void RemoveOnDisableHandler(Action handler)
        {
            if (handler == null) return;
            onDisableHandlers.Remove(handler);
        }

        /// <summary>
        /// 订阅 OnDestroy 事件
        /// </summary>
        public void AddOnDestroyHandler(Action handler)
        {
            if (handler == null || onDestroyHandlers.Contains(handler)) return;
            onDestroyHandlers.Add(handler);
        }

        /// <summary>
        /// 取消订阅 OnDestroy 事件
        /// </summary>
        public void RemoveOnDestroyHandler(Action handler)
        {
            if (handler == null) return;
            onDestroyHandlers.Remove(handler);
        }

        /// <summary>
        /// 清除所有处理器
        /// </summary>
        public void ClearAllHandlers()
        {
            updateHandlers.Clear();
            lateUpdateHandlers.Clear();
            fixedUpdateHandlers.Clear();
            onEnableHandlers.Clear();
            onDisableHandlers.Clear();
            onDestroyHandlers.Clear();

            updateHandlersToAdd.Clear();
            lateUpdateHandlersToAdd.Clear();
            fixedUpdateHandlersToAdd.Clear();
            updateHandlersToRemove.Clear();
            lateUpdateHandlersToRemove.Clear();
            fixedUpdateHandlersToRemove.Clear();

            Debug.Log("[MonoManager] All handlers cleared");
        }

        #endregion

        protected override void OnSingletonAwake()
        {
            Debug.Log("[MonoManager] Mono Manager initialized");
        }
    }

    /// <summary>
    /// MonoBehavior 生命周期助手 - 用于普通 C# 类
    /// </summary>
    public class MonoBehaviorHelper : IDisposable
    {
        private Action onUpdate;
        private Action onLateUpdate;
        private Action onFixedUpdate;
        private Action onEnable;
        private Action onDisable;
        private Action onDestroy;

        private bool isDisposed = false;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MonoBehaviorHelper()
        {
            // 自动注册到 MonoManager
            if (onUpdate != null) MonoManager.Instance.AddUpdateHandler(onUpdate);
            if (onLateUpdate != null) MonoManager.Instance.AddLateUpdateHandler(onLateUpdate);
            if (onFixedUpdate != null) MonoManager.Instance.AddFixedUpdateHandler(onFixedUpdate);
            if (onEnable != null) MonoManager.Instance.AddOnEnableHandler(onEnable);
            if (onDisable != null) MonoManager.Instance.AddOnDisableHandler(onDisable);
            if (onDestroy != null) MonoManager.Instance.AddOnDestroyHandler(onDestroy);
        }

        /// <summary>
        /// 设置 Update 回调
        /// </summary>
        public MonoBehaviorHelper OnUpdate(Action callback)
        {
            onUpdate = callback;
            MonoManager.Instance.AddUpdateHandler(callback);
            return this;
        }

        /// <summary>
        /// 设置 LateUpdate 回调
        /// </summary>
        public MonoBehaviorHelper OnLateUpdate(Action callback)
        {
            onLateUpdate = callback;
            MonoManager.Instance.AddLateUpdateHandler(callback);
            return this;
        }

        /// <summary>
        /// 设置 FixedUpdate 回调
        /// </summary>
        public MonoBehaviorHelper OnFixedUpdate(Action callback)
        {
            onFixedUpdate = callback;
            MonoManager.Instance.AddFixedUpdateHandler(callback);
            return this;
        }

        /// <summary>
        /// 设置 OnEnable 回调
        /// </summary>
        public MonoBehaviorHelper OnEnable(Action callback)
        {
            onEnable = callback;
            MonoManager.Instance.AddOnEnableHandler(callback);
            return this;
        }

        /// <summary>
        /// 设置 OnDisable 回调
        /// </summary>
        public MonoBehaviorHelper OnDisable(Action callback)
        {
            onDisable = callback;
            MonoManager.Instance.AddOnDisableHandler(callback);
            return this;
        }

        /// <summary>
        /// 设置 OnDestroy 回调
        /// </summary>
        public MonoBehaviorHelper OnDestroy(Action callback)
        {
            onDestroy = callback;
            MonoManager.Instance.AddOnDestroyHandler(callback);
            return this;
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        public void Dispose()
        {
            if (isDisposed) return;
            isDisposed = true;

            if (onUpdate != null) MonoManager.Instance.RemoveUpdateHandler(onUpdate);
            if (onLateUpdate != null) MonoManager.Instance.RemoveLateUpdateHandler(onLateUpdate);
            if (onFixedUpdate != null) MonoManager.Instance.RemoveFixedUpdateHandler(onFixedUpdate);
            if (onEnable != null) MonoManager.Instance.RemoveOnEnableHandler(onEnable);
            if (onDisable != null) MonoManager.Instance.RemoveOnDisableHandler(onDisable);
            if (onDestroy != null) MonoManager.Instance.RemoveOnDestroyHandler(onDestroy);
        }
    }
}
