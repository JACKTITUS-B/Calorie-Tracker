using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using System.Runtime.Remoting.Contexts;

namespace CalorieTracker
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           // Button1.Location = new System.Drawing.Point(20, 500);

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("forgotpass.aspx");
        
        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {

            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";


            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            string dummyun = Login1.UserName.ToString();
            string dummypw = Login1.Password.ToString();
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Login WHERE Uid ='"+dummyun+"' and Password ='"+dummypw+"'", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows) {

                Session["username="]=Login1.UserName.ToString();
              //  Session["pseeword="]=Login1.Password.ToString();
                Response.Redirect("caldetails.aspx");
                Session.RemoveAll();
            }
    }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }

        protected void Button2_Click1(object sender, EventArgs e)
        {
            Response.Redirect("Signup.aspx");

        }
    }
    }
