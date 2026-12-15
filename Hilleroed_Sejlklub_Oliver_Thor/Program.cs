using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;
Console.WriteLine("Hello, World!");


// Udskrive ClubInfo
Console.WriteLine(ClubInfo.getInstance());


// Opretter et katalog med bådtyper
BoatCatalog catalog = new BoatCatalog();


// Henter bådtyper fra kataloget
BoatType optimist = catalog.GetBoatType("Optimist");
BoatType laser = catalog.GetBoatType("Laser");
BoatType europe = catalog.GetBoatType("Europe");
BoatType snipe = catalog.GetBoatType("Snipe");
BoatType longKeeledMotorailer = catalog.GetBoatType("Long-Keeled-Motorsailer");



IMember m1 = new Member("Oliver", "12121212", "oliver@zealand.dk", "Roskilde", "4A");
Console.WriteLine(m1);

IBoat b1 = new SailBoat("Slice of life", "Winner Optimist", "2003", europe, "DEN1842");
Console.WriteLine(b1);

IBoat b2 = new MotorBoat("Fast", "LM24", "2008", longKeeledMotorailer, 16);

IBoatRepository boatRepo = new BoatRepository();

// Tilføje båd til bådrepository
boatRepo.AddBoat(b1);
boatRepo.AddBoat(b2);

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

Boat b3 = new SailBoat("McLovin", "Winner Optimist", "2008", europe, "DEN1265");
boatRepo.AddBoat(b3);
Console.WriteLine("Udskriver den nye liste af både");
boatRepo.PrintAllBoats();

Console.WriteLine("Tester remove metoden og fjerner McLovin");
boatRepo.RemoveBoat(b3);
Console.WriteLine("Udskriver den nye liste af både");
boatRepo.PrintAllBoats();


