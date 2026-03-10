using MyCharacterCtrlSystem.Configs;
using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;

namespace MyCharacterCtrlSystem.Modules.Skill
{
    /// <summary>
    /// 技能模块
    /// </summary>
    public class SkillModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Skill;



        public void Initialize(CoreController coreController)
        {

        }
        public void Update()
        {

        }
        public void OnDestroy()
        {
        }


    }
}