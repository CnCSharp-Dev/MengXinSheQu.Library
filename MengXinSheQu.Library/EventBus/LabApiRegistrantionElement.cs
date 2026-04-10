using System.Reflection;

namespace MengXinSheQu.Library.EventBus
{
    internal class LabApiRegistrantionElement(EventInfo @event, Delegate handler)
    {
        public EventInfo Event { get; set; } = @event;
        public Delegate Handler { get; set; } = handler;
    }
}