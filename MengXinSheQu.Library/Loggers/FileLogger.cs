using System.Text;

namespace MengXinSheQu.Library.Loggers
{
    /// <summary>
    /// 文件日志封装类
    /// </summary>
    /// <param name="path">文件路径</param>
    public class FileLogger(string path) : IDisposable
    {
        private readonly StringBuilder _builder = new();
        /// <summary>
        /// 文件路径
        /// </summary>
        public string Path { get; } = path;
        /// <inheritdoc/>
        public void Dispose()
        {
            File.WriteAllText(Path, _builder.ToString());
            _builder.Clear();
        }
        /// <summary>
        /// 向文件写入一段日志信息
        /// </summary>
        /// <param name="msg">要写入文本</param>
        /// <param name="writeToFile">是否立刻写入文件</param>
        public void Write(string msg,bool writeToFile = true)
        {
            if (!File.Exists(Path))
                File.WriteAllText(Path, "");
            _builder.AppendLine(msg);

            if(writeToFile)
                File.WriteAllText(Path, _builder.ToString());
        }
    }
}
