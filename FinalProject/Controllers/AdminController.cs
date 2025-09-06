using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace FinalProject.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=finalproject;Integrated Security=True;");

        // GET: Admin 
        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Addopening()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Addopening(string title, string detail, string type, string city, int? minsalary, int? maxsalary, string gender, string shift, string exp, string education, int? vacancy, DateTime lastdate)
        {
            string command = $"insert into tbl_opening values('{title}','{detail}','{type}','{city}','{minsalary}','{maxsalary}','{gender}','{shift}','{exp}','{education}','{vacancy}','{lastdate.ToString("yyyy-MM-dd")}','{DateTime.Now.ToString("yyyy-MM-dd")}',1)";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return Content("<script>alert('Opening added.');location.href='/admin/addopening'</script>");
        }
        public ActionResult Applicationdetails()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from  tbl_application order by id asc", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.application = data;
            return View();
        }
        public ActionResult Leaveapplication()
        {
            string command = $"select * from tbl_leave order by id desc";
            SqlDataAdapter adapter = new SqlDataAdapter(command, con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.leave = data;
            return View();
        }
        public ActionResult Emplist()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("select * from  tbl_application where ishired=1", con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.employee = data;

            return View();
        }
        public ActionResult Salaryslip(string email,DateTime? fromdate,DateTime? todate)
        {
            // Select all hired employee
            SqlDataAdapter adapter = new SqlDataAdapter("select * from  tbl_application where ishired=1", con);
            DataTable data = new DataTable();
            adapter.Fill(data);
            ViewBag.employee = data;
            if(email!=null && fromdate.HasValue && todate.HasValue)
            {
                string command = $"select * from tbl_attendance where empid='{email}' and adate between '{fromdate.Value.ToString("yyyy-MM-dd")}' and '{todate.Value.ToString("yyyy-MM-dd")}'";
                SqlDataAdapter sda= new SqlDataAdapter(command, con);
                DataTable attend = new DataTable();
                sda.Fill(attend);
                ViewBag.attend= attend;
            }
            return View();
        }

        public ActionResult OpeningList()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from  tbl_opening", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.opening = data;
            return View();
            
        }

        public ActionResult EnquiryList()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select * from  tbl_enquiry", con);
            DataTable data = new DataTable();
            sda.Fill(data);
            ViewBag.opening = data;

            return View();

        }

        public ActionResult hired(string email, int? appid)
        {
            if(email==null)
            {
                return Content("<script>alert('Please select a profile');location.href='/admin/applicationdetails'</script>");

            }
            else
            {
                string command = $"update tbl_application set ishired=1 where id={appid}";
                SqlCommand cmd = new SqlCommand(command, con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                //send email to the user to congratulatiom that u r hired..
                MailMessage mail = new MailMessage("comradecyborg2024@gmail.com",email);
                mail.Subject = "Congrulations From techpile-Hiring Message";
                mail.Body = $"Congrulations!!!! You are hired in our company. Here is your login Id and Password to access employee facility.<br/><br/>Your Login Id is :{email}<br/> Your password is :techpile<br/><br/>Feel free to contact us on : 7991353893 any time if you have any query.";
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com",587);
                smtp.Credentials = new NetworkCredential("comradecyborg2024@gmail.com", "alkl jbxa ibac agbs");
                smtp.EnableSsl = true;

                smtp.Send(mail);

                //save the login id and password of employee into tbl_emplogin
                string sqlcmd = $"insert into tbl_emplogin values ('{email}','techpile',{appid})";
                SqlCommand cmd1 = new SqlCommand(sqlcmd,con);
                con.Open();
                cmd1.ExecuteNonQuery();
                con.Close();
                return RedirectToAction("Applicationdetails");
            }
            
        }

        public ActionResult rejected(int? appid)
        {
            string command = $"update tbl_application set isrejected=1 where id={appid}";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("Applicationdetails");
        }

        public ActionResult acceptleave(int? id)
        {
            string command = $"update tbl_leave set isaccepted=1 where id={id}";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("leaveapplication");
            
        }

        public ActionResult rejectleave(int? id)
        {
            string command = $"update tbl_leave set isaccepted=0 where id={id}";
            SqlCommand cmd = new SqlCommand(command, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("leaveapplication");

        }
        public ActionResult logout()
        {
            Session.RemoveAll();
            return RedirectToAction("login", "home");
        }
    }
}