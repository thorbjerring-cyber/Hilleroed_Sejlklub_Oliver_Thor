using SailclubLibrary.Data;
using SailclubLibrary.Exceptions;
using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using SailclubLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu;

    public class UserMenu
    {
        #region instance fields
        private static string mainMenuChoices = "\t1.Show members, boats and bookings\n\t2.Add member\n\t3.Add boat\n\t4.Create Booking\n\t5.Show boatcatalogue\tQ.Afslut\n\n\tChoose:";

        private IBoatRepository _boatRepository = new BoatRepository(ObjectData.BoatData());
        private IMemberRepository _memberRepository = new MemberRepository(ObjectData.MemberData());
        private IBookingRepository _bookingRepository = new BookingRepository();
        private BoatCatalog _boatCatalogue = new BoatCatalog();

        private BoatCatalog _boatCatalog = new BoatCatalog();
    #endregion
        #region methods
    private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }

        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        Console.WriteLine("Members");
                        _memberRepository.PrintAllMembers();
                        Console.WriteLine();
                        Console.WriteLine();
                        Console.WriteLine("Boats");
                        _boatRepository.PrintAllBoats();
                        Console.WriteLine();
                        Console.WriteLine();
                        Console.WriteLine("Bookings");
                        _bookingRepository.PrintAll();
                        Console.ReadLine();

                        break;
                    case "2":
                        Console.WriteLine("Type name");
                        String mName = Console.ReadLine();
                        Console.WriteLine("Type mobile");
                        string mMobile = Console.ReadLine();
                        Console.WriteLine("Type mail");
                        string mMail = Console.ReadLine();
                        Console.WriteLine("Type city");
                        string mCity = Console.ReadLine();
                        Console.WriteLine("Type boatspace");
                        string mBoatSpace = Console.ReadLine();

                        IMember member = new Member(mName, mMobile, mMail, mCity, mBoatSpace);
                        Console.WriteLine();
                        Console.WriteLine(member);
                        _memberRepository.AddMember(member);
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Type name");
                        string bBoatName = Console.ReadLine();
                        Console.WriteLine("Type mobel");
                        string bModel = Console.ReadLine();
                        Console.WriteLine("Type buildyear");
                        string bBuildYear = Console.ReadLine();
                        Console.WriteLine("Type boat type");
                        string bBoatType = Console.ReadLine().ToLower();
                        
                        IBoat boat = new Boat(bBoatName, bModel, bBuildYear, _boatCatalog.GetBoatType(bBoatType));
                        Console.WriteLine();
                        Console.WriteLine(boat);
                    try
                    {
                        _boatRepository.AddBoat(boat);
                    }
                        catch (BoatNameExist e)
                    {
                        Console.WriteLine(e.Message);
                    }
                        Console.ReadLine();
                        break;
                    case "4": // går ud fra at bruger altid skriver tal
                        Console.WriteLine("Type member mobile");
                        string bmMobile = Console.ReadLine();
                        Console.WriteLine("Type boat name");
                        string bName = Console.ReadLine();
                        Console.WriteLine("Type destination");
                        string bDestination = Console.ReadLine();
                        Console.WriteLine("Type start date");
                        int bStartDay = Int32.Parse(Console.ReadLine());
                        Console.WriteLine("Type start end date");
                        int bEndDay = Int32.Parse(Console.ReadLine());
                        Console.WriteLine("Type start hour");
                        int bStartHour = Int32.Parse(Console.ReadLine());
                        Console.WriteLine("Type end hour");
                        int bEndHour = Int32.Parse(Console.ReadLine());


                        IBooking booking = new Booking(_memberRepository.GetMemberByMobile(bmMobile), _boatRepository.GetBoatByBoatName(bName), "syd", bStartDay, bStartHour, bEndDay, bEndHour);
                        Console.WriteLine();
                        Console.WriteLine(booking);
                        _bookingRepository.AddBooking(booking);
                        Console.ReadLine();


                        break;
                    case "5":
                        foreach (BoatType boatType in _boatCatalogue.GetAllBoatTypes())
                        {
                            Console.WriteLine(boatType.Name);
                            Console.WriteLine(boatType.Length);
                            Console.WriteLine(boatType.Width);
                            Console.WriteLine(boatType.Height);
                            Console.WriteLine(boatType.Weight);
                            Console.WriteLine();
                        }
                        Console.ReadLine();

                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..5 eller q for afslut");
                        break;

                }
                theChoice = ReadChoice(mainMenuChoices);

            }

        }

    #endregion

}

