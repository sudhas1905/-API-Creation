using System.Data.SqlClient;
using WebApplicationApi.Models.Domin;

namespace WebApplicationApi.Repository
{
    public class EmpRepositry
    {
        private readonly string _ConnectionString;

        public EmpRepositry(IConfiguration configuration)
        {
            _ConnectionString = configuration.GetConnectionString("Conn");
        }
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT*FROM Apiemployee", con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        Id = (int)reader["Id"],

                        Name = reader["Name"].ToString(),

                        Age = (int)reader["Age"],

                        Position = reader["Position"].ToString(),

                        Salary = (Decimal)reader["Salary"]
                    });




                }
                return employees;
            }
        }

        public Employee GetEmployeeId (int Id)
        {

            Employee employee = null;

            try
            {

                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Apiemployee WHERE Id = @Id", con);


                    cmd.Parameters.AddWithValue("@Id", Id);

                    con.Open();

                    SqlDataReader r = cmd.ExecuteReader();


                    if (r.Read())
                    {
                        employee = new Employee
                        {
                            Id = (int)r["Id"],

                            Name = r["Name"].ToString(),

                            Age = (int)r["Age"],

                            Position = r["Position"].ToString(),

                            Salary = (Decimal)r["Salary"]


                        };

                    }



                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return employee;
        }

        public bool CreateEmp(Employee employee)
        {

            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {


              SqlCommand cmd = new SqlCommand("insert into Apiemployee (Name,Age,Position,Salary) values (@Name,@Age,@Position,@Salary)", con);

                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Age", employee.Age);
                cmd.Parameters.AddWithValue("@Position", employee.Position);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;

            }

        }
        public bool UpdateEmp(Employee employee)
        {
            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("update Apiemployee set  Name=@Name,Age=@Age,Position=@Position,Salary=@Salary where Id=@Id", con);

                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Age", employee.Age);
                cmd.Parameters.AddWithValue("@Position", employee.Position);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                con.Open();

                return cmd.ExecuteNonQuery () > 0;

            }
        }
        public bool DeleteEmp(int id)
        {
            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("delete from Apiemployee where Id=@Id", con);

                cmd.Parameters.AddWithValue ("@Id",id);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;

            }
        }

    }
}