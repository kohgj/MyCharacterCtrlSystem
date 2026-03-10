using MyCharacterCtrlSystem.Configs;
using MyCharacterCtrlSystem.Data;
using UnityEngine;

namespace MyCharacterCtrlSystem.Core
{
    /// <summary>
    /// 核心控制器 - 用于管理角色模块
    /// </summary>
    public class CoreController : MonoBehaviour
    {
        #region 配置
        /// <summary>
        /// 角色配置 - 用于存储角色基本信息和启用的模块
        /// </summary>
        public CharacterConfig CharacterConfig;
        #endregion
        #region 字段
        private ModuleManager _moduleManager;//模块管理器
        private EventManager _eventManager;//事件管理器
        #endregion
        #region 生命周期
        private void Awake()
        {
            //TODO：初始化模块管理器
            _moduleManager = new ModuleManager();
            _moduleManager.Initialize(this);
            //TODO：初始化事件管理器
            _eventManager = new EventManager();
            _eventManager.Initialize(CharacterConfig, _moduleManager);
        }
        private void Start()
        {
            
        }
        private void Update()
        {
            _moduleManager.UpdateModules();
            if (Input.GetKeyDown(KeyCode.Space))
            {
                TriggerEvent("AttackStart");
            }
        }
        #endregion
        #region 私有方法
        #endregion
        #region 公共方法
        /// <summary>
        /// 触发事件
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="eventData">事件数据</param>
        public void TriggerEvent(string eventName, object eventData = null)
        {
            _eventManager.TriggerEventAction(eventName);
        }
        #endregion


    }
}