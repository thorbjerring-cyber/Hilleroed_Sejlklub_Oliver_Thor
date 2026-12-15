using SailclubLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace SailclubLibrary.Models
{
    public class Boat: IBoat
    {
        #region Instance Fields
        private static int counter = 1;
        private List<BoatIssue> _issueList;
        #endregion
        #region Constructor
        public Boat(string boatName, string model, string buildYear, BoatType boatType)
        { 
            Id = counter++;
            BoatName = boatName;
            Model = model;
            BuildYear = buildYear;
            TheBoatType = boatType;
            CommentLog = "";
            isBottomPainted = true;
            _issueList = new List<BoatIssue>();
        }
        #endregion
        #region Properties
        public string BoatName { get; set; }
        public int Id { get; set; }
        public BoatType TheBoatType { get; set; }
        public string Model { get; set ; }
        public string BuildYear { get; set; }
        public int AmountOfBookings { get ; set ; }
        public string Name { get { return TheBoatType.Name; } }
        public double Length { get { return TheBoatType.Length; } }
        public double Width { get { return TheBoatType.Width; } }
        public double SHeight { get { return TheBoatType.Height; } }
        public double Weigth { get { return TheBoatType.Weight; } }

        public string MaintenanceLog
        {
            get { return CommentLog + IssueLog; }
        }
        
   

        public string CommentLog { get; set; }
        public string IssueLog
        {
            get { return getAllIssueString(); }
        }
        public bool isBottomPainted { get; set; }



        #endregion
        #region Methods

        public void AddIssue(string issueName, string issueDescription)
        {
            _issueList.Add(new BoatIssue(issueName, issueDescription));
  
        }

        private string getAllIssueString()
        {
            string toBeReturned = "";
            foreach (BoatIssue issue in _issueList)
            {
                toBeReturned = toBeReturned + $"\nIssue Name : {issue.Name} Fixed : {issue.IsFixed}, Description : {issue.IssueDescription}";
            }
            return toBeReturned;
        }
        public void FixIssue(string issueName)
        {
            foreach (BoatIssue issue in _issueList)
            {
                if (issue.Name.ToLower() == issueName.ToLower())
                {
                    issue.IsFixed = true;
                }
            }
        }
        public override string ToString()
        {
            return $"Id: {Id} Boat name: {BoatName} Model: {Model} Build year: {BuildYear} Boat type: {TheBoatType} Maintenance log : {MaintenanceLog}, ";
        }

        public void AddCommentToLog(string comment) 
        {
            CommentLog = CommentLog + $"\n{DateTime.Now} : {comment}";
        }

        public void Printlog()
        {
            Console.WriteLine(MaintenanceLog);
        }
        #endregion
    }
}
