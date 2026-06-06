using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EvolutionDX
{

    public enum Setting
    {
        MaxActors,

        SpawnMinX,
        SpawnMaxX,
        SpawnMinY,
        SpawnMaxY,
        SpawnMinZ,
        SpawnMaxZ,

        DrawPhysx,
        MoveCells,
    }

    public class Settings
    {
        public T GetObject<T>(Setting key, T defaultValue)
        {
            // ConfigurationManager is not available in this runtime; return the provided default.
            return defaultValue;
        }

    }
}
