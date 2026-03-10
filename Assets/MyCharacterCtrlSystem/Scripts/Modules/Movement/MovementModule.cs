using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;

namespace MyCharacterCtrlSystem.Modules.Movement
{
    /// <summary>
    /// 移动模块
    /// </summary>
    public class MovementModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Movement;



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