using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    public interface IArenaControl
    {
        void TriggerTrap(string trapName, string sector);
    }
    public class RealArenaControl : IArenaControl
    {
        public void TriggerTrap(string trapName, string sector)
        {
            Console.WriteLine($"[АРЕНА] Ловушка '{trapName}' активирована в секторе {sector}.");
        }
    }
    public class ArenaControlProxy : IArenaControl
    {
        private readonly RealArenaControl _realArena;
        private readonly string _gamemakerName;
        private readonly string _clearanceLevel;
        public ArenaControlProxy(RealArenaControl realArena, string gamemakerName, string clearanceLevel)
        {
            _realArena = realArena;
            _gamemakerName = gamemakerName;
            _clearanceLevel = clearanceLevel;
        }
        public void TriggerTrap(string trapName, string sector)
        {
            Console.WriteLine($"[Журнал Капитолия] Распорядитель {_gamemakerName} запрашивает запуск '{trapName}'.");
            if (_clearanceLevel != "HeadGamemaker")
            {
                Console.WriteLine($"[Отказ] Недостаточно прав! Уровень '{_clearanceLevel}' не позволяет запускать ловушки.\n");
                return;
            }
            _realArena.TriggerTrap(trapName, sector);
            Console.WriteLine();
        }
    }
}
