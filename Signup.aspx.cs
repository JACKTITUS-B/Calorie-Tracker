using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CalorieTracker
{
    public partial class Sign_up : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox2.Text!=TextBox3.Text) {

                Response.Write("password and confirm password does not  match");


            }
            else {

                try
                {
                    string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";

                    SqlConnection conn = new SqlConnection(str);
                    conn.Open();

                    string query = "INSERT INTO Login values ('"+TextBox1.Text+"','"+TextBox2.Text+"')";
                    SqlCommand command = new SqlCommand(query, conn);

                    command.ExecuteNonQuery();
                    Response.Write("User registered successfully");
                    conn.Close();
                    Response.Redirect("Login.aspx");


                }
                catch(Exception f) {
                    Response.Write("User Name Already Exist");
                
                
                }
                }
        }
    }
}