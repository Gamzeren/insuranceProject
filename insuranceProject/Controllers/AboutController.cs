using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;

namespace insuranceProject.Controllers
{
    public class AboutController : Controller
    {
        SigortaProjectDbEntities db = new SigortaProjectDbEntities();
        // GET: About
        public ActionResult Index()
        {
            var aboutList=db.TblAbout.ToList();
            return View(aboutList);
        }
    }
}