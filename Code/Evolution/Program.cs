using System;

namespace EvolutionDX
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            using (Evolution evolution = new Evolution())
            {
                evolution.Run();
            }
        }
    }
}

