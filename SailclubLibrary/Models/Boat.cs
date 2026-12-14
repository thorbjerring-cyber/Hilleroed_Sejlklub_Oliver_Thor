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
        public Boat(string boatName, string model, string buildYear, BoatType boatType)
        { //poul sagde at det kunne være en god ide at have 2 der arver fra båd, en motorboat og en sailboat. (da det kun er sailboats der har sailnumber blandt andet)
            Id = counter++;
            BoatName = boatName;
            Model = model;
            BuildYear = buildYear;
            TheBoatType = boatType;
            
        }
        #endregion

        #region properties
        public string BoatName { get; set; }
        public int Id { get; set; }
        public BoatType TheBoatType { get; set; }
        public string Model { get; set ; }
        public string BuildYear { get; set; }
        public int AmountOfBookings { get ; set ; }
        public string Name { get { return TheBoatType.Name; } }
        public string Size { get { return TheBoatType.Size; } }
        #endregion

        #region methods
        public override string ToString()
        {
            return $"Id: {Id} Boat name: {BoatName} Model: {Model} Build year: {BuildYear} Boat type: {TheBoatType}";
        }
        #endregion
    }
}
