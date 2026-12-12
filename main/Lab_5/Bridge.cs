using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20
{
    public interface IMentor
    {
        void ConductSession(string tributeName, string skill);
    }

    public class HaymitchMentor : IMentor
    {
        public void ConductSession(string tributeName, string skill)
        {
            Console.WriteLine($"[Хеймитч] Даёт трибуту {tributeName} наставления: {skill}.");
        }
    }
    public class EffieMentor : IMentor
    {
        public void ConductSession(string tributeName, string skill)
        {
            Console.WriteLine($"[Эффи] Отрабатывает с трибутом {tributeName} идеальные манеры и подачу: {skill}.");
        }
    }
    public class FinnickMentor : IMentor
    {
        public void ConductSession(string tributeName, string skill)
        {
            Console.WriteLine($"[Финник] Тренирует трибута {tributeName} для показательных выступлений: {skill}.");
        }
    }
    public class TrainingProgram
    {
        protected readonly IMentor _mentor;
        public TrainingProgram(IMentor mentor)
        {
            _mentor = mentor;
        }
        public virtual void Train(string tributeName)
        {
            _mentor.ConductSession(tributeName, "базовые правила выживания на Арене");
        }
    }
    public class PublicRelationsTraining : TrainingProgram
    {
        public PublicRelationsTraining(IMentor mentor) : base(mentor) { }

        public override void Train(string tributeName)
        {
            _mentor.ConductSession(tributeName, "как понравиться спонсорам на интервью");
        }
    }
    public class CombatTraining : TrainingProgram
    {
        public CombatTraining(IMentor mentor) : base(mentor) { }
        public override void Train(string tributeName)
        {
            _mentor.ConductSession(tributeName, "владение оружием и защиту в ближнем бою");
        }
    }
}
