using System.Text;
using UnityEngine;

namespace MengXinSheQu.Library.Text
{
    /// <summary>
    /// 用于构建富文本字符串的构建器，支持链式调用
    /// </summary>
    public class RichtextBuilder : IEquatable<RichtextBuilder>
    {
        private readonly StringBuilder _builder;

        /// <summary>
        /// 使用指定的StringBuilder初始化RichtextBuilder
        /// </summary>
        /// <param name="builder">要包装的StringBuilder实例</param>
        public RichtextBuilder(StringBuilder builder)
        {
            _builder = builder;
        }

        /// <summary>
        /// 初始化一个新的RichtextBuilder实例
        /// </summary>
        public RichtextBuilder()
        {
            _builder = new();
        }

        /// <summary>
        /// 追加普通文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder Append(string text)
        {
            _builder.Append(text);
            return this;
        }

        /// <summary>
        /// 追加一行文本（末尾添加换行符）
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLine(string text)
        {
            _builder.AppendLine(text);
            return this;
        }

        /// <summary>
        /// 追加一个空行
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLine()
        {
            _builder.AppendLine();
            return this;
        }

        /// <summary>
        /// 追加带有指定行高百分比的文本行
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="height">行高百分比</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLine(string text, short height)
        {
            AppendLine($"<line-height={height}%>{text}");
            return this;
        }

        /// <summary>
        /// 追加转换为小写的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithLowercase(string text)
        {
            Append($"<lowercase>{text}</lowercase>");
            return this;
        }

        /// <summary>
        /// 追加转换为大写的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithUppercase(string text)
        {
            Append($"<uppercase>{text}</uppercase>");
            return this;
        }

        /// <summary>
        /// 追加一行转换为小写的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithLowercase(string text)
        {
            AppendLine($"<lowercase>{text}</lowercase>");
            return this;
        }

        /// <summary>
        /// 追加一行转换为大写的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithUppercase(string text)
        {
            AppendLine($"<uppercase>{text}</uppercase>");
            return this;
        }

        /// <summary>
        /// 追加斜体文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithItalic(string text)
        {
            Append($"<i>{text}</i>");
            return this;
        }

        /// <summary>
        /// 追加一行斜体文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithItalic(string text)
        {
            AppendLine($"<i>{text}</i>");
            return this;
        }

        /// <summary>
        /// 追加指定水平位置百分比的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="pos">水平位置百分比</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithPos(string text, string pos)
        {
            Append($"<pos={pos}%>{text}</pos>");
            return this;
        }

        /// <summary>
        /// 追加一行指定水平位置百分比的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="pos">水平位置百分比</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithPos(string text, string pos)
        {
            AppendLine($"<pos={pos}%>{text}</pos>");
            return this;
        }

        /// <summary>
        /// 追加粗体文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithBold(string text)
        {
            Append($"<b>{text}</b>");
            return this;
        }

        /// <summary>
        /// 追加一行粗体文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithBold(string text)
        {
            AppendLine($"<b>{text}</b>");
            return this;
        }

        /// <summary>
        /// 追加指定对齐方式的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="tag">对齐方式标签</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithAlign(string text, AlignTag tag)
        {
            Append($"<align={tag.ToString().ToLower()}>{text}</align>");
            return this;
        }

        /// <summary>
        /// 追加一行指定对齐方式的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="tag">对齐方式标签</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithAlign(string text, AlignTag tag)
        {
            AppendLine($"<align={tag.ToString().ToLower()}>{text}</align>");
            return this;
        }

        /// <summary>
        /// 追加指定字体大小的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="size">字体大小（像素或百分比）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithSize(string text, string size)
        {
            Append($"<size={size}>{text}</size>");
            return this;
        }

        /// <summary>
        /// 追加一行指定字体大小的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="size">字体大小（像素或百分比）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithSize(string text, string size)
        {
            AppendLine($"<size={size}>{text}</size>");
            return this;
        }

