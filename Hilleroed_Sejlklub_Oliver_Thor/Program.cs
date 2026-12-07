using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;
Console.WriteLine("Hello, World!");

IMember m1 = new Member("Oliver", "12121212", "oliver@zealand.dk", "Roskilde", "4A");
Console.WriteLine(m1);

IBoat b1 = new Boat("Slice of life", "Winner Optimist", "2003", "DEN1842", BoatType.EuropeDinghy, "3.35 meters long, 1.38 meters wide");
Console.WriteLine(b1);

IBoatRepository boatRepo = new BoatRepository();

// Tilføje båd til bådrepository
boatRepo.AddBoat(b1);

Console.WriteLine("Udskrivning af alle både");
boatRepo.PrintAllBoats();

Console.WriteLine("Tester GetAll() metoden");
foreach (IBoat item in boatRepo.GetAll())
{
    Console.WriteLine(item);
}

Console.WriteLine("Tester GetBoatBySailNumber");
IBoat foundSailNumber = boatRepo.GetBoatBySailNumber("DEN1842");
if (foundSailNumber != null)
{
    Console.WriteLine("Båden er fundet");
    Console.WriteLine(foundSailNumber);
}else
{
    Console.WriteLine("Båden blev ikke fundet");
}

IBoat b2 = new Boat("McLovin", "Winner Optimist", "2008", "DEN1265", BoatType.EuropeDinghy, "3.35 meters long, 1.38 meters wide");
boatRepo.AddBoat(b2);
Console.WriteLine("Udskriver den nye liste af både");
boatRepo.PrintAllBoats();

Console.WriteLine("Tester remove metoden og fjerner McLovin");
boatRepo.RemoveBoat(b2);
Console.WriteLine("Udskriver den nye liste af både");
boatRepo.PrintAllBoats();