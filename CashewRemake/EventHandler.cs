using System.Linq;
using Exiled.Events.EventArgs.Scp173;
using Exiled.CustomRoles.API;

namespace CashewRemake
{
    internal sealed class EventHandler
    {
        private Plugin plugin;
        public EventHandler(Plugin plugin) => this.plugin = plugin;

        public void OnAddingObserver(AddingObserverEventArgs ev)
        {
            if (ev.Player.GetCustomRoles().Any(role => role.Id == 1734))
            {
                ev.IsAllowed = false;
            }
        }
    }
}
