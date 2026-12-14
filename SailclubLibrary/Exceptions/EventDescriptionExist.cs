using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class EventDescriptionExist: Exception
    {
        public EventDescriptionExist(string message):base(message)
        {         
        }
    }
}
