using Newtonsoft.Json;

namespace MengXinSheQu.Library.Text
{
    /// <summary>
    /// 用于处理Json的转化类
    /// </summary>
    public static class JsonSerializer
    {
        /// <summary>
        /// 从将Json字符串转化为数据
        /// </summary>
        /// <typeparam name="TObject">要读取对象的泛型</typeparam>
        /// <param name="json">Json字符串</param>
        /// <returns>读取出的对象</returns>
        public static TObject? FromJson<TObject>(string json)
        {
            return JsonConvert.DeserializeObject<TObject>(json);
        }
        /// <summary>
        /// 从将数据转化为Json字符串
        /// </summary>
        /// <typeparam name="TObject">要读取对象的泛型</typeparam>
        /// <param name="obj">要转换的对象</param>
        /// <returns>Json字符串</returns>
        public static string ToJson<TObject>(TObject obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
        /// <summary>
        /// 尝试从将Json字符串转化为数据
        /// </summary>
        /// <typeparam name="TObject">要读取对象的泛型</typeparam>
        /// <param name="json">Json字符串</param>
        /// <param name="obj">读取出来的对象</param>
        /// <returns>如果读取一切顺利则返回<see langword="true"/>，否则返回<see langword="false"/></returns>
        public static bool TryFromJson<TObject>(string json, out TObject? obj)
        {
            try
            {
                obj = JsonConvert.DeserializeObject<TObject>(json);
                return true;
            }
            catch
            {
                obj = default;
                return false;
            }
        }
        /// <summary>
        /// 尝试从将Json字符串转化为数据
        /// </summary>
        /// <typeparam name="TObject">要读取对象的泛型</typeparam>
        /// <param name="json">Json字符串</param>
        /// <param name="obj">读取出来的对象</param>
        /// <param name="exception">报错后抛出的错误</param>
        /// <returns>如果读取一切顺利则返回<see langword="true"/>，否则返回<see langword="false"/></returns>
        public static bool TryFromJson<TObject>(string json, out TObject? obj, out Exception? exception)
        {
            try
            {
                obj = JsonConvert.DeserializeObject<TObject>(json);
                exception = null;
                return true;
            }
            catch (Exception ex)
            {
                obj = default;
                exception = ex;
                return false;
            }
        }
    }
}
