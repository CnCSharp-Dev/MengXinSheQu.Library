using UnityEngine;

namespace MengXinSheQu.Library.Components
{
    /// <summary>
    /// 用于提供每个事件
    /// </summary>
    public class EventMethodComponent : StandardBehaviour
    {
        /// <summary>
        /// 当前组件的实例
        /// </summary>
        public static EventMethodComponent Instance { get; private set; }
        /// <summary>
        /// 加载脚本实例时调用此事件
        /// </summary>
        public static event Action OnAwake;
        /// <summary>
        /// 仅在首次调用<see cref="Update"/>方法之前调用此事件
        /// </summary>
        public static event Action OnStart;
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则在每一帧都调用此事件
        /// </summary>
        public static event Action OnUpdate;
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则在每一帧都将调用此事件
        /// </summary>
        public static event Action OnLateUpdate;
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则每个固定帧速率的帧都将调用此事件
        /// </summary>
        public static event Action OnFixedUpdate;
        /// <inheritdoc/>
        public override void Awake()
        {
            OnAwake?.Invoke();
        }
        /// <inheritdoc/>
        public override void Update()
        {
            OnUpdate?.Invoke();
        }
        /// <inheritdoc/>
        public override void LateUpdate()
        {
            OnLateUpdate?.Invoke();
        }
        /// <inheritdoc/>
        public override void FixedUpdate()
        {
            OnFixedUpdate?.Invoke();
        }
        /// <inheritdoc/>
        public override void Start()
        {
            OnStart?.Invoke();
            Instance = this;
        }
    }
}
