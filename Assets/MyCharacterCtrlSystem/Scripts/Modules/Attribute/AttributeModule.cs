using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;

namespace MyCharacterCtrlSystem.Modules.Attribute
{
    /// <summary>
    /// 属性模块
    /// </summary>
    public class AttributeModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Attribute;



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