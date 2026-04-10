using System.Reflection;

namespace MengXinSheQu.Library.EventBus
{
    internal class LabApiRegistrantionInfo
    {
        public object? Instance { get; set; } = null;
        public MethodInfo Method { get; set; }
        public Type? EventArgsType { get; set; }
        public bool IsStatic { get; set; }
        public Type? TargetType { get; set; } = null;
        public string? TargetEventName { get; set; } = null;
        public bool ExactMatch { get; set; } = false;
    }
}