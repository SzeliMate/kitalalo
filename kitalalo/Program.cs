using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> szavak = new List<string>
        {
            "biciska", "baba", "asztal", "fogoly", "bicska",
            "farkas", "almafa", "babona", "gerinc", "dervis",
            "bagoly", "ecetes", "angyal", "boglya",
        };

        Random rand = new Random();
        string titkos = szavak[rand.Next(szavak.Count)];

        List<char> kitalal = new List<char>();
        int maxrossz = 15;
        int rossz = 0;
        Console.WriteLine("Találd ki a rejtett szót!");
