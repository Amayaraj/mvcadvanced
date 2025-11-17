using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using mvcadvanced.Models;

namespace mvcadvanced.Controllers
{
    public class DBInsertController : Controller
    {
        MVCAprlEntities obj = new MVCAprlEntities();
        // GET: DBInsert
        public ActionResult Insert_Pageload()
        {
            List<stclass> stlist = new List<stclass>
      {
             new stclass{sId=1,sName="Kerala"},
             new stclass{sId=2,sName="Karnataka"},
             new stclass{sId=3,sName="Tamilnadu"}

     };

            ViewBag.selstates = new SelectList(stlist, "sId", "sName");
            //checkboxlist
            insertcls user = new insertcls();
            user.MyfavoriteQual = getQualificationData();
            return View(user);
        }
        public List<checkBoxListHelper> getQualificationData()
        {
            List<checkBoxListHelper> sts = new List<checkBoxListHelper>()
        {
            new checkBoxListHelper{Value="SSLC",Text="SSLC",Ischecked=true},
            new checkBoxListHelper{Value="PLUS TWO",Text="PLUS TWO",Ischecked=false},
            new checkBoxListHelper {Value="BCA",Text="BCA" ,Ischecked=false},
            new checkBoxListHelper {Value ="MCA",Text="MCA",Ischecked=false},
            new checkBoxListHelper {Value="BTECH",Text="BTECH",Ischecked= false}
        };
            return sts;


         }
        public ActionResult Insert_Click(insertcls clsobj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS/");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("\\PHS", fname);
                    clsobj.Photo = fullpath; //set
                }
                List<stclass> stlist = new List<stclass> { 
             new stclass { sId = 1, sName = "Kerala" },
             new stclass { sId = 2, sName = "Karnataka" },
             new stclass { sId = 3, sName = "Tamilnadu" }
          };
            ViewBag.selstates = new SelectList(stlist, "sId", "sName");
            int selectedId = Convert.ToInt32(form["ddlstates"]); //1
            stclass selectedItem = stlist.FirstOrDefault(c => c.sId == selectedId);
            clsobj.sId = selectedItem.sId; //set
            clsobj.sName = selectedItem.sName; //set
                var quid = string.Join(",",clsobj.selectedQual);
                clsobj.Qualification = quid;//set
                clsobj.MyfavoriteQual = getQualificationData();//get

                obj.sp_insert(clsobj.Name, clsobj.Age, clsobj.Address, clsobj.Email, clsobj.Photo, clsobj.Gender, clsobj.sName, clsobj.Qualification, clsobj.Username, clsobj.Password);
                clsobj.msg = "successfully inserted";
                return View("Insert_Pageload", clsobj);


            }
            else
            {
                List<stclass> stlist = new List<stclass> { 
                    new stclass { sId = 1, sName = "Kerala" },
             new stclass { sId = 2, sName = "Karnataka" },
             new stclass { sId = 3, sName = "Tamilnadu" }
                };
                ViewBag.selstates = new SelectList(stlist, "sId", "sName");
               
              
                clsobj.MyfavoriteQual = getQualificationData();
                return View("Insert_Pageload", clsobj);

            }
        }
        

    }
} 