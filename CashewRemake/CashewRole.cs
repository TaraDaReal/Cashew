using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using UnityEngine;

namespace CashewRemake
{
    public class CashewRole : CustomRole
    {
        public override uint Id { get; set; } = 1734;
        public override RoleTypeId Role { get; set; } = RoleTypeId.Scp173;
        public override int MaxHealth { get; set; } // set in config
        public override string Name { get; set; } = "SCP-173-4 \"Cashew\"";
        public override string Description { get; set; }
        public override string CustomInfo { get; set; } = "SCP-173-4";
        public override bool KeepRoleOnChangingRole { get; set; } = false;
        public override bool IgnoreSpawnSystem { get; set; } = true;
        public override Vector3 Scale { get; set; } // set in config
    }
}
