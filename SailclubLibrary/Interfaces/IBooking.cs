using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBooking
    {
        #region properties
        IMember Member { get; set; }
        IBoat Boat { get; set; }

        string Destination { get; set; }

        bool Concluded { get; set; }

        DateTime TimeStart { set; get; }
        DateTime TimeEnd { set; get; }

        bool IsActive { get;  }
        bool IsExpired { get;  }
        bool IsUpcoming { get;  }
        bool IsEnded { get;  }

        int BookingId { get; }
        #endregion
    }
}
