using UnityEngine;

namespace MyCharacterCtrlSystem.Modules.Animation
{
    /// <summary>
    /// 动画事件处理类
    /// </summary>
    public class AnimationEventHandle : MonoBehaviour
    {

        private void HandleAnimationEnd()
        {
            Debug.Log($"触发动画结束事件: ");
        }
    }
}