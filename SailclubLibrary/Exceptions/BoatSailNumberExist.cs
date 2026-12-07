using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    public class BoatSailNumberExist:Exception
    {
        public BoatSailNumberExist(string message):base(message)
        {
            
        }
    }
}
