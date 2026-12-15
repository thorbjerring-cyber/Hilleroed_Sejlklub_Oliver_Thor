using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class EventDescriptionExist: Exception
    {
        #region Constructor
        public EventDescriptionExist(string message):base(message) {}
        #endregion
    }
}
