using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    interface ISurvivalStrategy
    {
        void Act(string tributeName);
    }
    class HideStrategy : ISurvivalStrategy
    {
        public void Act(string tributeName)
        {
            Console.WriteLine($"{tributeName} залез на дерево, прячется от других трибутов.");
        }
    }
    class AttackStrategy : ISurvivalStrategy
    {
        public void Act(string tributeName)
        {
            Console.WriteLine($"{tributeName} получил лук, атакует соперников.");
        }
    }
    class SearchWaterStrategy : ISurvivalStrategy
    {
        public void Act(string tributeName)
        {
            Console.WriteLine($"{tributeName} ищет безопасный водоем, пополняет запасы воды");
        }
    }
    class Tribute
    {
        public string Name;
        private ISurvivalStrategy _strategy;

        public Tribute(string name, ISurvivalStrategy startStrategy)
        {
            Name = name;
            _strategy = startStrategy;
        }
        public void SetStrategy(ISurvivalStrategy newStrategy)
        {
            _strategy = newStrategy;
        }
        public void Survive()
        {
            _strategy.Act(Name);
        }
    }
}
