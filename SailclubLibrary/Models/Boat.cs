using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class Boat: IBoat
    {
        private static int counter = 1;
        public Boat(string name, string model, string buildYear, string sailNumber, BoatType boatType, string size)
        {
            Id = counter++;
            Name = name;
            Model = model;
            BuildYear = buildYear;
            SailNumber = sailNumber;
            TheBoatType = boatType;
            Size = size;
            
        }

        public string Name { get ; set ; }
        public int Id { get; }
        public string Model { get; set ; }
        public string BuildYear { get; set; }
        public string SailNumber { get; set; }
        public BoatType TheBoatType { get; set; }
        public string Size { get; set; }       
        public override string ToString()
        {
            return $"Id: {Id} Name: {Name} Model: {Model} Build year: {BuildYear} Sail number: {SailNumber} Boat type: {TheBoatType} Size: {Size}";
        }
    }
}
