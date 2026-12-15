using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Models
{
    public class BoatIssue
    {
        public BoatIssue(string name, string issueDescription)
        {
            Name = name;
            IssueDescription = issueDescription;
            IsFixed = false;
        }

        public string IssueDescription { get; set; }
        public string Name { get; set; }
        public bool IsFixed { get; set; }
        public override string ToString()
        {
            return $"IssueDescription : {IssueDescription}, IsFixed : {IsFixed}, ";
        }

    }
}
