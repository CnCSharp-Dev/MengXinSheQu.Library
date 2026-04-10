using UnityEngine;

namespace MengXinSheQu.Library.Components
{
    /// <summary>
    /// 标准化的<see cref="MonoBehaviour"/>
    /// </summary>
    public abstract class StandardBehaviour : MonoBehaviour
    {
        /// <summary>
        /// 加载脚本实例时调用此函数
        /// </summary>
        public virtual void Awake() { }
        /// <summary>
        /// 仅在首次调用<see cref="Update"/>方法之前调用此函数
        /// </summary>
        public virtual void Start() { }
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则在每一帧都调用此函数
        /// </summary>
        public virtual void Update() { }
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则每个固定帧速率的帧都将调用此函数
        /// </summary>
        public virtual void FixedUpdate() { }
        /// <summary>
        /// 如果<see cref="Behaviour.enabled"/>为<see langword="true"/>，则在每一帧都将调用此函数
        /// </summary>
        public virtual void LateUpdate() { }
        /// <summary>
        /// 当<see cref="MonoBehaviour"/>将被销毁时调用此函数
        /// </summary>
        public virtual void OnDestroy() { }
        /// <summary>
        /// 当此碰撞器/刚体开始接触另一个刚体/碰撞器时调用此函数
        /// </summary>
        /// <param name="collision">另一个刚体/碰撞器</param>
        public virtual void OnCollisionEnter(Collision collision) { }
        /// <summary>
        /// 当此碰撞器/刚体被另一个刚体/碰撞器进入时每一帧被调用此函数
        /// </summary>
        /// <param name="other">另一个刚体/碰撞器</param>
        public virtual void OnTriggerStay(Collider other) { }
        /// <summary>
        /// 当前组件所在的游戏对象
        /// </summary>
        public GameObject GameObject => gameObject;
        /// <summary>
        /// 当前组件所在的游戏对象的坐标
        /// </summary>
        public Vector3 Position { get => gameObject.transform.position; set => gameObject.transform.position = value; }
        /// <summary>
        /// 当前组件所在的游戏对象的角度
        /// </summary>
        public Quaternion Rotation { get => gameObject.transform.rotation; set => gameObject.transform.rotation = value; }
        /// <summary>
        /// 当前组件所在的游戏对象的名称
        /// </summary>
        public string Name => name;
        /// <summary>
        /// 当前组件所在的游戏对象的<see cref="Transform"/>
        /// </summary>
        public Transform Transform => transform;
        /// <summary>
        /// 当前组件所在的游戏对象的标签
        /// </summary>
        public string Tag => tag;
        /// <summary>
        /// 当前组件所在的游戏对象的大小
        /// </summary>
        public Vector3 Scale { get => transform.localScale; set => transform.localScale = value; }
    }
}
