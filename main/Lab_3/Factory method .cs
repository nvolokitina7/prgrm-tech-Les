using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    public interface IWeapon
    {  
        int Damage { get; }
        public void Bring(); 
    }

    class Bow : IWeapon
    {
        public int Damage => 30;
        public void Bring() => Console.WriteLine("Трибут получил лук."); 
    }
    class Spear : IWeapon
    {
        public int Damage => 50;
        public void Bring() => Console.WriteLine("Трибут получил копье.");
    }

    abstract class ArenaChest
    { public abstract IWeapon GetWeapon(); }
    class ArcherChest : ArenaChest
    { public override IWeapon GetWeapon() => new Bow(); }
    class WarriorChest : ArenaChest
    { public override IWeapon GetWeapon() => new Spear(); }
}
