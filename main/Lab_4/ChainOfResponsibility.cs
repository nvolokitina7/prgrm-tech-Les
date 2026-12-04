using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    abstract class SponsorHandler
    {
        protected SponsorHandler _nextHandler;
        public SponsorHandler SetNext(SponsorHandler nextHandler)
        {
            _nextHandler = nextHandler;
            return nextHandler;
        }
        public abstract void HandleRequest(string item, int cost);
    }
    class FanSponsor : SponsorHandler
    {
        public override void HandleRequest(string item, int cost)
        {
            if (cost <= 100)
            {
                Console.WriteLine($"Зритель-спонсор оплатил посылку «{item}» за {cost} монет.");
            }
            else if (_nextHandler != null)
            {
                Console.WriteLine($"Зрителю дорого ({cost} монет) -> передаёт запрос ментору.");
                _nextHandler.HandleRequest(item, cost);
            }
        }
    }
    class Mentor : SponsorHandler
    {
        public override void HandleRequest(string item, int cost)
        {
            if (cost <= 500)
            {
                Console.WriteLine($"Ментор Хеймитч собрал деньги и отправил «{item}» за {cost} монет.");
            }
            else if (_nextHandler != null)
            {
                Console.WriteLine($"Ментору не хватает бюджета ({cost} монет) -> передаёт запрос элите Капитолия.");
                _nextHandler.HandleRequest(item, cost);
            }
        }
    }
    class CapitolElite : SponsorHandler
    {
        public override void HandleRequest(string item, int cost)
        {
            Console.WriteLine($"Богатая элита Капитолия оплатила эксклюзив: «{item}» за {cost} монет.");
        }
    }
}

