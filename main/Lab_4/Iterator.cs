using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    interface ITributeIterator
    {
        bool HasNext(); 
        string Next(); 
    }
    interface ITributeCollection
    {
        ITributeIterator CreateIterator();
    }
    class DistrictRoster : ITributeCollection
    {
        private string[] _tributes = { "Китнисс Эвердин", "Пит Мелларк", "Рута", "Катон", "Лиса" };

        public int Count => _tributes.Length;
        public string GetTribute(int index) => _tributes[index];
        public ITributeIterator CreateIterator()
        {
            return new TributeIterator(this);
        }
    }
    class TributeIterator : ITributeIterator
    {
        private readonly DistrictRoster _roster;
        private int _currentIndex = 0;
        public TributeIterator(DistrictRoster roster)
        {
            _roster = roster;
        }
        public bool HasNext()
        {
            return _currentIndex < _roster.Count;
        }
        public string Next()
        {
            string tribute = _roster.GetTribute(_currentIndex);
            _currentIndex++;
            return tribute;
        }
    }
}
