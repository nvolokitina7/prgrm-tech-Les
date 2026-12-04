using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    internal class HungerGames
    {
        private static HungerGames currentGames;
        public int survive_tributes = 24;

        private HungerGames() { }
        public static HungerGames StartGames()
        { 
            if (currentGames == null) currentGames = new HungerGames();
                return currentGames;
        }

    }
}

