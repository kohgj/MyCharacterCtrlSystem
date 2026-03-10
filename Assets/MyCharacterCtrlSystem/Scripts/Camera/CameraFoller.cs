using UnityEngine;

namespace MyCharacterCtrlSystem.Camera
{
    /// <summary>
    /// 相机跟随模块
    /// </summary>
    public class CameraFollower : MonoBehaviour
    {
        /// <summary>
        /// 相机目标
        /// </summary>
        [SerializeField]

        
        private Transform _target;
        /// <summary>
        /// 相机偏移量
        /// </summary>
        [SerializeField]
        private Vector3 _offset;
        /// <summary>
        /// 相机跟随速度
        /// </summary>
        [SerializeField]
        private float _followSpeed = 5f;
        /// <summary>
        /// 更新相机位置
        /// </summary>
        private void Update()
        {
            if (_target == null)
            {
                return;
            }
            // 计算目标位置
            Vector3 targetPosition = _target.position + _offset;
            // 平滑过渡到目标位置
            transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.deltaTime);
        }
    }
}