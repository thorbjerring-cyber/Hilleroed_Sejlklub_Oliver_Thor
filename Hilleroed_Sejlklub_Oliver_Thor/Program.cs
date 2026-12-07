using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
Console.WriteLine("Hello, World!");

IMember m1 = new Member("Oliver", "12121212", "oliver@zealand.dk", "Roskilde", "4A");
Console.WriteLine(m1);

IBoat b1 = new Boat("Slice of life", "Winner Optimist", "2003", "DEN1842", BoatType.EuropeDinghy, "3.35 meters long, 1.38 meters wide");
Console.WriteLine(b1);
