using System;
using System.Collections.Generic;
using System.Text;
using SailclubLibrary.Interfaces;

namespace SailclubLibrary.Models
{
    public class Member : IMember
    {
        #region Instance Fields
        private static int counter = 1;
        #endregion

        #region Properties
        public string Name { get; set; }

        public int Id { get; }

        public string Mobile { get; set; }
        public string Mail { get; set; }
        public string City { get; set; }
        public string BoatSpace { get; set; }
        public int AmountOfBookings { get; set; }

        #endregion

        #region Constructor
        public Member(string name, string mobile, string mail, string city, string boatSpace)
        {
            Name = name;
            Mobile = mobile;
            Mail = mail;
            City = city;
            BoatSpace = boatSpace;
            Id = counter++;
            AmountOfBookings = 0;
        }

        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Id: {Id} Amount of bookings {AmountOfBookings} Name: {Name} Mobile: {Mobile} Mail: {Mail} City: {City} Boat Space: {BoatSpace} ";
        }
        #endregion
    }
}
