using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CalorieTracker
{
    public partial class Progress : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }

        protected void Calendar2_SelectionChanged(object sender, EventArgs e)
        {

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";

            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            //string Foodname = TextBox1.Text.ToString();
            // string Weight = TextBox2.Text;


            string selecteddate1 = Calendar1.SelectedDate.ToString("MM/dd/yyyy");
            string selecteddate2 = Calendar2.SelectedDate.ToString("MM/dd/yyyy");
            int value1=0, value2=0, value3=0;

            
            SqlCommand cmd = new SqlCommand("SELECT sum(Calorie) FROM Food INNER JOIN Macros ON Food.FoodName = Macros.Foodname where Food.DateofIntake='"+selecteddate1+"'", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                Label8.Text="Total Calorie Intake On " +selecteddate1+ ": "+dr[0].ToString();
                 value1 = int.Parse(dr[0].ToString());
            }
            dr.Close();

            SqlCommand cmd2 = new SqlCommand("SELECT sum(Calorie) FROM Food INNER JOIN Macros ON Food.FoodName = Macros.Foodname where Food.DateofIntake='"+selecteddate2+"'", conn);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            if ( dr2.Read())
            {
                Label9.Text="Total Calorie Intake On " +selecteddate2+ ": "+dr2[0].ToString();
                value2=int.Parse(dr2[0].ToString());          }
            value3 = value2-value1;
            Label10.Text="Your Progress:" +value3.ToString();

            dr2.Close();
            conn.Close();

      
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";

            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            //string Foodname = TextBox1.Text.ToString();
            // string Weight = TextBox2.Text;


            string selecteddate1 = Calendar1.SelectedDate.ToString("MM/dd/yyyy");
            string selecteddate2 = Calendar2.SelectedDate.ToString("MM/dd/yyyy");
           ;


            SqlCommand cmd = new SqlCommand("SELECT count(DateofIntake),sum(Calorie) FROM Food INNER JOIN Macros ON Food.FoodName = Macros.Foodname where Food.DateofIntake between'"+selecteddate1+"'and'"+selecteddate2+"'", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
              
                Label5.Text="Total Calorie: "+dr[1].ToString();
                
                String s1=dr[0].ToString();
                int avg = int.Parse(dr[1].ToString())/(int.Parse(s1));
                Label12.Text="Average Calorie Intake: "+avg.ToString();

            }
            dr.Close();
            conn.Close();


        }
    }
}