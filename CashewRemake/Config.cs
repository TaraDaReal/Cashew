using Exiled.API.Interfaces;
using System.ComponentModel;

namespace CashewRemake
{
    public sealed class Config : IConfig
    {
        [Description("Should the plugin be enabled?")]
        public bool IsEnabled { get; set; } = true;
        [Description("Enable debug logs?")]
        public bool Debug { get; set; } = false;

        public CashewRole CashewRole { get; set; } = new CashewRole();
    }
}
