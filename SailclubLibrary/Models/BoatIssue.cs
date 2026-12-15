using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class BoatIssue
    {
        #region Constructor
        public BoatIssue(string name, string issueDescription)
        {
            Name = name;
            IssueDescription = issueDescription;
            IsFixed = false;
        }
        #endregion
        #region Properties
        public string IssueDescription { get; set; }
        public string Name { get; set; }
        public bool IsFixed { get; set; }
        #endregion
        #region Methods
        public override string ToString()
        {
            return $"IssueDescription : {IssueDescription}, IsFixed : {IsFixed}, ";
        }
        #endregion
    }
}
