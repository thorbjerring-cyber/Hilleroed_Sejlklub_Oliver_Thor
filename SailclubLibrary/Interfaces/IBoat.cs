using SailclubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBoat
    {
        #region properties 
        string Name { get; set; }
        int Id { get; set; } //set, fordi hvis man opdatere en båd så vil man gerne kunne beholde id
        string Model { get; set; }
        string BuildYear { get; set; }
        string SailNumber { get; set; }
        BoatType TheBoatType { get; set; }
        string Size { get; set; }
        int AmountOfBookings { get; set; }
        #endregion

        #region methods
        string ToString();
        #endregion


    }
}
