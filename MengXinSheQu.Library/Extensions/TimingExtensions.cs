using MEC;

namespace MengXinSheQu.Library.Extensions
{
    /// <summary>
    /// 为MEC提供的拓展
    /// </summary>
    public static class TimingExtensions
    {
        /// <summary>
        /// 打开指定的协程
        /// </summary>
        /// <param name="enumerator">协程对象</param>
        /// <returns>协程的<see cref="CoroutineHandle"/></returns>
        public static CoroutineHandle StartCoroutine(this IEnumerator<float> enumerator)
        {
            return Timing.RunCoroutine(enumerator);
        }
        /// <summary>
        /// 清理掉指定Tag的协程，然后打开这个协程
        /// </summary>
        /// <param name="enumerator">协程对象</param>
        /// <param name="tag">标签</param>
        /// <returns>协程的<see cref="CoroutineHandle"/></returns>
        public static CoroutineHandle StartCoroutine(this IEnumerator<float> enumerator, string tag)
        {
            Timing.KillCoroutines(tag);
            return Timing.RunCoroutine(enumerator, tag);
        }
    }
}
