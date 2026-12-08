using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;

Console.WriteLine("Hello, World!");


//skabelse, members

IMember m1 = new Member("Thor", "223232", "Adjerne@gmail.com", "Roskilde", "A12");
IMember m2 = new Member("Anders", "21233", "Bjarni@outlook.com", "Hellerup","E23");
IMember m3 = new Member("Signe", "36101939", "Signuup@gmail.com", "Roskilde", "E12");

//skabelse, både

IBoat b1 = new Boat("Vilma", "Skoda", "2002", "2313", BoatType.Tera, "23m2");
IBoat b2 = new Boat("Margit", "BoatMW", "2005", "4195", BoatType.KeelBoat, "32m2");
IBoat b3 = new Boat("Lars", "Zen", "2007", "9515", BoatType.LaserDinghy, "12m2");

//test af properties på member

Console.WriteLine();
Console.WriteLine();

Console.WriteLine(m1.AmountOfBookings);
Console.WriteLine(m1.BoatSpace);
Console.WriteLine(m1.City);
Console.WriteLine(m1.Id);
Console.WriteLine(m1.Mail);
Console.WriteLine(m1.Mobile);
Console.WriteLine(m1.Name);

m1.Mail = "blabla";

//skabelse, member repository

Console.WriteLine();
Console.WriteLine();

IMemberRepository mr1 = new MemberRepository();

//Test af tilføjning af medlemmer

Console.WriteLine();
Console.WriteLine();

mr1.AddMember(m1);
mr1.AddMember(m2);
mr1.AddMember(m3);

//test af printallmembers

Console.WriteLine();
Console.WriteLine();

mr1.PrintAllMembers();

//test af count property

Console.WriteLine();
Console.WriteLine();

Console.WriteLine(mr1.Count);

//test af getmembermymobile

Console.WriteLine();
Console.WriteLine();

Console.WriteLine(mr1.GetMemberByMobile("223232"));

//removemembertest

Console.WriteLine();
Console.WriteLine();

mr1.RemoveMemberByMobile("223232");

mr1.PrintAllMembers();

//test af update

Console.WriteLine();
Console.WriteLine();

mr1.UpdateMemberDetails(m2.Mobile, "blbla", "D30", "Hellerup", "Søren");
mr1.PrintAllMembers();

//test af skabelse af booking og udskrivning

Console.WriteLine();
Console.WriteLine();

IBooking bo1 = new Booking(m1, b1, "Syd", 11, 20, 23, 20);

Console.WriteLine(bo1);

//test af skabelse af bookingrepo, tilføjelse af booking, og udskrivning

Console.WriteLine();
Console.WriteLine();

IBookingRepository bor1 = new BookingRepository();

bor1.AddBooking(bo1);

bor1.PrintAll();

//Udskrivning 
//test af udskrivning af grupperinger af bookings, (ser ud til at bo1 er upcoming selvom startdagen er den 11???)

Console.WriteLine();
Console.WriteLine();

Console.WriteLine("active bookings");
foreach (IBooking booking in bor1.GetActive())
{
    Console.WriteLine(booking);
}

Console.WriteLine("ended bookings");
foreach (IBooking booking in bor1.GetEnded())
{
    Console.WriteLine(booking);
}

Console.WriteLine("upcoming bookings");
foreach (IBooking booking in bor1.GetUpcoming())
{
    Console.WriteLine(booking);
}

Console.WriteLine("expired bookings");
foreach (IBooking booking in bor1.GetExpired())  //dont repeat yourself, kan sikkert gøres meget kortere
{
    Console.WriteLine(booking);
}