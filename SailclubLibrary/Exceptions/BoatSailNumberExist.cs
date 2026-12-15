using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class BoatSailNumberExist:Exception
    {
        #region Constructor
        public BoatSailNumberExist(string message):base(message) {}
        #endregion
    }
}
