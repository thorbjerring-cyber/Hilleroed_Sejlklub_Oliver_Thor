using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IMember
    {
        #region properties
        string Name { get; set; }
        int Id { get; }
        string Mobile { get; set; }

        string Mail { get; set; }
        string City { get; set; }

        string BoatSpace { get; set; }
        int AmountOfBookings { get; set; }

        #endregion

        #region methods
        string ToString();
        #endregion
    }
}
