using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvcadvanced.Models
{
    public class insertcls
    {
        public int sId { get; set; }
        public string sName { get; set; }
        public List<checkBoxListHelper>MyfavoriteQual { get; set; }
        public string[] selectedQual { get; set; }

        [Required(ErrorMessage ="Enter Name")]
        public string Name { get; set; }
        [Range(18,50,ErrorMessage ="Enter Age")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Enter Address")]
        public string Address  { get; set; }
        [EmailAddress(ErrorMessage ="Enter valid emailid")]
        [Required(ErrorMessage = "Enter emailid")]
        public string Email { get; set; }
        public string Photo { get; set; }
        public string Gender { get; set; }
        public string Qualification { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="password mismatch")]
        public string Cpassword { get; set; }
        public string msg { get; set; }


    }
    public class stclass
    {
        public int sId { get; set; }
        public string sName { get; set; }
    }
    public class checkBoxListHelper
     {
        public string Value { get; set; }
        public string Text { get; set; }
       public bool Ischecked { get; set; }


    }
}