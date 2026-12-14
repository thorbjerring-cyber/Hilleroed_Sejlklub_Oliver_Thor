using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class BoatNameExist : Exception
    {
        public BoatNameExist(string message):base(message)
        {
            
        }
    }
}
