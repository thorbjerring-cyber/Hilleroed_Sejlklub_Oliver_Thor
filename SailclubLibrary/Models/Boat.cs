using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class Boat: IBoat
    {
        private static int counter = 1;

        #region constructor
        public Boat(string name, string model, string buildYear, string sailNumber, BoatType boatType, string size) 
        { //poul sagde at det kunne være en god ide at have 2 der arver fra båd, en motorboat og en sailboat. (da det kun er sailboats der har sailnumber blandt andet)
            Id = counter++;
            Name = name;
            Model = model;
            BuildYear = buildYear;
            SailNumber = sailNumber;
            TheBoatType = boatType;
            Size = size;
            
        }
        #endregion

        #region properties

        public string Name { get ; set ; }
        public int Id { get; set; }
        public string Model { get; set ; }
        public string BuildYear { get; set; }
        public string SailNumber { get; set; }
        public BoatType TheBoatType { get; set; }
        public string Size { get; set; }
        public int AmountOfBookings { get ; set ; }
        #endregion

        #region methods
        public override string ToString()
        {
            return $"Id: {Id} Name: {Name} Model: {Model} Build year: {BuildYear} Sail number: {SailNumber} Boat type: {TheBoatType} Size: {Size}";
        }
        #endregion
    }
}
