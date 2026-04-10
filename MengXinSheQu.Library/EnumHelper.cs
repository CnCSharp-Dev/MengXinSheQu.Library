namespace MengXinSheQu.Library
{
    /// <summary>
    /// 枚举帮助器，负责指定的<see cref="Enum"/>泛型
    /// </summary>
    /// <typeparam name="TEnum"></typeparam>
    public static class EnumHelper<TEnum> where TEnum : Enum
    {
        static EnumHelper()
        {
            _enumValue = Enum.GetValues(typeof(TEnum)).ToArray<TEnum>();
            _nameValue = Enum.GetNames(typeof(TEnum));
            TypeCode = Type.GetTypeCode(Enum.GetUnderlyingType(typeof(TEnum)));
            UnderlyingType = Enum.GetUnderlyingType(typeof(TEnum));
        }
        private static TEnum[] _enumValue = [];
        private static string[] _nameValue = [];
        /// <summary>
        /// 所以的枚举项
        /// </summary>
        public static TEnum[] Values
        {
            get
            {
                if (_enumValue.Length > 0)
                    return _enumValue;
                return _enumValue = Enum.GetValues(typeof(TEnum)).ToArray<TEnum>();
            }
        }
        /// <summary>
        /// 所以的枚举名
        /// </summary>
        public static string[] Names
        {
            get
            {
                if (_nameValue.Length > 0)
                    return _nameValue;
                return _nameValue = Enum.GetNames(typeof(TEnum));
            }
        }
        /// <summary>
        /// 枚举的
        /// </summary>
        public static Type UnderlyingType { get; }
        /// <summary>
        /// 当前枚举的数值类型
        /// </summary>
        public static TypeCode TypeCode { get; }
    }
}
