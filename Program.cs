//1 задание

using System;

class Program1
{
    static void Main()
    {

        Instrument[] band = {
            new Guitar(),
            new Drum(),
            new Instrument()
        };


        foreach (var i in band)
        {
            i.Play();
        }

        Console.ReadLine();
    }
}

class Instrument
{
    public virtual void Play()
    {
        Console.WriteLine("Играет музыка...");
    }
}

class Guitar : Instrument
{
    public override void Play()
    {
        Console.WriteLine("Брень-брень!");
    }
}

class Drum : Instrument
{
    public override void Play()
    {
        Console.WriteLine("Бум-бум!");
    }
}

//2 задание

using System;

class Program2
{
    static void Main()
    {
        Message[] messages = {
            new Email(),
            new SMS(),
            new Message()
        };

        foreach (var m in messages)
        {
            m.Send(); 
        }

        Console.ReadLine();
    }
}

class Message
{
    public virtual void Send()
    {
        Console.WriteLine("Сообщение отправлено.");
    }
}

class Email : Message
{
    public override void Send()
    {
        Console.WriteLine("Email отправлен!");
    }
}

class SMS : Message
{
    public override void Send()
    {
        Console.WriteLine("SMS отправлено!");
    }
}

//3 задание

using System;

class Program3
{
    static void Main()
    {
        Food[] lunch = {
            new Pizza(),
            new Burger(),
            new Food()
        };

        foreach (var f in lunch)
        {
            f.Eat();
        }

        Console.ReadLine();
    }
}

class Food
{
    public virtual void Eat()
    {
        Console.WriteLine("Едим...");
    }
}

class Pizza : Food
{
    public override void Eat()
    {
        Console.WriteLine("Едим пиццу!");
    }
}

class Burger : Food
{
    public override void Eat()
    {
        Console.WriteLine("Едим бургер!");
    }
}
//4 задание

using System;

class Program4
{
    static void Main()
    {
        Shape[] shapes = { 
            new Circle(), 
            new Triangle() 
        };
        
        foreach (var s in shapes) 
        {
            Console.WriteLine(s.Draw());
        }
        
        Console.ReadLine();
    }
}

abstract class Shape
{
    public abstract string Draw();
}

class Circle : Shape
{
    public override string Draw()
    {
        return "Рисую круг";
    }
}

class Triangle : Shape
{
    public override string Draw()
    {
        return "Рисую треугольник";
    }
}

//5 задание

using System;

class Program5
{
    static void Main()
    {
        Player[] team = {
            new Warrior(),
            new Archer(),
            new Player()
        };

        foreach (var p in team)
        {
            p.Attack();
        }

        Console.ReadLine();
    }
}

class Player
{
    public virtual void Attack()
    {
        Console.WriteLine("Атакую!");
    }
}

class Warrior : Player
{
    public override void Attack()
    {
        Console.WriteLine("Рублю мечом!");
    }
}

class Archer : Player
{
    public override void Attack()
    {
        Console.WriteLine("Стреляю из лука!");
    }
}