using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GueDotNetTrainingBatch2
{
    public  class service
    {
       
            SqlConnectionStringBuilder sql = new SqlConnectionStringBuilder()
            {
                DataSource = ".",
                InitialCatalog = "HsuDotnettrainingpersonalbatch0",
                UserID = "sa",
                Password = "sasa@123",
                TrustServerCertificate = true
            };

            public void Create()
            {
                SqlConnection con = new SqlConnection(sql.ConnectionString);
                con.Open();
                string queryInsert = @"  
            
                    
INSERT INTO [dbo].[guegue.tbl.student]
           ([Studentno]
           ,[Studentname]
           ,[Fathername]
           ,[Mothername]
           ,[Gender]
           ,[phno]
           ,[deleteflag])
     VALUES
           (1
		  ,'gue','u aung'
	,'daw mya','female','09795200290',0)
                ";

                SqlCommand cmd = new SqlCommand(queryInsert, con);
                int result = cmd.ExecuteNonQuery();

                string message = result > 0 ? "Saving Successful" : "Saving Failed";
                Console.WriteLine(message);

            }
            public void Read()
            {
                SqlConnection con = new SqlConnection(sql.ConnectionString);
                con.Open();
                string query = @"
            SELECT [Studentid]
      ,[Studentno]
      ,[Studentname]
      ,[Fathername]
      ,[Mothername]
      ,[Gender]
      ,[phno]
      ,[deleteflag]
  FROM [dbo].[guegue.tbl.student]
";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter Adapter = new SqlDataAdapter(cmd);
                DataTable dt1 = new DataTable();
                Adapter.Fill(dt1);
                foreach (DataRow dr in dt1.Rows)
                {

                    Console.WriteLine($"{dr["Studentno"]}\t" +
                        $" {dr["Studentname"]}\t" +
                        $" {dr["Fathername"]}\t" +
                        $" {dr["Mothername"]}\t" +
                        $"{dr["Gender"]}\t");

                }
            }
            public void Update()
            {
                SqlConnection con = new SqlConnection(sql.ConnectionString);
                con.Open();
                string queryUpdate = @"
            update [guegue.tbl.student]
set Studentname= 'hsu myat'
where Studentid= 1";
                SqlCommand cmd = new SqlCommand(queryUpdate, con);
                int result = cmd.ExecuteNonQuery();

                string message = result > 0 ? "Update Successful" : "Update Failed";
                Console.WriteLine(message);
            }
            public void Delete()
            {
                SqlConnection con = new SqlConnection(sql.ConnectionString);
                con.Open();
                string queryDelete = @"
                update [guegue.tbl.student]
set deleteflag=1
where Studentid= 2";
                SqlCommand cmd = new SqlCommand(queryDelete, con);
                int result = cmd.ExecuteNonQuery();

                string message = result > 0 ? "Delete Successful" : "Delete Failed";
                Console.WriteLine(message);
            }


        }
    
}
