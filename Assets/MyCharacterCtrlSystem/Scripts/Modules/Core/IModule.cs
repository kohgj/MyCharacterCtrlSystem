using MyCharacterCtrlSystem.Core;

namespace MyCharacterCtrlSystem.Modules.Core
{
    /// <summary>
    /// 模块接口 - 所有角色模块都必须实现此接口
    /// </summary>
    public interface IModule
    {
        /// <summary>
        /// 模块类型 - 用于标识模块类型
        /// </summary>
        ECharacterModuleType ModuleType { get; }
        /// <summary>
        /// 初始化模块
        /// </summary>
        /// <param name="coreController"></param>
        void Initialize(CoreController coreController);
        /// <summary>
        /// 更新模块
        /// </summary>
        void Update();
        /// <summary>
        /// 销毁模块
        /// </summary>
        void OnDestroy();
    }
}