using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ClinicConn"].ConnectionString;

        public List<Doctor> GetAll()
        {
            List<Doctor> list = new List<Doctor>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string query = @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name AS SpecialtyName
                                 FROM Doctors d
                                 INNER JOIN Specialties s ON d.SpecialtyId = s.SpecialtyId";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Doctor
                        {
                            DoctorId = (int)reader["DoctorId"],
                            FullName = reader["FullName"].ToString(),
                            Fee = (decimal)reader["Fee"],
                            Experience = (int)reader["Experience"],
                            SpecialtyId = (int)reader["SpecialtyId"],
                            SpecialtyName = reader["SpecialtyName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Doctor p)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string query = "INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId) VALUES (@fullName, @fee, @exp, @specId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@exp", p.Experience);
                cmd.Parameters.AddWithValue("@specId", p.SpecialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor p)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string query = "UPDATE Doctors SET FullName = @fullName, Fee = @fee, Experience = @exp, SpecialtyId = @specId WHERE DoctorId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", p.DoctorId);
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@exp", p.Experience);
                cmd.Parameters.AddWithValue("@specId", p.SpecialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string query = "DELETE FROM Doctors WHERE DoctorId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            List<Specialty> list = new List<Specialty>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string query = "SELECT SpecialtyId, Name FROM Specialties";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Specialty
                        {
                            SpecialtyId = (int)reader["SpecialtyId"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}