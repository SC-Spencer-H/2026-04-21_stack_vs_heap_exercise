using System;
using System.Collections.Generic;
using System.Text;

namespace _2026_04_21_stack_vs_heap_exercise
{
    internal class Character
    {
        public string Name;
        public int Health;

        public Character(string name)
        {
            Name = name;
            Health = 100;
        }

        public static void DamageCharacter(Character character, int damage)
        {
            character.Health -= damage;
            Console.WriteLine(character.Health);
        }
    }
}
