using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.WebSockets;
using static System.Net.Mime.MediaTypeNames;

namespace ProductRegistration
{
    public partial class ProductRegistration : System.Web.UI.Page
    {
        string DBCON = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            show();
            
        }
        public void show()
        {
            SqlConnection con =new SqlConnection(DBCON);
            SqlCommand cmd = new SqlCommand("select * from products;", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();

        }
        public void clear()
        { 
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            TextBox3.Text = string.Empty;
            TextBox5.Text = string.Empty;
            TextBox6.Text = string.Empty;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p_code=TextBox1.Text;
            string p_name=TextBox2.Text;
            string p_description=TextBox3.Text;
            string p_category=DropDownList1.Text;
            decimal p_price=decimal.Parse(TextBox5.Text);


            decimal p_tax = decimal.Parse(TextBox6.Text);
            decimal tax_amount = (p_price * p_tax) / 100;

            SqlConnection con = new SqlConnection(DBCON);
            SqlCommand cmd = new SqlCommand($"insert into products values('{p_code}','{p_name}','{p_description}','{p_category}',{p_price},{tax_amount}); ", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            show();
            clear();

            Label7.Text = "product details saved successfully..!";
        }

        protected void TextBox5_TextChanged(object sender, EventArgs e)
        {
            
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            string p_code = TextBox1.Text;
            string p_name = TextBox2.Text;
            string p_description = TextBox3.Text;
            string p_category = DropDownList1.Text;
            decimal p_price = decimal.Parse(TextBox5.Text);

            decimal p_tax = decimal.Parse(TextBox6.Text);
            decimal tax_amount = (p_price * p_tax) / 100;

            SqlConnection con = new SqlConnection(DBCON);
            SqlCommand cmd = new SqlCommand($"UPDATE products SET productname = '{p_name}',productdescription = '{p_description}',  productcategory = '{p_category}', product_price = {p_price},   product_tax_amount = {tax_amount} WHERE productcode = '{p_code}';", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            show();
            clear();
            Label7.Text = "product details updated successfully..!";
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string p_code = TextBox1.Text;

            SqlConnection con = new SqlConnection(DBCON);
            SqlCommand cmd = new SqlCommand($"DELETE FROM products WHERE productcode = '{p_code}';", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            show();
            clear();
            Label7.Text = "product details deleted successfully..!";
        }
    }
}