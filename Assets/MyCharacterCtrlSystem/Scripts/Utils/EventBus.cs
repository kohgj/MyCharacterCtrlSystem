using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyCharacterCtrlSystem.Utils
{
    /// <summary>
    /// 事件总线 - 用于解耦的事件系统
    /// </summary>
    public class EventBus : Singleton<EventBus>
    {
        private Dictionary<Type, List<Delegate>> _eventHandlers = new Dictionary<Type, List<Delegate>>();
        private Dictionary<object, List<Subscription>> _subscriptions = new Dictionary<object, List<Subscription>>();

        /// <summary>
        /// 订阅事件
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="handler">事件处理函数</param>
        /// <param name="subscriber">订阅者对象（用于自动取消订阅）</param>
        public void Subscribe<T>(Action<T> handler, object subscriber = null)
        {
            if (handler == null) return;

            Type eventType = typeof(T);

            if (!_eventHandlers.ContainsKey(eventType))
            {
                _eventHandlers[eventType] = new List<Delegate>();
            }

            _eventHandlers[eventType].Add(handler);

            // 记录订阅关系
            if (subscriber != null)
            {
                var subscription = new Subscription
                {
                    EventType = eventType,
                    Handler = handler
                };

                if (!_subscriptions.ContainsKey(subscriber))
                {
                    _subscriptions[subscriber] = new List<Subscription>();
                }

                _subscriptions[subscriber].Add(subscription);
            }

            Debug.Log($"[EventBus] Subscribed to {eventType.Name}");
        }

        /// <summary>
        /// 取消订阅事件
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="handler">事件处理函数</param>
        public void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null) return;

            Type eventType = typeof(T);

            if (_eventHandlers.ContainsKey(eventType))
            {
                _eventHandlers[eventType].Remove(handler);

                if (_eventHandlers[eventType].Count == 0)
                {
                    _eventHandlers.Remove(eventType);
                }
            }

            Debug.Log($"[EventBus] Unsubscribed from {eventType.Name}");
        }

        /// <summary>
        /// 取消某个对象的所有订阅
        /// </summary>
        /// <param name="subscriber">订阅者对象</param>
        public void UnsubscribeAll(object subscriber)
        {
            if (subscriber == null || !_subscriptions.ContainsKey(subscriber)) return;

            foreach (var subscription in _subscriptions[subscriber])
            {
                if (_eventHandlers.ContainsKey(subscription.EventType))
                {
                    _eventHandlers[subscription.EventType].Remove(subscription.Handler);

                    if (_eventHandlers[subscription.EventType].Count == 0)
                    {
                        _eventHandlers.Remove(subscription.EventType);
                    }
                }
            }

            _subscriptions.Remove(subscriber);
            Debug.Log($"[EventBus] Unsubscribed all events for {subscriber.GetType().Name}");
        }

        /// <summary>
        /// 发布事件
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="eventData">事件数据</param>
        public void Publish<T>(T eventData)
        {
            Type eventType = typeof(T);

            if (_eventHandlers.ContainsKey(eventType))
            {
                // 复制一份列表，避免在遍历时修改
                var handlers = new List<Delegate>(_eventHandlers[eventType]);

                foreach (var handler in handlers)
                {
                    try
                    {
                        (handler as Action<T>)?.Invoke(eventData);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[EventBus] Error invoking handler for {eventType.Name}: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// 检查是否有订阅者
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        public bool HasSubscribers<T>()
        {
            return _eventHandlers.ContainsKey(typeof(T)) && _eventHandlers[typeof(T)].Count > 0;
        }

        /// <summary>
        /// 获取订阅者数量
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        public int GetSubscriberCount<T>()
        {
            if (_eventHandlers.ContainsKey(typeof(T)))
            {
                return _eventHandlers[typeof(T)].Count;
            }
            return 0;
        }

        /// <summary>
        /// 清理所有订阅
        /// </summary>
        public void Clear()
        {
            _eventHandlers.Clear();
            _subscriptions.Clear();
            Debug.Log("[EventBus] All subscriptions cleared");
        }

        /// <summary>
        /// 订阅信息
        /// </summary>
        private struct Subscription
        {
            public Type EventType;
            public Delegate Handler;
        }

        protected override void OnSingletonAwake()
        {
            Debug.Log("[EventBus] Event Bus initialized");
        }
    }

    /// <summary>
    /// 事件参数基类
    /// </summary>
    public abstract class EventBase
    {
        public float Timestamp { get; private set; }

        protected EventBase()
        {
            Timestamp = Time.time;
        }
    }

    /// <summary>
    /// 简单事件示例 - 不需要参数的事件
    /// </summary>
    public class SimpleEvent : EventBase
    {
        public string Message { get; set; }

        public SimpleEvent(string message = "")
        {
            Message = message;
        }
    }
}
