using LabApi.Events.Handlers;
using MengXinSheQu.Library.Attributes;
using UnityEngine;

namespace MengXinSheQu.Library.Components
{
    [LabApiEventHandler]
    internal class InternalCompoentHandler
    {
        public static GameObject CoreEventHandler { get; private set; }
        [LabApiEvent(typeof(ServerEvents),nameof(ServerEvents.WaitingForPlayers))]
        public static void OnServerWaitingForPlayers()
        {
            if(CoreEventHandler != null)
                UnityEngine.Object.Destroy(CoreEventHandler);
            CoreEventHandler = new GameObject($"MengXinSheQu.Library_EventHandler");

            CoreEventHandler.AddComponent<StandardBehaviour>();
        }
    }
}
