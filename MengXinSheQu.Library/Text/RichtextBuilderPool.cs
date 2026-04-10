using PoolingLib;

namespace MengXinSheQu.Library.Text
{
    /// <summary>
    /// <see cref="RichtextBuilderPool "/>对象池
    /// </summary>
    public class RichtextBuilderPool : BasePool<RichtextBuilderPool, RichtextBuilder>
    {
        /// <inheritdoc/>
        public override void Return(RichtextBuilder sb)
        {
            if (sb != null)
            {
                sb.Clear();
                _pool.Enqueue(sb);
            }
        }
        ///<summary>
        /// 将<see cref="RichtextBuilderPool"/>组合后转化为文本，同时返回至对象池
        /// </summary>
        /// <param name="sb">要返还的System.Text.StringBuilder</param>
        /// <returns><see cref="RichtextBuilderPool"/>转化后的字符串</returns>
        /// <exception cref="NullReferenceException"></exception>
        public string ToStingReturn(RichtextBuilder sb)
        {
            if (sb == null)
                throw new NullReferenceException(nameof(sb));
            var str = sb.ToString();
            Return(sb);

            return str;
        }
    }
}
