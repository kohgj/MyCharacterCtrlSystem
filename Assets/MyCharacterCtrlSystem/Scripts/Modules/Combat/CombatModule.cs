using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;

namespace MyCharacterCtrlSystem.Modules.Combat
{
    /// <summary>
    /// 战斗模块
    /// </summary>
    public class CombatModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Combat;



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