using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EvolutionDX
{
    static class EvoUtil
    {
        static Random rnd = new Random();
        static Settings Settings = new Settings();

        public static float GetRandomFloat()
        {
            return (float)rnd.NextDouble();
        }

        public static float GetRandomFloat(float maxValue)
        {
            return ((float)rnd.NextDouble())*maxValue;
        }

        public static float GetRandomFloat(float minValue, float maxValue)
        {
            return minValue + ((float)rnd.NextDouble()) * (maxValue - minValue);
        }

        public static int GetRandomInt(int maxValue)
        {
            return (int)(rnd.NextDouble() * maxValue);
        }

        public static int GetRandomInt(int minValue, int maxValue)
        {
            return minValue + (int)(rnd.NextDouble() * (maxValue - minValue));
        }

        public static T GetSetting<T>(Setting key, T defaultValue)
        {
            return Settings.GetObject(key, defaultValue);
        }

    }
}
