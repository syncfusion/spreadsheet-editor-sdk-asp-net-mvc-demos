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
        public ActionResult Image()
        {
            string imageURL = this.GetImgSource();
            ViewData["Base64ImageUrl"] = imageURL;
            return View();
        }

        public ActionResult ImageOpen(OpenRequest openRequest)
        {
            return Content(Workbook.Open(openRequest));
        }

        public void ImageSave(SaveSettings saveSettings)
        {
            if (saveSettings != null && saveSettings.JSONData != null)
            {
                Workbook.Save(saveSettings);
            }
        }

        public string GetImgSource()
        {
            string allText = System.IO.File.ReadAllText(Server.MapPath("~/Scripts/ImageSample.txt"));
            return allText;
        }
    }
}