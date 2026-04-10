using System.Reflection;

#pragma warning disable CS8625

namespace MengXinSheQu.Library.Extensions
{
    /// <summary>
    /// 为反射提供的拓展
    /// </summary>
    public static class RefExtensions
    {
        /// <summary>
        /// 从方法里获取一个特性
        /// </summary>
        /// <typeparam name="TAttribute">目标特性的泛型，必须继承<see cref="Attribute"/></typeparam>
        /// <param name="type">携带此特性的目标</param>
        /// <param name="result">返回的特性</param>
        /// <returns>如果能成功获取则返回<see langword="true"/>，否则返回<see langword="false"/></returns>
        public static bool TryGetCustomAttribute<TAttribute>(this MethodBase type, out TAttribute result) where TAttribute : Attribute
        {
            if (type.GetCustomAttribute<TAttribute>() != null)
            {
                result = type.GetCustomAttribute<TAttribute>();
                return true;
            }
            result = null;
            return false;
        }
        /// <summary>
        /// 从类里获取一个特性
        /// </summary>
        /// <typeparam name="TAttribute">目标特性的泛型，必须继承<see cref="Attribute"/></typeparam>
        /// <param name="type">携带此特性的目标</param>
        /// <param name="result">返回的特性</param>
        /// <returns>如果能成功获取则返回<see langword="true"/>，否则返回<see langword="false"/></returns>
        public static bool TryGetCustomAttribute<TAttribute>(this Type type, out TAttribute result) where TAttribute : Attribute
        {
            if (type.GetCustomAttribute<TAttribute>() != null)
            {
                result = type.GetCustomAttribute<TAttribute>();
                return true;
            }
            result = null;
            return false;
        }
    }
}
#pragma warning restore CS8625
