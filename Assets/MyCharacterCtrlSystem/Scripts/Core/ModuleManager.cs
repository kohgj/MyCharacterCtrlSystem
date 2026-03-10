using System;
using System.Collections.Generic;
using MyCharacterCtrlSystem.Modules.Core;
using UnityEngine;

namespace MyCharacterCtrlSystem.Core
{
    /// <summary>
    /// 模块管理器 - 用于管理角色模块
    /// </summary>
    public class ModuleManager
    {
        #region 字段
        private CoreController _coreController;
        public Dictionary<ECharacterModuleType, IModule> _moduleDictionary = new Dictionary<ECharacterModuleType, IModule>();
        #endregion
        #region 生命周期

        #endregion

        #region 公共方法
        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize(CoreController coreController)
        {
            _coreController = coreController;
            //TODO：初始化模块字典
            InitializeDictionary(coreController);
            //TODO：初始化所有模块
            InitializeAllModule(coreController);
        }

        /// <summary>
        /// 添加模块
        /// </summary>
        /// <param name="moduleType"></param>
        /// <param name="moduleInstance"></param>
        public void AddModule(ECharacterModuleType moduleType, IModule moduleInstance)
        {
            _moduleDictionary[moduleType] = moduleInstance;
            //TODO：初始化模块
            moduleInstance.Initialize(_coreController);
        }
        /// <summary>
        /// 获取模块
        /// </summary>
        /// <param name="moduleType"></param>
        /// <returns></returns>
        public IModule GetModule(ECharacterModuleType moduleType)
        {
            if (_moduleDictionary.TryGetValue(moduleType, out IModule moduleInstance))
            {
                return moduleInstance;
            }
            Debug.LogError($"获取模块失败: {moduleType}");
            return null;
        }
        /// <summary>
        /// 移除模块
        /// </summary>
        /// <param name="moduleType"></param>
        public void RemoveModule(ECharacterModuleType moduleType)
        {
            if (_moduleDictionary.Remove(moduleType))
            {
                //TODO：调用模块的OnDestroy方法
                _moduleDictionary[moduleType].OnDestroy();
                Debug.Log($"移除模块成功: {moduleType}");
            }
            else
            {
                Debug.LogError($"移除模块失败: {moduleType}");
            }
        }
        /// <summary>
        /// 移除所有模块
        /// </summary>
        public void RemoveAllModules()
        {
            //TODO：遍历模块字典，调用OnDestroy方法
            foreach (var moduleInstance in _moduleDictionary.Values)
            {
                moduleInstance.OnDestroy();
            }
            _moduleDictionary.Clear();
            Debug.Log($"移除所有模块成功");
        }
        /// <summary>
        /// 更新模块
        /// </summary>
        public void UpdateModules()
        {
            //TODO：遍历模块字典，更新所有模块
            foreach (var moduleInstance in _moduleDictionary.Values)
            {
                moduleInstance.Update();
            }
        }
        #endregion
        #region 私有方法
        private void InitializeDictionary(CoreController coreController)
        {
            //TODO：遍历模块配置，根据模块类型创建模块实例并添加到字典中
            foreach (var moduleConfig in coreController.CharacterConfig.EnabledModules)
            {
                //TODO：根据模块类型创建模块实例
                IModule moduleInstance = Activator.CreateInstance(Type.GetType(moduleConfig.ModuleFullName)) as IModule;
                if (moduleInstance == null)
                {
                    Debug.LogError($"实例化模块失败: {moduleConfig.ModuleFullName}");
                    continue;
                }
                //TODO：添加模块实例到字典中
                _moduleDictionary[moduleConfig.ECharacterModuleType] = moduleInstance;
            }
        }
        /// <summary>
        /// 初始化模块
        /// </summary>
        private void InitializeAllModule(CoreController coreController)
        {
            //TODO：遍历模块字典，初始化所有模块
            foreach (var moduleInstance in _moduleDictionary.Values)
            {
                moduleInstance.Initialize(coreController);
            }
        }
        #endregion
    }
}