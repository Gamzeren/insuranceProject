using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;

namespace insuranceProject.Controllers
{
    public class FeaturesController : Controller
    {
        SigortaProjectDbEntities db =new SigortaProjectDbEntities();
        public ActionResult Index()
        {
            var values=db.TblFeature.ToList();
            return View(values);
        }

        public ActionResult DeleteFeature(int id)
        {
            var value = db.TblFeature.FirstOrDefault(x => x.FeatureId == id);
            db.TblFeature.Remove(value);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult UpdateFeature(int id)
        {
            var value = db.TblFeature.FirstOrDefault(x => x.FeatureId == id);
            return View(value);
        }
        [HttpPost]
        public ActionResult UpdateFeature(TblFeature tblFeature)
        {
            var value = db.TblFeature.FirstOrDefault(x => x.FeatureId == tblFeature.FeatureId);
            value.FeatureTitle = tblFeature.FeatureTitle;
            value.FeatureDescription = tblFeature.FeatureDescription;
            value.FeatureIcon = tblFeature.FeatureIcon;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult CreateFeature()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateFeature(TblFeature tblFeature)
        {
            db.TblFeature.Add(tblFeature);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}