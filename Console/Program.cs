using System;
using System.Linq;

class Program
{
    static void Main(string[] args)

    {
        var machine = Multiplication.Create("***X**");

        do
        {
            Console.WriteLine();
            Console.WriteLine(machine.Tape);
            Console.WriteLine(string.Join("", Enumerable.Range(0, machine.Tape.DistanceFromLeftEnd).Select(_ => " ")) + "_");
            Console.WriteLine(machine.StateString);
            Console.WriteLine(machine);
            Console.ReadKey();
        }
        while (machine.MoveNext());

        foreach(var i in Enumerable.Range(1, 5).Reverse())
        {
            Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}