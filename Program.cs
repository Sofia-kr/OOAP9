using System;

namespace GameAI
{
    public abstract class RaceAI
    {
        public void ExecuteTurn()
        {
            Build();
            TrainUnits();
            Attack();
            Defend();
            Console.WriteLine("------------------------");
        }

        protected virtual void Build()
        {
            Console.WriteLine($"{GetRaceName()} будує стандартні будівлі.");
        }

        protected virtual void TrainUnits()
        {
            Console.WriteLine($"{GetRaceName()} тренує базових юнітів.");
        }

        protected virtual void Attack()
        {
            Console.WriteLine($"{GetRaceName()} атакує звичайним способом.");
        }

        protected virtual void Defend()
        {
            Console.WriteLine($"{GetRaceName()} захищається стандартно.");
        }

        protected abstract string GetRaceName();
    }

    public class OrcAI : RaceAI
    {
        protected override string GetRaceName() => "Орки";

        protected override void Attack()
        {
            Console.WriteLine("Орки агресивно атакують! Сила і лють!");
        }
    }

    public class HumanAI : RaceAI
    {
        protected override string GetRaceName() => "Люди";

        protected override void Defend()
        {
            Console.WriteLine("Люди зводять укріплення та активно обороняються.");
        }
    }

    public class WildMonsterAI : RaceAI
    {
        protected override string GetRaceName() => "Дикі монстри";

        protected override void Build()
        {
            Console.WriteLine("Дикі монстри не будують – вони живуть у норах.");
        }

        protected override void TrainUnits()
        {
            Console.WriteLine("Монстри розмножуються стихійно, без тренувань.");
        }

        protected override void Attack()
        {
            Console.WriteLine("Монстри люто нападають без попередження!");
        }

        protected override void Defend()
        {
            Console.WriteLine("Монстри ховаються в лісах, але майже не обороняються.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Гра розпочата ===\n");

            RaceAI orcAI = new OrcAI();
            RaceAI humanAI = new HumanAI();
            RaceAI monsterAI = new WildMonsterAI();

            Console.WriteLine("Хід орків:");
            orcAI.ExecuteTurn();

            Console.WriteLine("Хід людей:");
            humanAI.ExecuteTurn();

            Console.WriteLine("Хід диких монстрів:");
            monsterAI.ExecuteTurn();

            Console.ReadKey();
        }
    }
} 