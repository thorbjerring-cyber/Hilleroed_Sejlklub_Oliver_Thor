using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace SailclubLibrary.Models
{
    public class SailBoat : Boat
    {
        #region Constructor
        public SailBoat(string BoatName, string model, string buildYear, BoatType boatType, string sailNumber) : base(BoatName, model, buildYear, boatType)
        {
            SailNumber = sailNumber;            
        }
        #endregion
        #region Properties

        public string SailNumber { get; set; }
        #endregion
        #region Methods
        public override string ToString()
        {
            return base.ToString() + $" Sailnumber: {SailNumber}";
        }
        #endregion
    }
}
