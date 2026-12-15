using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class BoatNameExist : Exception
    {
        #region Constructor
        public BoatNameExist(string message):base(message) {}
        #endregion
    }
}
