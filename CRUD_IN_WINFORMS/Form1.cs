using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace CRUD_IN_WINFORMS
{
	public partial class Form1 : Form
	{
		public static string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
		void ResetControls()
		{
			textBox1.Clear();
			textBox2.Clear();
			comboBox1.SelectedItem = null;
			numericUpDown1.Value = 0;
			comboBox2.SelectedItem = null;
			textBox3.Clear();
			textBox1.Focus();
		}

		public Form1()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "insert into employee values(@id,@name,@gender,@age,@designation,@salary)";
			SqlCommand cmd = new SqlCommand(query, con);

			cmd.Parameters.AddWithValue("@id",textBox1.Text);
			cmd.Parameters.AddWithValue("@name",textBox2.Text);
			cmd.Parameters.AddWithValue("@gender",comboBox1.SelectedItem);
			cmd.Parameters.AddWithValue("@age", numericUpDown1.Value);
			cmd.Parameters.AddWithValue("@designation", comboBox2.SelectedItem);
			cmd.Parameters.AddWithValue("@salary", textBox3.Text);

			con.Open();
			int a = cmd.ExecuteNonQuery();

			if(a > 0)
			{
				MessageBox.Show("Data Inserted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else { MessageBox.Show("Insertion Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information); }
			con.Close();
			ResetControls();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "select * from employee";

			SqlDataAdapter adapter = new SqlDataAdapter(query,con);
			DataTable dataTable = new DataTable();

			adapter.Fill(dataTable);
			dataGridView1.DataSource = dataTable;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "update employee set ID = @id, NAME=@name, GENDER= @gender, AGE=@age, DESIGNATION = @designation, SALARY=@salary where ID = @id";
			SqlCommand cmd = new SqlCommand(query, con);

			cmd.Parameters.AddWithValue("@id", textBox1.Text);
			cmd.Parameters.AddWithValue("@name", textBox2.Text);
			cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem);
			cmd.Parameters.AddWithValue("@age", numericUpDown1.Value);
			cmd.Parameters.AddWithValue("@designation", comboBox2.SelectedItem);
			cmd.Parameters.AddWithValue("@salary", textBox3.Text);

			con.Open();
			int a = cmd.ExecuteNonQuery();

			if (a > 0)
			{
				MessageBox.Show("Data Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else { MessageBox.Show("Updation Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information); }
			con.Close();
			ResetControls();
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
			textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
			comboBox1.SelectedItem = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
			numericUpDown1.Value = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells[3].Value);
			comboBox2.SelectedItem = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
			textBox3.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();

		}

		private void button3_Click(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "delete from employee where ID =@id";

			SqlCommand cmd = new SqlCommand(query, con);
			cmd.Parameters.AddWithValue("@id",textBox1.Text);

			con.Open();
			int a = cmd.ExecuteNonQuery();

			if (a > 0)
			{
				MessageBox.Show("Data Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else { MessageBox.Show("Deletion Failed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information); }
			con.Close();
			ResetControls();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			ResetControls();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "select * from employee where name like @name + '%'";

			SqlDataAdapter sda = new SqlDataAdapter(query, con);
			sda.SelectCommand.Parameters.AddWithValue("@name", textBox4.Text.Trim());
			DataTable dt = new DataTable();

			sda.Fill(dt);
			if(dt.Rows.Count > 0)
			{
				dataGridView1.DataSource = dt;
			}
			else
			{
				MessageBox.Show("Record Not Found...!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
				dataGridView1.DataSource = null;
			}
		}

		private void textBox4_TextChanged(object sender, EventArgs e)
		{
			SqlConnection con = new SqlConnection(cs);
			string query = "select * from employee where name like @name + '%'";

			SqlDataAdapter sda = new SqlDataAdapter(query, con);
			sda.SelectCommand.Parameters.AddWithValue("@name", textBox4.Text.Trim());
			DataTable dt = new DataTable();

			sda.Fill(dt);
			if (dt.Rows.Count > 0)
			{
				dataGridView1.DataSource = dt;
			}
			else
			{
				MessageBox.Show("Record Not Found...!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
				dataGridView1.DataSource = null;
			}
		}
	}
}
