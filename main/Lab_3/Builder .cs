using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    class Arena
    {
        public string Biome;
        public string Mutts;
        public int TrapsCount;
        public bool HasToxicFog;

        public void Show()
        {
            Console.WriteLine($"Природная зона: {Biome}");
            Console.WriteLine($"Переродки: {Mutts}");
            Console.WriteLine($"На арене {TrapsCount} активных ловушек");
            Console.WriteLine($"Ядовитый туман: {(HasToxicFog ? "активен" : "не активен")}");
        }
    }

    interface IArenaBuilder
    {
        void BuildBiome();
        void BuildMutts();
        void BuildTraps();
        void BuildToxicFog();
        Arena GetArena();
    }

    class JungleArenaBuilder : IArenaBuilder
    {
        private Arena _arena = new Arena();

        public void BuildBiome() => _arena.Biome = "Тропический лес";
        public void BuildMutts() => _arena.Mutts = "Сойки-говоруны";
        public void BuildTraps() => _arena.TrapsCount = 75;
        public void BuildToxicFog() => _arena.HasToxicFog = true;
        public Arena GetArena() => _arena;
    }

    class Gamemaker
    {
        public void CreateArena(IArenaBuilder builder)
        {
            builder.BuildBiome();
            builder.BuildMutts();
            builder.BuildTraps();
            builder.BuildToxicFog();
        }
    }
}
