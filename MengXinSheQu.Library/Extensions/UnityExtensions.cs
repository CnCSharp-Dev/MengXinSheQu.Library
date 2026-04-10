using UnityEngine;

namespace MengXinSheQu.Library.Extensions
{
    /// <summary>
    /// 为Unity提供的拓展
    /// </summary>
    public static class UnityExtensions
    {
        /// <summary>
        /// 获取两个<see cref="Vector3"/>连线的线段长度(最短距离)
        /// </summary>
        /// <param name="a">被比较的<see cref="Vector3"/></param>
        /// <param name="b">待比较的<see cref="Vector3"/></param>
        /// <returns>两个<see cref="Vector3"/>连线的线段长度(最短距离)</returns>
        public static double Distance(this Vector3 a, Vector3 b)
        {
            return Vector3.Distance(a, b);
        }
    }
}
