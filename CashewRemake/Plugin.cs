using Exiled.API.Features;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using System;

using Scp173 = Exiled.Events.Handlers.Scp173;

namespace CashewRemake
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "CashewRemake";
        public override string Author => "imscared.exe";
        public override Version RequiredExiledVersion => new Version(9, 1, 0);
        public override Version Version => new Version(1, 0, 0, 0);

        private EventHandler eventHandler;

        public override void OnEnabled()
        {
            Config.CashewRole.Register();
            eventHandler = new EventHandler(this);

            Scp173.AddingObserver += eventHandler.OnAddingObserver;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            CustomRole.UnregisterRoles();

            Scp173.AddingObserver -= eventHandler.OnAddingObserver;

            eventHandler = null;
            base.OnDisabled();
        }
    }
}