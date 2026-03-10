using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyCharacterCtrlSystem.Utils
{
    /// <summary>
    /// 时间管理器 - 提供定时器和时间缩放功能
    /// </summary>
    public class TimeManager : Singleton<TimeManager>
    {
        [Header("时间缩放")]
        [SerializeField] private float globalTimeScale = 1f;
        [SerializeField] private float fixedDeltaTimeStep = 0.02f;

        private List<Timer> _activeTimers = new List<Timer>();
        private List<Timer> _timersToAdd = new List<Timer>();
        private List<Timer> _timersToRemove = new List<Timer>();

        /// <summary>
        /// 全局时间缩放
        /// </summary>
        public float GlobalTimeScale
        {
            get => globalTimeScale;
            set => globalTimeScale = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 实际经过的游戏时间（考虑时间缩放）
        /// </summary>
        public float UnscaledDeltaTime => Time.unscaledDeltaTime;
        public float ScaledDeltaTime => Time.deltaTime * globalTimeScale;

        private void Update()
        {
            // 处理待添加的定时器
            if (_timersToAdd.Count > 0)
            {
                _activeTimers.AddRange(_timersToAdd);
                _timersToAdd.Clear();
            }

            // 更新所有定时器
            float deltaTime = ScaledDeltaTime;
            for (int i = _activeTimers.Count - 1; i >= 0; i--)
            {
                Timer timer = _activeTimers[i];
                if (timer != null && !timer.IsPaused)
                {
                    timer.Update(deltaTime);

                    if (timer.IsCompleted)
                    {
                        _timersToRemove.Add(timer);
                    }
                }
            }

            // 移除已完成的定时器
            if (_timersToRemove.Count > 0)
            {
                foreach (var timer in _timersToRemove)
                {
                    _activeTimers.Remove(timer);
                }
                _timersToRemove.Clear();
            }
        }

        /// <summary>
        /// 创建一个一次性定时器
        /// </summary>
        /// <param name="duration">持续时间（秒）</param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="useUnscaledTime">是否使用不受时间缩放影响的时间</param>
        public Timer CreateTimer(float duration, Action onComplete = null, bool useUnscaledTime = false)
        {
            Timer timer = new Timer(duration, onComplete, useUnscaledTime);
            _timersToAdd.Add(timer);
            return timer;
        }

        /// <summary>
        /// 创建一个循环定时器
        /// </summary>
        /// <param name="duration">持续时间（秒）</param>
        /// <param name="onTick">每次完成回调</param>
        /// <param name="useUnscaledTime">是否使用不受时间缩放影响的时间</param>
        public Timer CreateLoopTimer(float duration, Action onTick = null, bool useUnscaledTime = false)
        {
            Timer timer = new Timer(duration, onTick, useUnscaledTime, loop: true);
            _timersToAdd.Add(timer);
            return timer;
        }

        /// <summary>
        /// 暂停所有定时器
        /// </summary>
        public void PauseAllTimers()
        {
            foreach (var timer in _activeTimers)
            {
                timer?.Pause();
            }
        }

        /// <summary>
        /// 恢复所有定时器
        /// </summary>
        public void ResumeAllTimers()
        {
            foreach (var timer in _activeTimers)
            {
                timer?.Resume();
            }
        }

        /// <summary>
        /// 停止并清除所有定时器
        /// </summary>
        public void ClearAllTimers()
        {
            _activeTimers.Clear();
            _timersToAdd.Clear();
            _timersToRemove.Clear();
            Debug.Log("[TimeManager] All timers cleared");
        }

        /// <summary>
        /// 暂停游戏（全局时间缩放为0）
        /// </summary>
        public void PauseGame()
        {
            GlobalTimeScale = 0f;
            Debug.Log("[TimeManager] Game paused");
        }

        /// <summary>
        /// 恢复游戏（全局时间缩放为1）
        /// </summary>
        public void ResumeGame()
        {
            GlobalTimeScale = 1f;
            Debug.Log("[TimeManager] Game resumed");
        }

        /// <summary>
        /// 设置游戏速度
        /// </summary>
        /// <param name="speed">速度倍率（1为正常速度）</param>
        public void SetGameSpeed(float speed)
        {
            GlobalTimeScale = Mathf.Max(0f, speed);
            Debug.Log($"[TimeManager] Game speed set to {GlobalTimeScale}x");
        }

        /// <summary>
        /// 慢动作效果
        /// </summary>
        /// <param name="duration">持续时间</param>
        /// <param name="timeScale">时间缩放比例</param>
        public void SlowMotion(float duration, float timeScale = 0.1f)
        {
            float previousScale = GlobalTimeScale;
            GlobalTimeScale = timeScale;

            CreateTimer(duration, () =>
            {
                GlobalTimeScale = previousScale;
                Debug.Log("[TimeManager] Slow motion ended");
            }, useUnscaledTime: true);
        }

        protected override void OnSingletonAwake()
        {
            Debug.Log("[TimeManager] Time Manager initialized");
        }
    }

    /// <summary>
    /// 定时器类
    /// </summary>
    public class Timer
    {
        private float duration;
        private float elapsedTime;
        private bool loop;
        private bool useUnscaledTime;
        private Action onComplete;
        private bool isPaused;
        private bool isCompleted;

        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted => isCompleted;

        /// <summary>
        /// 是否暂停
        /// </summary>
        public bool IsPaused => isPaused;

        /// <summary>
        /// 剩余时间（秒）
        /// </summary>
        public float RemainingTime => Mathf.Max(0f, duration - elapsedTime);

        /// <summary>
        /// 进度（0-1）
        /// </summary>
        public float Progress => Mathf.Clamp01(elapsedTime / duration);

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="duration">持续时间</param>
        /// <param name="onComplete">完成回调</param>
        /// <param name="useUnscaledTime">是否使用不受时间缩放影响的时间</param>
        /// <param name="loop">是否循环</param>
        public Timer(float duration, Action onComplete, bool useUnscaledTime, bool loop = false)
        {
            this.duration = duration;
            this.onComplete = onComplete;
            this.useUnscaledTime = useUnscaledTime;
            this.loop = loop;
            this.elapsedTime = 0f;
            this.isPaused = false;
            this.isCompleted = false;
        }

        /// <summary>
        /// 更新定时器
        /// </summary>
        /// <param name="deltaTime">时间增量</param>
        public void Update(float deltaTime)
        {
            if (isPaused || isCompleted) return;

            elapsedTime += deltaTime;

            if (elapsedTime >= duration)
            {
                if (loop)
                {
                    elapsedTime = 0f;
                    onComplete?.Invoke();
                }
                else
                {
                    elapsedTime = duration;
                    isCompleted = true;
                    onComplete?.Invoke();
                }
            }
        }

        /// <summary>
        /// 暂停定时器
        /// </summary>
        public void Pause()
        {
            isPaused = true;
        }

        /// <summary>
        /// 恢复定时器
        /// </summary>
        public void Resume()
        {
            isPaused = false;
        }

        /// <summary>
        /// 重置定时器
        /// </summary>
        public void Reset()
        {
            elapsedTime = 0f;
            isCompleted = false;
            isPaused = false;
        }

        /// <summary>
        /// 停止定时器
        /// </summary>
        public void Stop()
        {
            isCompleted = true;
        }

        /// <summary>
        /// 设置新的持续时间
        /// </summary>
        /// <param name="newDuration">新的持续时间</param>
        public void SetDuration(float newDuration)
        {
            duration = Mathf.Max(0.01f, newDuration);
        }
    }
}
