
using _2026_04_21_stack_vs_heap_exercise;

internal class Program
{
    static void Main()
    {
        int health = 100;
        Console.WriteLine(health);
        TakeDamage(health);
        Console.WriteLine(health);

        Console.WriteLine();

        Character character = new Character("");
        Console.WriteLine(character.Health);
        Character.DamageCharacter(character, 20);
        Console.WriteLine(character.Health);
    }

    static void TakeDamage(int health)
    {
        health -= 20;
        Console.WriteLine(health);
    }
}

// REFLECTION QUESTIONS:
//
// 1) Because int is a value type, the value of health was copied when passed into TakeDamage, so only that copy was modified and not the original variable
// 2) A class is a reference type, so when character is passed into DamageCharacter, it stores a reference to the same Character object. This means character.Health
//    points to the same variable inside and outside the method, so the modifications stick
// 3) Structs are stored on the stack
// 4) Classes are stored on the heap