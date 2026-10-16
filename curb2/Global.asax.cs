using System;
using System.Web;
using Curb.Models;

namespace Curb
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Application state: initialize counters
            Application["TotalVisitors"] = 0;
            // Pre-populate spaces count from mock data
            Application["SpacesCount"] = MockData.GetListedSpaces().Count;
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Application state: increment visitor count when a new session starts
            if (Application["TotalVisitors"] == null) Application["TotalVisitors"] = 0;
            Application.Lock();
            Application["TotalVisitors"] = (int)Application["TotalVisitors"] + 1;
            Application.UnLock();
        }
    }
}
