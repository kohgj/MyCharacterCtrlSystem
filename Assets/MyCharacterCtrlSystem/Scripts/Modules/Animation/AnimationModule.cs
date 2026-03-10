using MyCharacterCtrlSystem.Core;
using MyCharacterCtrlSystem.Modules.Core;
using TMPro;
using UnityEngine;

namespace MyCharacterCtrlSystem.Modules.Animation
{
    /// <summary>
    /// 动画模块
    /// </summary>
    public class AnimationModule : IModule
    {
        public ECharacterModuleType ModuleType => ECharacterModuleType.Animation;
        private Animator _Animator;
        



        public void Initialize(CoreController coreController)
        {
            _Animator = coreController.GetComponentInChildren<Animator>();
        }
        public void Update()
        {

        }
        public void OnDestroy()
        {
        }
        /// <summary>
        /// 处理攻击开始事件
        /// </summary>
        public void HandleAttackStart()
        {
            Debug.Log("攻击开始");
            _Animator.SetTrigger("Attack");
        }
    }
}