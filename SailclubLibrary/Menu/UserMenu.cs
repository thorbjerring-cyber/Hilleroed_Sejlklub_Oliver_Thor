using SailclubLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Interfaces;
using SailclubLibrary.Models;
using System.Threading.Channels;
using System.IO.MemoryMappedFiles;
using System.Net.WebSockets;


namespace SailclubLibrary.Menu
{
    public class UserMenu
    {
        private static string mainMenuChoices = "\t1.Vis medlemmer og både\n\t2.Tilføj medlem\n\t3.Tilføj båd\n\t4. e\n\t5.Create order\n\tQ.Afslut\n\n\tIndtast valg:";

        private IBoatRepository _boatRepository = new BoatRepository();
        private IMemberRepository _memberRepository = new MemberRepository();

        private BoatCatalog _boatCatalog = new BoatCatalog();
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
                        _boatRepository.AddBoat(boat);
                        Console.ReadLine();
                        break;
                    case "4":
                        string bmMobile = Console.ReadLine();

                        //IBooking booking = new Booking(_memberRepository.GetMemberByMobile(bmMobile), )

                        break;
                    case "5":

                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..5 eller q for afslut");
                        break;

                }
                theChoice = ReadChoice(mainMenuChoices);

            }

        }



    }

}
