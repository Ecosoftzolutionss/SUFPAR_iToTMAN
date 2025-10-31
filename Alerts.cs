using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IERP
{
    public class Alerts
    {
        public const string InvalidLogin = "Invalid username or password.";
        public const string AccessDenied = "You do not have permission to access this resource.";
        public const string NotFound = "The requested item was not found.";
        public const string SystemError = "An unexpected error has occurred. Please try again later.";
        public const string Upload = "Please Upload Excel File";
        public const string Saved = "Data Saved Successfully";        
        public const string Updated = "Data Updated Successfully";
        public const string deleted = "Data Deleted Successfully";
        public const string SaveExists = "Data already exists";
        public const string Notfound = "No Record Found";
        public const string Duplicatepart= "This part is already Added";
    }
}