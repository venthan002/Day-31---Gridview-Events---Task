using System;
using System.Data.SqlClient;

namespace StudentWebFormsCRUD
{
    public partial class Student : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // INSERT
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"INSERT INTO Students
                                (Id, FirstName, LastName, Age)
                                VALUES
                                (@Id, @FirstName, @LastName, @Age)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id",
                    Convert.ToInt32(txtId.Text));

                cmd.Parameters.AddWithValue("@FirstName",
                    txtFirstName.Text);

                cmd.Parameters.AddWithValue("@LastName",
                    txtLastName.Text);

                cmd.Parameters.AddWithValue("@Age",
                    Convert.ToInt32(txtAge.Text));

                con.Open();

                cmd.ExecuteNonQuery();

                lblMessage.Text = "Student inserted successfully.";
            }
        }


        // UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"UPDATE Students
                                SET FirstName=@FirstName,
                                    LastName=@LastName,
                                    Age=@Age
                                WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id",
                    Convert.ToInt32(txtId.Text));

                cmd.Parameters.AddWithValue("@FirstName",
                    txtFirstName.Text);

                cmd.Parameters.AddWithValue("@LastName",
                    txtLastName.Text);

                cmd.Parameters.AddWithValue("@Age",
                    Convert.ToInt32(txtAge.Text));

                con.Open();

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                    lblMessage.Text = "Student updated successfully.";
                else
                    lblMessage.Text = "Student not found.";
            }
        }


        // DELETE
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query =
                    "DELETE FROM Students WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id",
                    Convert.ToInt32(txtId.Text));

                con.Open();

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                    lblMessage.Text = "Student deleted successfully.";
                else
                    lblMessage.Text = "Student not found.";
            }
        }


        // FIND USING DATAREADER
        protected void btnFind_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query =
                    "SELECT * FROM Students WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id",
                    Convert.ToInt32(txtId.Text));

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFirstName.Text =
                        reader["FirstName"].ToString();

                    txtLastName.Text =
                        reader["LastName"].ToString();

                    txtAge.Text =
                        reader["Age"].ToString();

                    lblMessage.Text =
                        "Student found successfully.";
                }
                else
                {
                    lblMessage.Text =
                        "Student not found.";
                }

                reader.Close();
            }
        }
    }
}
