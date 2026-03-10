namespace MyCharacterCtrlSystem.Modules.Core
{
    /// <summary>
    /// 角色模块类型 - 用于仿魔兽争霸风格的3D ARPG角色创建
    /// </summary>
    public enum ECharacterModuleType
    {
        None = 0,
        /// <summary>
        /// 认证模块 - 用于角色登录验证
        /// </summary>
        Authentication = 1,
        /// <summary>
        /// 角色属性模块 - 用于存储和管理角色属性
        /// </summary>
        Attribute = 2,
        /// <summary>
        /// 移动模块 - 用于角色移动和导航
        /// </summary>
        Movement = 3,
        /// <summary>
        /// 战斗模块 - 用于角色战斗和攻击
        /// </summary>
        Combat = 4,
        /// <summary>
        /// 交互模块 - 用于角色与环境交互
        /// </summary>
        Interaction = 5,
        /// <summary>
        /// 输入模块 - 用于处理角色输入
        /// </summary>
        Input = 6,
        /// <summary>
        /// 动画模块 - 用于处理角色动画
        /// </summary>
        Animation = 7,
        /// <summary>
        /// 技能模块 - 用于处理角色技能
        /// </summary>
        Skill = 8,
    }
}