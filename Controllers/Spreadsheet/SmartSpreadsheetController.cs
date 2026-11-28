using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Syncfusion.EJ2.Spreadsheet;

namespace EJ2MVCSampleBrowser.Controllers.Spreadsheet
{
    public partial class SpreadsheetController : Controller
    {
        public ActionResult SmartSpreadsheet()
        {
            List<object> grossPayData = new List<object>()
            {
                new { EmployeeID = "1001", EmployeeName = "Vin Disel", Date = "04-05-2021", Weekday = "Mon", TimeIn = "8:00 AM", TimeOut = "10:00 PM", HoursWorked = "14", BasicSalary = "420", GrossPayWithOvertime = "510" },
                new { EmployeeID = "1002", EmployeeName = "Steve", Date = "04-06-2021", Weekday = "Tue", TimeIn = "8:00 AM", TimeOut = "6:00 PM", HoursWorked = "10", BasicSalary = "300", GrossPayWithOvertime = "330" },
                new { EmployeeID = "1003", EmployeeName = "Paul Waulker", Date = "04-06-2021", Weekday = "Tue", TimeIn = "11:00 AM", TimeOut = "4:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1004", EmployeeName = "John", Date = "04-08-2021", Weekday = "Thu", TimeIn = "8:00 AM", TimeOut = "4:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1005", EmployeeName = "Sam", Date = "04-09-2021", Weekday = "Fri", TimeIn = "7:00 AM", TimeOut = "6:00 PM", HoursWorked = "11", BasicSalary = "330", GrossPayWithOvertime = "375" },
                new { EmployeeID = "1006", EmployeeName = "Chistoper", Date = "04-12-2021", Weekday = "Mon", TimeIn = "10:00 AM", TimeOut = "6:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1007", EmployeeName = "Adrew", Date = "04-13-2021", Weekday = "Tue", TimeIn = "10:00 AM", TimeOut = "7:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1008", EmployeeName = "John", Date = "04-14-2021", Weekday = "Wed", TimeIn = "8:00 AM", TimeOut = "4:00 PM", HoursWorked = "8", BasicSalary = "240", GrossPayWithOvertime = "240" },
                new { EmployeeID = "1009", EmployeeName = "Bravo", Date = "04-14-2021", Weekday = "Wed", TimeIn = "11:00 AM", TimeOut = "8:00 PM", HoursWorked = "9", BasicSalary = "270", GrossPayWithOvertime = "285" },
                new { EmployeeID = "1010", EmployeeName = "Steve", Date = "04-15-2021", Weekday = "Thu", TimeIn = "9:00 AM", TimeOut = "8:00 PM", HoursWorked = "11", BasicSalary = "330", GrossPayWithOvertime = "376" }
            };

            ViewData["SmartSpreadsheetData"] = grossPayData;
            return View();
        }
        
        public ActionResult SmartSpreadsheetOpen(OpenRequest openRequest)
        {
            return Content(Workbook.Open(openRequest));
        }

        public void SmartSpreadsheetSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                Workbook.Save(saveSettings);
            }
        }
    }
}