using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MyCharacterCtrlSystem.Configs;
using MyCharacterCtrlSystem.Data;
using UnityEngine;

namespace MyCharacterCtrlSystem.Core
{
    /// <summary>
    /// 事件管理器 - 负责事件创建和关联模块方法
    /// </summary>
    public class EventManager
    {
        #region 字段
        // 事件Action字典，存储事件名称和对应的Action
        private Dictionary<string, Action<ActionData>> _eventActions = new Dictionary<string, Action<ActionData>>();

        // 角色配置
        private CharacterConfig _config;

        // 模块管理器引用
        private ModuleManager _moduleManager;
        #endregion

        #region 初始化
        /// <summary>
        /// 初始化事件管理器
        /// </summary>
        /// <param name="coreController">核心控制器</param>
        /// <param name="config">角色配置</param>
        /// <param name="moduleManager">模块管理器</param>
        public void Initialize(CharacterConfig config, ModuleManager moduleManager)
        {
            _config = config;
            _moduleManager = moduleManager;
            // 初始化事件系统
            InitializeEventSystem();
        }

        /// <summary>
        /// 初始化事件系统
        /// </summary>
        private void InitializeEventSystem()
        {
            
            var enabledModules = _moduleManager._moduleDictionary.Values.ToList();

            // 遍历配置中的事件
            foreach (var eventConfig in _config.EnabledEvents)
            {

                // 创建事件处理器列表
                var handlers = new List<Action<ActionData>>();

                // 遍历所有模块，查找对应的方法名
                foreach (var module in enabledModules)
                {
                    var method = module.GetType().GetMethod(eventConfig.EventNameOnMethod);
                    if (method != null && method.ReturnType == typeof(void))
                    {
                        // 检查方法参数
                        var parameters = method.GetParameters();
                        if (parameters.Length == 1 && parameters[0].ParameterType == typeof(ActionData))
                        {
                            // 方法接受ActionData参数
                            var handler = (Action<ActionData>)Delegate.CreateDelegate(typeof(Action<ActionData>), module, method);
                            handlers.Add(handler);
                        }
                        else if (parameters.Length == 0)
                        {
                            // 方法无参数，创建一个适配器
                            var handler = (Action<ActionData>)(data => method.Invoke(module, null));
                            handlers.Add(handler);
                        }
                    }
                }

                // 如果找到了处理器，创建事件Action
                if (handlers.Count > 0)
                {
                    Action<ActionData> eventAction = (data) =>
                    {
                        foreach (var handler in handlers)
                        {
                            try
                            {
                                handler?.Invoke(data);
                            }
                            catch (Exception ex)
                            {
                                Debug.LogError($"[EventManager] 执行事件处理器时发生错误: {ex.Message}");
                            }
                        }
                    };

                    _eventActions[eventConfig.EventName] = eventAction;
                }
                else
                {
                    Debug.LogWarning($"[EventManager] 没有找到事件 {eventConfig.EventName} 的处理器");
                }
            }
        }



        #endregion

        #region 公共方法
        /// <summary>
        /// 获取事件Action
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <returns>事件Action</returns>
        public Action<ActionData> GetEventAction(string eventName)
        {
            _eventActions.TryGetValue(eventName, out var eventAction);
            return eventAction;
        }

        /// <summary>
        /// 触发事件Action
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <param name="actionData">动作数据</param>
        public void TriggerEventAction(string eventName, ActionData actionData = null)
        {
            Action<ActionData> eventAction = GetEventAction(eventName);
            eventAction?.Invoke(actionData);
        }
        #endregion
    }
}