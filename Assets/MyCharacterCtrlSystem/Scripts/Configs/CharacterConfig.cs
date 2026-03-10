using System;
using System.Collections.Generic;
using MyCharacterCtrlSystem.Data.Types;
using MyCharacterCtrlSystem.Modules.Core;
using UnityEngine;

namespace MyCharacterCtrlSystem.Configs
{
    /// <summary>
    /// 角色配置 - 用于仿魔兽争霸风格的3D ARPG角色创建
    /// </summary>
    [CreateAssetMenu(fileName = "NewCharacterConfig", menuName = "ARPG/Character Config")]
    public class CharacterConfig : ScriptableObject
    {
        [Header("=== 基本信息 ===")]
        public ECharacterType CharacterType = ECharacterType.Player;
        public string CharacterName;

       [Header("=== 启用的模块 ===")]
       /// <summary>
       /// 模块配置 - 用于存储角色启用的模块
       /// </summary>
        public List<ModuleConfig> EnabledModules = new List<ModuleConfig>();
        [Header("=== 启用的事件 ===")]
        /// <summary>
        /// 事件配置 - 用于存储角色启用的事件
        /// </summary>
        public List<EventConfig> EnabledEvents = new List<EventConfig>();

    }
    /// <summary>
    /// 模块配置 - 用于存储角色启用的模块
    /// </summary>
    [Serializable]
    public class ModuleConfig
    {
        public ECharacterModuleType ECharacterModuleType;
        public String ModuleFullName;
    }
    /// <summary>
    /// 事件配置 - 用于存储角色启用的事件
    /// </summary>
    [Serializable]
    public class EventConfig
    {
        public String EventName;
        public String EventNameOnMethod;
    }
}
