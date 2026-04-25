using System;

public class Program
{
    public static void Main()
    {
        Start();
    }

    private static void Start()
    {
        Console.WriteLine("Choose your weapon:");
        Console.WriteLine("\t1. AK-47");
        Console.WriteLine("\t2. M5 shot mode");
        Console.WriteLine("\t3. M5 bomb mode");
        Console.WriteLine("\t4. Bomb");
        Console.Write("Your Option: ");
        var userWeapon = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Set your board:");
        var userBoard = Convert.ToDouble(Console.ReadLine());

        switch (userWeapon)
        {
            case 1:
                var userAK = new AK47(userBoard, 2000, 15);
                userAK.DamageClaculator();
                break;
            case 2:
                var userM5t = new M5t(userBoard, 1500, 10);
                userM5t.DamageClaculator();
                break;
            case 3:
                var userM5b = new M5b(userBoard, 300, 80);
                userM5b.DamageClaculator();
                break;
            case 4:
                var userBomb = new Bomb(userBoard, 50, 100);
                userBomb.DamageClaculator();
                break;
        }
    }
}

public class Gun
{
    public double range;
    public double damage;
    public double myBoard;
    public double health = 100;
    public Gun(double _board, double _range, double _damage )
    {
        myBoard = _board;
        range = _range;
        damage = _damage;
    }

    public void DamageClaculator()
    {
        if (myBoard <= range * 2)
        {
            Console.WriteLine($"Damage level is: {damage}");
            Console.WriteLine($"Health level is: {health - damage}");
        }
        else if (myBoard == range * 3)
        {
            Console.WriteLine($"Damage level is: {damage / 5}");
            Console.WriteLine($"Health level is: {health - damage / 5}");
        }
        else if (myBoard >= range * 3)
        {
            Console.WriteLine($"Damage level is: {damage - damage}");
            Console.WriteLine($"Health level is: {health}");
        }
        else if (myBoard >= range * 2)
        {
            Console.WriteLine($"Damage level is: {damage / 2}");
            Console.WriteLine($"Health level is: {health - damage / 2}");
        }
    }
}

public class AK47 : Gun
{
    public AK47(double _board, double _range, double _damage) : base(_board, _range, _damage) {}
}

public class M5t : Gun
{
    public M5t(double _board, double _range, double _damage) : base(_board, _range, _damage) {}
}

public class M5b : Gun
{
    public M5b(double _board, double _range, double _damage) : base(_board, _range, _damage) {}
}

public class Bomb : Gun
{
    public Bomb(double _board, double _range, double _damage) : base(_board, _range, _damage) {}
}
