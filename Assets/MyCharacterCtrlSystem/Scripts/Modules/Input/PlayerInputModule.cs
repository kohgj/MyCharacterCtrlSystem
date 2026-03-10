using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;

namespace MyCharacterCtrlSystem.Modules.Input
{
    /// <summary>
    /// 玩家输入模块
    /// </summary>
    public class PlayerInputModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Input;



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