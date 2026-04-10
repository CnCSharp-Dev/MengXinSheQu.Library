using System.Text.RegularExpressions;

namespace MengXinSheQu.Library.Text
{
    /// <summary>
    /// 正则表达式比较器
    /// </summary>
    public static class RegexComparer
    {
        /// <summary>
        /// 富文本正则表达式
        /// </summary>
        public static readonly Regex RitchTextRegex = new(@"<.*?>", RegexOptions.Compiled);
        /// <summary>
        /// 大小写纠正正则表达式
        /// </summary>
        public static readonly Regex LowercaseRegex = new(@"([A-Z])([a-z]+)", RegexOptions.Compiled);
        private const string LowercaseReplacement = "$1<lowercase>$2</lowercase>";
        /// <summary>
        /// 判断当前文本是不是UnityTMP富文本
        /// </summary>
        /// <param name="input">要判断的文本</param>
        /// <returns>如果文本是富文本则返回<see langword="true"/>，否则返回<see langword="false"/></returns>
        public static bool IsRichText(string input)
        {
            return RitchTextRegex.IsMatch(input);
        }
        /// <summary>
        /// 将Hint的错误大小写纠正
        /// </summary>
        /// <param name="input">输入的文本</param>
        /// <returns>纠正后的文本</returns>
        public static string ReplaceLower(string input)
        {
            return LowercaseRegex.Replace(input, LowercaseReplacement);
        }
    }
}
