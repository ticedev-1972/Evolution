using System;
using System.Configuration;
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
            T retval = (T)Convert.ChangeType(ConfigurationManager.AppSettings[key.ToString()], typeof(T));
            return (T)retval;
        }

    }
}
