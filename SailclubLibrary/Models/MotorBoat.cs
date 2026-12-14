using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class MotorBoat : Boat
    {
        #region Constructor
        public MotorBoat(string boatName, string model, string buildYear, BoatType boatType, int horsePower) : base(boatName, model, buildYear, boatType)
        {
            HorsePower = horsePower;
        }
        #endregion
        #region Properties
        public int HorsePower { get; set; }
        #endregion
        #region Methods
        public override string ToString()
        {
            return base.ToString() + $" Horsepower: {HorsePower}";
        }
        #endregion
    }
}