        /// <summary>
        /// 追加指定颜色（十六进制或颜色名）的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="hexOrName">颜色十六进制值（如#FF0000）或颜色名称（如red）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(string text, string hexOrName)
        {
            Append($"<color={hexOrName}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加一行指定颜色（十六进制或颜色名）的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="hexOrName">颜色十六进制值（如#FF0000）或颜色名称（如red）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(string text, string hexOrName)
        {
            AppendLine($"<color={hexOrName}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加指定RGBA分量颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="r">红色分量（0-255）</param>
        /// <param name="g">绿色分量（0-255）</param>
        /// <param name="b">蓝色分量（0-255）</param>
        /// <param name="a">透明度分量（0-255）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(string text, byte r = 255, byte g = 255, byte b = 255, byte a = 255)
        {
            Append($"<color={new Color32(r, g, b, a).ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加一行指定RGBA分量颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="r">红色分量（0-255）</param>
        /// <param name="g">绿色分量（0-255）</param>
        /// <param name="b">蓝色分量（0-255）</param>
        /// <param name="a">透明度分量（0-255）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(string text, byte r = 255, byte g = 255, byte b = 255, byte a = 255)
        {
            AppendLine($"<color={new Color32(r, g, b, a).ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加指定Color32颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="color">Color32颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(string text, Color32 color)
        {
            Append($"<color={color.ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加一行指定Color32颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="color">Color32颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(string text, Color32 color)
        {
            AppendLine($"<color={color.ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加指定Color颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="color">Color颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(string text, Color color)
        {
            Append($"<color={color.ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加一行指定Color颜色的文本
        /// </summary>
        /// <param name="text">要追加的文本</param>
        /// <param name="color">Color颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(string text, Color color)
        {
            AppendLine($"<color={color.ToHex()}>{text}</color>");
            return this;
        }

        /// <summary>
        /// 追加小写结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithLowercase()
        {
            Append($"</lowercase>");
            return this;
        }

        /// <summary>
        /// 追加一行小写结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithLowercase()
        {
            AppendLine($"</lowercase>");
            return this;
        }

        /// <summary>
        /// 追加大写结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithUppercase()
        {
            Append($"</uppercase>");
            return this;
        }

        /// <summary>
        /// 追加一行大写结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithUppercase()
        {
            AppendLine($"</uppercase>");
            return this;
        }

        /// <summary>
        /// 追加斜体结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithItalic()
        {
            Append($"</i>");
            return this;
        }

        /// <summary>
        /// 追加一行斜体结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithItalic()
        {
            AppendLine($"</i>");
            return this;
        }

        /// <summary>
        /// 追加位置结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithPos()
        {
            Append($"</pos>");
            return this;
        }

        /// <summary>
        /// 追加一行位置结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithPos()
        {
            AppendLine($"</pos>");
            return this;
        }

        /// <summary>
        /// 追加粗体结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithBold()
        {
            Append($"</b>");
            return this;
        }

        /// <summary>
        /// 追加一行粗体结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithBold()
        {
            AppendLine($"</b>");
            return this;
        }

        /// <summary>
        /// 追加对齐结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithAlign()
        {
            Append($"</align>");
            return this;
        }

        /// <summary>
        /// 追加一行对齐结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithAlign()
        {
            AppendLine($"</align>");
            return this;
        }

        /// <summary>
        /// 追加字体大小结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithSize()
        {
            Append($"</size>");
            return this;
        }

        /// <summary>
        /// 追加一行字体大小结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithSize()
        {
            AppendLine($"</size>");
            return this;
        }

        /// <summary>
        /// 追加颜色结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendEndWithColor()
        {
            Append($"</color>");
            return this;
        }

        /// <summary>
        /// 追加一行颜色结束标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineEndWithColor()
        {
            AppendLine($"</color>");
            return this;
        }

        /// <summary>
        /// 追加小写开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithLowercase()
        {
            Append($"<lowercase>");
            return this;
        }

        /// <summary>
        /// 追加一行小写开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithLowercase()
        {
            AppendLine($"<lowercase>");
            return this;
        }

        /// <summary>
        /// 追加大写开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithUppercase()
        {
            Append($"<uppercase>");
            return this;
        }

        /// <summary>
        /// 追加一行大写开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithUppercase()
        {
            AppendLine($"<uppercase>");
            return this;
        }

        /// <summary>
        /// 追加斜体开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithItalic()
        {
            Append($"<i>");
            return this;
        }

        /// <summary>
        /// 追加一行斜体开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithItalic()
        {
            AppendLine($"<i>");
            return this;
        }

        /// <summary>
        /// 追加指定水平位置百分比的开始标签
        /// </summary>
        /// <param name="pos">水平位置百分比</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithPos(string pos)
        {
            Append($"<pos={pos}%>");
            return this;
        }

        /// <summary>
        /// 追加一行指定水平位置百分比的开始标签
        /// </summary>
        /// <param name="pos">水平位置百分比</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithPos(string pos)
        {
            AppendLine($"<pos={pos}%>");
            return this;
        }

        /// <summary>
        /// 追加粗体开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithBold()
        {
            Append($"<b>");
            return this;
        }

        /// <summary>
        /// 追加一行粗体开始标签
        /// </summary>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithBold()
        {
            AppendLine($"<b>");
            return this;
        }

        /// <summary>
        /// 追加指定对齐方式的开始标签
        /// </summary>
        /// <param name="tag">对齐方式标签</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithAlign(AlignTag tag)
        {
            Append($"<align={tag.ToString().ToLower()}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定对齐方式的开始标签
        /// </summary>
        /// <param name="tag">对齐方式标签</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithAlign(AlignTag tag)
        {
            AppendLine($"<align={tag.ToString().ToLower()}>");
            return this;
        }

        /// <summary>
        /// 追加指定字体大小的开始标签
        /// </summary>
        /// <param name="size">字体大小（像素或百分比）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithSize(string size)
        {
            Append($"<size={size}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定字体大小的开始标签
        /// </summary>
        /// <param name="size">字体大小（像素或百分比）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithSize(string size)
        {
            AppendLine($"<size={size}>");
            return this;
        }

        /// <summary>
        /// 追加指定颜色（十六进制或颜色名）的开始标签
        /// </summary>
        /// <param name="hexOrName">颜色十六进制值（如#FF0000）或颜色名称（如red）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(string hexOrName)
        {
            Append($"<color={hexOrName}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定颜色（十六进制或颜色名）的开始标签
        /// </summary>
        /// <param name="hexOrName">颜色十六进制值（如#FF0000）或颜色名称（如red）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(string hexOrName)
        {
            AppendLine($"<color={hexOrName}>");
            return this;
        }

        /// <summary>
        /// 追加指定RGBA分量颜色的开始标签
        /// </summary>
        /// <param name="r">红色分量（0-255）</param>
        /// <param name="g">绿色分量（0-255）</param>
        /// <param name="b">蓝色分量（0-255）</param>
        /// <param name="a">透明度分量（0-255）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(byte r = 255, byte g = 255, byte b = 255, byte a = 255)
        {
            Append($"<color={new Color32(r, g, b, a).ToHex()}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定RGBA分量颜色的开始标签
        /// </summary>
        /// <param name="r">红色分量（0-255）</param>
        /// <param name="g">绿色分量（0-255）</param>
        /// <param name="b">蓝色分量（0-255）</param>
        /// <param name="a">透明度分量（0-255）</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(byte r = 255, byte g = 255, byte b = 255, byte a = 255)
        {
            AppendLine($"<color={new Color32(r, g, b, a).ToHex()}>");
            return this;
        }

        /// <summary>
        /// 追加指定Color32颜色的开始标签
        /// </summary>
        /// <param name="color">Color32颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(Color32 color)
        {
            Append($"<color={color.ToHex()}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定Color32颜色的开始标签
        /// </summary>
        /// <param name="color">Color32颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(Color32 color)
        {
            AppendLine($"<color={color.ToHex()}>");
            return this;
        }

        /// <summary>
        /// 追加指定Color颜色的开始标签
        /// </summary>
        /// <param name="color">Color颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendWithColor(Color color)
        {
            Append($"<color={color.ToHex()}>");
            return this;
        }

        /// <summary>
        /// 追加一行指定Color颜色的开始标签
        /// </summary>
        /// <param name="color">Color颜色值</param>
        /// <returns>当前构建器实例</returns>
        public RichtextBuilder AppendLineWithColor(Color color)
        {
            AppendLine($"<color={color.ToHex()}>");
            return this;
        }
        /// <summary>
        /// 获取或设置指定索引处的字符
        /// </summary>
        /// <param name="index">字符索引</param>
        /// <returns>字符值</returns>
        public char this[int index] { get => _builder[index]; set => _builder[index] = value; }

        /// <summary>
        /// 获取此实例的最大容量
        /// </summary>
        public int MaxCapacity => _builder.MaxCapacity;

        /// <summary>
        /// 获取或设置此实例的容量
        /// </summary>
        public int Capacity { get => _builder.Capacity; set => _builder.Capacity = value; }

        /// <summary>
        /// 获取当前字符串的长度
        /// </summary>
        public int Lenght => _builder.Length;

        /// <summary>
        /// 清除当前构建器中的所有字符
        /// </summary>
        public void Clear() => _builder.Clear();
        /// <inheritdoc/>
        public override string ToString()
        {
            return _builder.ToString();
        }
        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is RichtextBuilder b && b._builder == _builder;
        }
        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        /// <inheritdoc/>
        public bool Equals(RichtextBuilder other)
        {
            return other._builder == _builder;
        }
    }
}