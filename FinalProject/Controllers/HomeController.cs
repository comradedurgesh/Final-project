using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.Mvc;

namespace FinalProject.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=finalproject;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
         [HttpPost]
        public ActionResult contact(String name, string mobile, string email, string message)
            {
                string command = $"insert into tbl_enquiry values('{name}','{mobile}','{email}','{message}','{DateTime.Now.ToString("yyyy-MM-dd")}')";
                SqlCommand cmd = new SqlCommand(command, con);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();
            return Content("<script>alert('Opening added.');location.href='/admin/addopening'</script>");
                
            }
           
           

        public ActionResult Team()
        {
            return View();    
        }

        public ActionResult Opening()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from  tbl_opening order by id desc",con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.opening = data;
            return View();
        }
        public ActionResult Apply(int? jobid)
        {
            if (jobid.HasValue)
            {
                return View();
            }
            else
            {
                return Content("<script>alert('Please select a job to apply');location.href='/home/opening'</script>");

            }

        }

        [HttpPost]
        public ActionResult Apply(int jobid, string name, long? mobno, string email, string address, string exp, int? salary, string quali, string gender, HttpPostedFileBase resume, HttpPostedFileBase profile)
        {
            string command = $"INSERT INTO [dbo].[tbl_application]([jid],[name],[mobno],[emailid],[address],[qualification],[exp],[salary],[gender],[resume],[picture] ,[regdate],[status],[ishired],[isrejected]) values({jobid},'{name}',{mobno},'{email}','{address}','{quali}','{exp}', {salary},'{gender}', '{resume.FileName}','{profile.FileName}','{DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}',1,0,0)";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            //move the uploaded file im the server folder
            resume.SaveAs(Server.MapPath("/Content/resume/") + resume.FileName);
            profile.SaveAs(Server.MapPath("/Content/profile/") + profile.FileName);
            return Content("<script>alert('Successfully Applied. Please wait for admin Response');location.href='/home/opening'</script>");

        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string userid, string password)
        {
            if (userid.Equals("techpile") && password.Equals("123"))
            {
                Session["admin"] = userid;
                return Content("<script>alert('Welcome Admin');location.href='/admin/dashboard'</script>");
            }
            else
            {
                return Content("<script>alert('Userid or Password is incorrect');location.href='/admin/login'</script>");
            }

        }

        public ActionResult Emplogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Emplogin(string userid, string password)
        {
            SqlDataAdapter adapter = new SqlDataAdapter($"select * from tbl_emplogin where email='{userid}' and password='{password}'",con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            if (data.Rows.Count > 0)
            {
                Session["emp"] = userid;
                return RedirectToAction("dashboard", "employee");
            }
            else
            {
                return Content("<script>alert('Invalid Id or Password');location.href='/home/emplogin'</script>");

            }
                
        }

        public ActionResult Application(string email)
        {
            if (email == null)
            {
                string command = $"select * from tbl_application where emailid='{email}'";
                SqlDataAdapter sda = new SqlDataAdapter(command ,con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                ViewBag.app = dt;
            }
            return View();
        }

        public ActionResult Services()
        {
            return View();
        }

        public ActionResult Enquiry()
        {
            return View();
        }
    }
}