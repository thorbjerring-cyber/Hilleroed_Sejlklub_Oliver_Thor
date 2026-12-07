using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    internal class MemberMobileExist : Exception
    {
        public MemberMobileExist(string message):base(message)
        {
            
        }
    }
}
