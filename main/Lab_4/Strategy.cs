using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    interface ISurvivalStrategy
    {
        void Act(string name);
    }

    class HideStrategy : ISurvivalStrategy
    {
        public void Act(string name)
        {
            Console.WriteLine(name + " залез на дерево и сидит тихо, чтобы его не заметили.");
        }
    }

    class AttackStrategy : ISurvivalStrategy
    {
        public void Act(string name)
        {
            Console.WriteLine(name + " нашел лук и решил напасть на соперников.");
        }
    }
    class SearchWaterStrategy : ISurvivalStrategy
    {
        public void Act(string name)
        {
            Console.WriteLine(name + " ищет речку или ручей, пополняет запасы.");
        }
    }
    class Tribute
    {
        public string Name;
        private ISurvivalStrategy currentStrategy;

        public Tribute(string name, ISurvivalStrategy strategy)
        {
            Name = name;
            currentStrategy = strategy;
        }

        public void ChangeStrategy(ISurvivalStrategy nextStrategy)
        {
            currentStrategy = nextStrategy;
        }

        public void DoAction()
        {
            if (currentStrategy != null)
            {
                currentStrategy.Act(Name);
            }
            else
            {
                Console.WriteLine(Name + " пока не знает, что делать.");
            }
        }
    }
}
