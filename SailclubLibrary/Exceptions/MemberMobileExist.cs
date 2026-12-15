using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Exceptions
{
    internal class MemberMobileExist : Exception
    {
        #region Constructor
        public MemberMobileExist(string message):base(message) {}
        #endregion
    }
}
