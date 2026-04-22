
using Monster1;
using System.Diagnostics.CodeAnalysis;

public class Program

{
    static void Main()
    {
        List<Monster> listOfMonster = new List<Monster>();

        Monster Goblin = new Monster("Goblin", 100, 20);
        Monster Dragon = new Monster("Dragon", 250, 50);
        Monster Skeleton = new Monster("Skeleton", 80, 15);
        Monster Orc = new Monster("Orc", 150, 30);
        Monster Slime = new Monster("Slime", 40, 120);
        Monster Vampire = new Monster("Vampire", 180, 100);

        Adding(Goblin, listOfMonster);
        Adding(Dragon, listOfMonster);
        Adding(Skeleton, listOfMonster);
        Adding(Orc, listOfMonster);
        Adding(Slime, listOfMonster);
        Adding(Vampire, listOfMonster);

        Console.WriteLine("All monsters:");
        foreach (Monster monster in listOfMonster)
        {

            Console.WriteLine($"{monster.Name} - HP: {monster.Health} - ATK: {monster.AttackPower}");
        }

        Console.WriteLine("Strong Monsters: (ATK>50)");
        StrongMonster(listOfMonster);

        Console.WriteLine("Tanky Monsters:(HP>50)");
        TankyMonster(listOfMonster);

        Console.WriteLine("Sorted by attack High-->Low");
        ByAttack(listOfMonster);

        Console.WriteLine("Sttrongest Monster:");
        StrongMonster(listOfMonster);


        Console.WriteLine("First Weak Monster (HP>50)");
        WeakestMonster(listOfMonster);








    }
    public static void Adding(Monster monster, List<Monster> list)
    {
        list.Add(monster);
    }

    public static void StrongMonster(List<Monster> list)
    {
        var strongMonster = list.Where(monster => monster.AttackPower > 50).ToList();

        foreach (Monster monster in strongMonster)
        {
            Console.WriteLine($"{monster.Name} - ATK: {monster.AttackPower}");
        }
    }
    public static void TankyMonster(List<Monster> list)
    {
        var tankyMonster = list.Where(monster => monster.Health > 100).ToList();
        foreach (Monster monster in tankyMonster)
        {
            Console.WriteLine($"{monster.Name} - Health: {monster.Health}");
        }
    }
    public static void ByAttack(List<Monster> list)
    {
        var attackMonster = list.OrderByDescending(monster => monster.AttackPower).ToList();
        foreach (Monster monster in attackMonster)
        {
            Console.WriteLine($"{monster.Name} - {monster.AttackPower}");
        }
    }

    public static void StrongestMonster(List<Monster> list)
    {
        var attackMonster = list.OrderByDescending(monster => monster.AttackPower).First();
        Console.WriteLine($"{attackMonster.Name} with {attackMonster.AttackPower} ATK");
    }

    public static void WeakestMonster(List<Monster> list)
    {
        var attackMonster = list.FirstOrDefault(monster => monster.Health < 50);
        if (attackMonster != null)
        {
            Console.WriteLine(attackMonster.Name);
        }
        else
        {
            Console.WriteLine("No exist");
        }
    }




}