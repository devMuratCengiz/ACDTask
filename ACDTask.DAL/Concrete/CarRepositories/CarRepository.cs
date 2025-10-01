using ACDTask.DAL.Abstract.CarRepositories;
using ACDTask.Entity.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.DAL.Concrete.CarRepositories
{
    public class CarRepository : ICarRepository
    {
        private readonly string _connectionString;

        public CarRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Create(Car car)
        {
            using (SqlConnection connection = new (_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Cars (Plate, Name) VALUES (@Plate, @Name)";
                using (SqlCommand cmd = new(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Plate", car.Plate);
                    cmd.Parameters.AddWithValue("@Name", car.Name);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Cars WHERE Id=@Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Car> GetAll()
        {
            List<Car> cars = new List<Car>();
            using (SqlConnection connection = new(_connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Plate, Name, ActiveHours, MaintenanceHours, IdleHours FROM Cars";
                using (SqlCommand cmd = new(query, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cars.Add(new Car
                            {
                                Id = reader.GetInt32(0),
                                Plate = reader.GetString(1),
                                Name = reader.GetString(2),
                                ActiveHours = reader.IsDBNull(3) ? null : reader.GetDecimal(3),
                                MaintenanceHours = reader.IsDBNull(4) ? null : reader.GetDecimal(4),
                                IdleHours = reader.IsDBNull(5) ? null : reader.GetDecimal(5)
                            });
                        }
                    }
                }
            }
            return cars;
        }

        public Car GetById(int id)
        {
            Car car = new Car();
            using (SqlConnection connection = new(_connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Plate, Name, ActiveHours, MaintenanceHours, IdleHours FROM Cars WHERE Id=@Id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            car = new Car
                            {
                                Id = reader.GetInt32(0),
                                Plate = reader.GetString(1),
                                Name = reader.GetString(2),
                                ActiveHours = reader.IsDBNull(3) ? null : reader.GetDecimal(3),
                                MaintenanceHours = reader.IsDBNull(4) ? null : reader.GetDecimal(4),
                                IdleHours = reader.IsDBNull(5) ? null : reader.GetDecimal(5)
                            };
                        }
                    }
                }
            }
            return car;
        }

        public void Update(Car car)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Cars SET Plate=@Plate, Name=@Name, ActiveHours=@ActiveHours, MaintenanceHours=@MaintenanceHours, IdleHours=@IdleHours WHERE Id=@Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Plate", car.Plate);
                    cmd.Parameters.AddWithValue("@Name", car.Name);
                    cmd.Parameters.AddWithValue("@ActiveHours", car.ActiveHours);
                    cmd.Parameters.AddWithValue("@MaintenanceHours", car.MaintenanceHours);
                    cmd.Parameters.AddWithValue("@IdleHours", car.IdleHours);
                    cmd.Parameters.AddWithValue("@Id", car.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
