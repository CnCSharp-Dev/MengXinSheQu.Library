using System.Runtime.Serialization.Formatters.Binary;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// 用于处理二进制文件的转化类
    /// </summary>
    public static class BinarySerializer
    {
        /// <summary>
        /// 将数据以二进制写入文件路径
        /// </summary>
        /// <typeparam name="TObject">数据的泛型</typeparam>
        /// <param name="obj">目标对象</param>
        /// <param name="filePath">文件路径</param>
        public static void Serialize<TObject>(TObject obj, string filePath)
        {
            FileStream fileStream = File.Create(filePath);
            try
            {
                BinaryFormatter binaryFormatter = new();
                binaryFormatter.Serialize(fileStream, obj);
            }
            catch { }
        }
        /// <summary>
        /// 将目标二进制文件读取并转化为对象
        /// </summary>
        /// <typeparam name="TObject">数据的泛型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <returns>读取出的数据</returns>
        public static TObject? Deserialize<TObject>(string filePath)
        {
            FileStream fileStream = File.OpenRead(filePath);
            TObject? t = default;
            try
            {
                BinaryFormatter binaryFormatter = new();
                t = (TObject)binaryFormatter.Deserialize(fileStream);
            }
            catch { }
            return t;
        }
    }
}
