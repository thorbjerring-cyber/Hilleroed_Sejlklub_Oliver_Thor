using SailclubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailclubLibrary.Interfaces
{
    public interface IBoat
    {
        #region properties 
        string BoatName { get; set; }
        int Id { get; set; } //set, fordi hvis man opdatere en båd så vil man gerne kunne beholde id
        string Model { get; set; }
        string BuildYear { get; set; }
        int AmountOfBookings { get; set; }

        void AddCommentToLog(string comment);
        void AddIssue(string issueName, string issueDescription);
        void FixIssue(string issueName);
        void Printlog();
        bool isBottomPainted { get; set; }

        string MaintenanceLog { get; }
        #endregion

        #region methods
        string ToString();
        #endregion


    }
}
