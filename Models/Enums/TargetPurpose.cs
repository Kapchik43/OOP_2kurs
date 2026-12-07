using System;

namespace ComputerStoreApp.Models.Enums
{
    [Flags]
    public enum TargetPurpose
    {
        None = 0,
        Office = 1,
        Gaming = 2,
        Workstation = 4,
        Home = 8
    }
}
