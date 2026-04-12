using Mirror;
using UnityEngine;

namespace MengXinSheQu.Library.Components
{
    /// <summary>
    /// 用于标记并绑定服务端的脚本
    /// </summary>
    public class ParentComponents : StandardBehaviour
    {
        /// <summary>
        /// 父对象的<see cref="Transform"/>
        /// </summary>
        public Transform parent;
        /// <inheritdoc/>
        public override void Start()
        {
            transform.SetParent(parent.transform, false);
        }
        /// <inheritdoc/>
        public override void OnDestroy()
        {
            Destroy(gameObject);
            NetworkServer.Destroy(gameObject);
        }
    }
}
