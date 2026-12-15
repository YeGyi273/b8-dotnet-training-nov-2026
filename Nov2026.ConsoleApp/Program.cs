using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
Console.WriteLine("Hello, World!");
SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
sqlConnectionStringBuilder.DataSource = ".";
sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db";
sqlConnectionStringBuilder.UserID = "sa";
sqlConnectionStringBuilder.Password = "sasa@123";
sqlConnectionStringBuilder.IntegratedSecurity = true;

SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
connection.Open();
#region Read
//SqlCommand cmd = new SqlCommand("SELECT * FROM TblStudent", connection);
//SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
//DataTable dt = new DataTable();
//sqlDataAdapter.Fill(dt);
#endregion
string query = "SELECT * FROM TblStudent";
SqlCommand cmd = new SqlCommand(query, connection);
int result=cmd.ExecuteNonQuery();
//string message = "";
//if (result>0)
//{
//    message = "Data inserted successfully";
//}
//else
string message = result > 0 ? "Data inserted successfully" : "Failed to insert data";
Console.WriteLine(message);
connection.Close();

Console.WriteLine("Enter someone");
Console.ReadLine();
//Client (CLI - Console App)=> Server(Db)

//CRUD
//Create
//Read
//Update
//Delete