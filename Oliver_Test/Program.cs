using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;

Console.WriteLine("Hello, World!");


//skabelse, members

IMember m1 = new Member("Thor", "223232", "Adjerne@gmail.com", "Roskilde", "A12");
IMember m2 = new Member("Anders", "21233", "Bjarni@outlook.com", "Hellerup","E23");
IMember m3 = new Member("Signe", "36101939", "Signuup@gmail.com", "Roskilde", "E12");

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

