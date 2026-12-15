using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;

Console.WriteLine("Hello, World!");


//skabelse, members

IMember m1 = new Member("Thor", "223232", "Adjerne@gmail.com", "Roskilde", "A12");
IMember m2 = new Member("Anders", "21233", "Bjarni@outlook.com", "Hellerup","E23");
IMember m3 = new Member("Signe", "36101939", "Signuup@gmail.com", "Roskilde", "E12");

//skabelse, både

BoatCatalog bc1 = new BoatCatalog();

BoatType optimist = bc1.GetBoatType("Optimist");
BoatType Laser = bc1.GetBoatType("Laser");
BoatType Snipe = bc1.GetBoatType("Snipe");

IBoat b1 = new SailBoat("Vilma", "Skoda", "2002", optimist,"123" );
IBoat b2 = new SailBoat("Margit", "BoatMW", "2005", Laser, "3213");
IBoat b3 = new SailBoat("Lars", "Zen", "2007",  Snipe, "834298");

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

//Skalbelse af boatrepo

IBoatRepository br1 = new BoatRepository();

br1.AddBoat(b1);
br1.AddBoat(b2);
br1.AddBoat(b3);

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
//test af udskrivning af grupperinger af bookings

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

//test af amountofbookingsproperty på boat og member

Console.WriteLine();
Console.WriteLine();

Console.WriteLine(b1.AmountOfBookings);
Console.WriteLine(m1.AmountOfBookings);
Console.WriteLine(b2.AmountOfBookings);

//update boat test

Console.WriteLine();
Console.WriteLine();

Console.WriteLine("gamle båd");
Console.WriteLine(b1);

Console.WriteLine("nye båd");
Console.WriteLine(b2);

//br1.UpdateBoat(b1, new Boat("Nem","blabla","123","123",BoatType.OptimistDinghy,"2323"));
br1.UpdateBoat(b1, new SailBoat("Nem", "blabla", "123", optimist, "2323"));

Console.WriteLine("alle både. ");
br1.PrintAllBoats();

//test af sortering på memberrepo list printes med mest booked

Console.WriteLine();
Console.WriteLine();

mr1.AddMember(m1);

IBooking b4 = new Booking(m1, b1, "syd", 21, 1, 28, 3);
IBooking b5 = new Booking(m1, b3, "syd", 10, 1, 13, 3);
IBooking b6 = new Booking(m1, b3, "syd", 5, 1, 8, 3);
IBooking b7 = new Booking(m3, b1, "syd", 5, 1, 8, 3);


//sorteret liste test

Console.WriteLine();
Console.WriteLine();

List<int> sortedList = mr1.GetBookingAmountsSorted();

foreach (int number in sortedList)
{
    Console.WriteLine(number);
}

// test af find personer med specifikt antal bookings

Console.WriteLine();
Console.WriteLine();

foreach (IMember member in mr1.GetMembersByBookingAmount(4))
{
    Console.WriteLine(member);
}

// test af event og skabelse af event

Console.WriteLine();
Console.WriteLine();
IEvent e1 = new Event("Grillaften", "sommergrill med sponsorerede slagter grillpølser, 50kr entre", "Klubhuset", 5, 3, 23, 3,0); //man kan ikke skrive 25 da det ikke er en gyldig dato tid
Console.WriteLine(e1);

// test af tilføjelse af members til event og udskrivning.
// måske er det ikke smart at event også skal stå for member håndtering?
Console.WriteLine();
Console.WriteLine();

e1.AddMemberToEvent(m1);
e1.AddMemberToEvent(m2);

Console.WriteLine(e1);

// test af kommentar på både

Console.WriteLine();
Console.WriteLine();

b1.AddCommentToLog("hejsa med digsa"); //kommentare bliver logger nuværende tidspunkt hver gang addcommenttolog bliver kaldt
b1.AddCommentToLog("anden besked");     //problemet er at alle metodekaldene bliver kaldt på samme tid fordi det er baseret på hvor hurtigt koden kan blive udført af computeren. 

b1.Printlog();

// test af issue og maintenancelog og add issue

b1.AddIssue("Knækket roar", "roar er knækket og kræver helt ny erstatning");

b1.AddIssue("Mug på styrbor", "Mug er over alt og kræver mugfjerner");
b1.FixIssue("Mug på styrbor");

b1.Printlog();