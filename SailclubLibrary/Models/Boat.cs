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
        { 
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
        public double Length { get { return TheBoatType.Length; } }
        public double Width { get { return TheBoatType.Width; } }
        public double SHeight { get { return TheBoatType.Height; } }
        public double Weigth { get { return TheBoatType.Weight; } }
        #endregion

        #region methods
        public override string ToString()
        {
            return $"Id: {Id} Boat name: {BoatName} Model: {Model} Build year: {BuildYear} Boat type: {TheBoatType}";
        }
        #endregion
    }
}
