using MEC;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// <see cref="Timing"/>类拓展
    /// </summary>
    public static class UtilTiming
    {
        /// <summary>
        /// 等待指定秒数后调用<see cref="Action"/>
        /// </summary>
        /// <param name="delay">等待时间</param>
        /// <param name="action">需要调用的<see cref="Action"/></param>
        /// <param name="stopFunc">每秒调用的<see cref="Func{TResult}"/>，当返回值为true时自动终止方法</param>
        /// <returns>协程的<see cref="CoroutineHandle"/></returns>
        public static CoroutineHandle CallDelayed(ushort delay, Action action, Func<bool> stopFunc)
        {
            return Timing.RunCoroutine(CallDelayedLoop(delay, action, stopFunc));
        }
        /// <summary>
        /// 等待指定秒数后调用<see cref="Action"/>
        /// </summary>
        /// <param name="delay">等待时间</param>
        /// <param name="action">需要调用的<see cref="Action"/></param>
        /// <returns>协程的<see cref="CoroutineHandle"/></returns>
        public static CoroutineHandle CallDelayed(ushort delay, Action action)
        {
            return Timing.RunCoroutine(CallDelayedLoop(delay, action));
        }
        private static IEnumerator<float> CallDelayedLoop(ushort delay, Action action)
        {
            for (int i = 0; i < delay; i++)
            {
                yield return Timing.WaitForSeconds(1f);
            }
            action?.Invoke();
        }
        private static IEnumerator<float> CallDelayedLoop(ushort delay, Action action, Func<bool> stopFunc)
        {
            for (int i = 0; i < delay; i++)
            {
                if (stopFunc.Invoke())
                    yield break;
                yield return Timing.WaitForSeconds(1f);
            }
            action?.Invoke();
        }
    }
}
