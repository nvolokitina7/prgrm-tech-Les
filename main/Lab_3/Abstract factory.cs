using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    interface IGirlTribute { void GoToArena(); }
    interface IBoyTribute { void GoToArena(); }
    class GirlDistrict1 : IGirlTribute 
    { public void GoToArena() => Console.WriteLine("Девушка из Дистрикта 1 вышла на арену."); }
    class BoyDistrict1 : IBoyTribute 
    { public void GoToArena() => Console.WriteLine("Парень из Дистрикта 1 вышел на арену."); }
    class GirlDistrict12 : IGirlTribute 
    { public void GoToArena() => Console.WriteLine("Девушка из Дистрикта 12 вышла на арену."); }
    class BoyDistrict12 : IBoyTribute 
    { public void GoToArena() => Console.WriteLine("Парень из Дистрикта 12 вышел на арену."); }

    interface IReaping
    {
        IGirlTribute PickGirl();
        IBoyTribute PickBoy();
    }
    class District1 : IReaping
    {
        public IGirlTribute PickGirl() => new GirlDistrict1();
        public IBoyTribute PickBoy() => new BoyDistrict1();
    }
    class District12 : IReaping
    {
        public IGirlTribute PickGirl() => new GirlDistrict12();
        public IBoyTribute PickBoy() => new BoyDistrict12();
    }

}
