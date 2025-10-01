using System.Data.SqlClient;
using EmployeeAPI.Models;

namespace EmployeeAPI.DAL
{
    public class EmployeeDAL
    {
        private readonly string _cs;

        // Constructor takes IConfiguration
        public EmployeeDAL(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("EmployeeDB");
        }

        public List<Employee> GetEmployees(int page, int pageSize)
        {
            List<Employee> list = new();

            using (SqlConnection con = new SqlConnection(_cs))
            {
                string query = @"SELECT * FROM (
                                    SELECT ROW_NUMBER() OVER (ORDER BY Id) AS RowNum, *
                                    FROM Employees
                                ) AS Result
                                WHERE RowNum BETWEEN @StartRow AND @EndRow
                                ORDER BY RowNum";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartRow", ((page - 1) * pageSize) + 1);
                cmd.Parameters.AddWithValue("@EndRow", page * pageSize);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Employee
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = dr["Name"].ToString(),
                        Age = Convert.ToInt32(dr["Age"]),
                        Department = dr["Department"].ToString()
                    });
                }
            }
            return list;
        }
    }
}
