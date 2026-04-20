using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Reflection;
using System.Data.Common;
using System.Data;
using System.Globalization;
using System.Drawing;

namespace CalorieTracker
{
    public partial class caldetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string user=Session["username="].ToString();
            Response.Write(user);

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";


            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            string Foodname = TextBox1.Text.ToString();
            int Weight = Convert.ToInt32(TextBox2.Text);
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Macros WHERE Foodname ='"+Foodname+"' and Weight="+Weight+"", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            dr.Read();
            Label15.Text=dr["Calorie"].ToString();
            Label6.Text=dr["Protein"].ToString();
            Label8.Text=dr["Fat"].ToString();
            Label10.Text=dr["Fibre"].ToString();
            Label4.Text=dr["carb"].ToString();


            int value1 = int.Parse(Label15.Text);
            int value2 = int.Parse(Label6.Text);
            int value3 = int.Parse(Label8.Text);
            int value4 = int.Parse(Label10.Text);
            int value5 = int.Parse(Label4.Text);


            // Clear existing series
            Chart1.Series["Series1"].Points.Clear();

            // Add data points to the chart
            //Chart1.Series["Series1"].Points.AddXY("Calories", value1);
            Chart1.Series["Series1"].Points.AddXY("Protein", value2);
            Chart1.Series["Series1"].Points.AddXY("Fat", value3);
            Chart1.Series["Series1"].Points.AddXY("Fibre", value4);
            Chart1.Series["Series1"].Points.AddXY("Carb", value5);


        }




        protected void Button2_Click(object sender, EventArgs e)
        {
            string Uid = Session["username="].ToString();
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";

            string Foodname  = TextBox1.Text;
            int Weight = Convert.ToInt32(TextBox2.Text);
            DateTime cd = DateTime.Today;
            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            string query = "INSERT INTO Food (Foodname,Weight,DateofIntake ,Uid) VALUES (@Foodname, @Weight,@eventdate,@Uid)";
            SqlCommand command = new SqlCommand(query, conn);

            // Add parameters to prevent SQL injection
           command.Parameters.AddWithValue("@Foodname", Foodname);
          command.Parameters.AddWithValue("@Weight", Weight);
           command.Parameters.AddWithValue("@eventdate", cd);
            command.Parameters.AddWithValue("@Uid", Uid);
            command.ExecuteNonQuery();

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string Uid = Session["username="].ToString();
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CalorieTracker;Integrated Security=True;";

            SqlConnection conn = new SqlConnection(str);
            conn.Open();
            //string Foodname = TextBox1.Text.ToString();
           // string Weight = TextBox2.Text;


            string selecteddate = Calendar1.SelectedDate.ToString("MM/dd/yyyy");
            
           SqlCommand cmd = new SqlCommand("SELECT sum(Calorie),sum(Protein),sum(Fat) ,sum(Fibre),sum(carb) FROM Food INNER JOIN Macros ON Food.FoodName = Macros.Foodname and Food.Weight=Macros.Weight where Food.DateofIntake='"+selecteddate+"'and Food.Uid='"+Uid+"';", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            dr.Read();
            Label15.Text=dr[0].ToString();
            Label6.Text=dr[1].ToString();
            Label8.Text=dr[2].ToString();
            Label10.Text=dr[3].ToString();
            Label4.Text=dr[4].ToString();


            int value1 = int.Parse(Label15.Text);
            int value2 = int.Parse(Label6.Text);
            int value3 = int.Parse(Label8.Text);
            int value4 = int.Parse(Label10.Text);
            int value5 = int.Parse(Label4.Text);


            // Clear existing series
            Chart1.Series["Series1"].Points.Clear();

            // Add data points to the chart
           // Chart1.Series["Series1"].Points.AddXY("Calories", value1);
            Chart1.Series["Series1"].Points.AddXY("Protein", value2);
            Chart1.Series["Series1"].Points.AddXY("Fat", value3);
            Chart1.Series["Series1"].Points.AddXY("Fibre", value4);
            Chart1.Series["Series1"].Points.AddXY("Carb", value5);
            dr.Close();
            SqlCommand cmd1= new SqlCommand("SELECT Food.Foodname,Food.Weight,Calorie,Protein,Fat,Fibre,carb FROM Food INNER JOIN Macros ON Food.Foodname = Macros.Foodname and Food.Weight=Macros.Weight where Food.DateofIntake='"+selecteddate+"' and Food.Uid='"+Uid+"';", conn);
            SqlDataAdapter sda = new SqlDataAdapter(cmd1);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            GridView2.DataSource = dt;

            GridView2.DataBind();
           

            conn.Close();
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {

        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("Progress.aspx");
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Response.Redirect("Login.aspx");
        }
    }
}