using Newtonsoft.Json;

namespace MengXinSheQu.Library.Text
{
    /// <summary>
    /// 用于处理Json文件的转化类
    /// </summary>
    /// <typeparam name="TObject">文件所存在的Json对象的泛型</typeparam>
    public class JsonFileSerializer<TObject> where TObject : class, new()
    {
        /// <summary>
        /// 文件的路径
        /// </summary>
        public string Path { get; }
        /// <summary>
        /// 从文件路径创建<see cref="JsonFileSerializer{TObject}"/>
        /// </summary>
        /// <param name="file">文件路径</param>
        /// <exception cref="ArgumentNullException"></exception>
        public JsonFileSerializer(string file)
        {
            if (string.IsNullOrEmpty(file)) throw new ArgumentNullException(nameof(file));
            Path = file;
            if (!File.Exists(file)) File.WriteAllText(file, JsonConvert.SerializeObject(new TObject()));
        }
        /// <summary>
        /// 将对象转化为Json字符串后写入进目标文件
        /// </summary>
        /// <param name="obj">要转换对象</param>
        /// <returns>Json字符串</returns>
        public string Serialize(TObject obj)
        {
            var res = JsonConvert.SerializeObject(obj);
            File.WriteAllText(Path, res);
            return res;
        }
        /// <summary>
        /// 读取文件，并将Json字符串转化为对象
        /// </summary>
        /// <returns>转换后的对象</returns>
        public TObject? Deserialize()
        {
            return JsonConvert.DeserializeObject<TObject>(File.ReadAllText(Path));
        }
    }
}