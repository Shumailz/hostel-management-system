using System;
using System.Collections.Generic;
using HostelSystem.MODEL;
using Microsoft.Data.SqlClient;

namespace HostelSystem.REPOSITORY
{
    public class StudentRepository
    {
        private string connectionString =
            "Server=.;Database=HostelDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Student> students { get; set; }

        public StudentRepository()
        {
            students = new List<Student>();
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            try
            {
                students.Clear();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT roll, name, sem, matric, fsc, ecat, gpa, merit, pref, room, mess, bill FROM Students";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Student s = new Student(
                                    reader["name"].ToString(),
                                    Convert.ToInt32(reader["roll"]),
                                    Convert.ToInt32(reader["sem"]),
                                    Convert.ToSingle(reader["matric"]),
                                    Convert.ToSingle(reader["fsc"]),
                                    Convert.ToSingle(reader["ecat"]),
                                    Convert.ToSingle(reader["gpa"]),
                                    Convert.ToSingle(reader["merit"]),
                                    Convert.ToInt32(reader["pref"]),
                                    reader["room"].ToString(),
                                    Convert.ToInt32(reader["mess"]),
                                    Convert.ToSingle(reader["bill"]));
                                students.Add(s);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
        }

        public void Reload()
        {
            LoadFromDatabase();
        }

        public void addStudent(Student s)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Students (roll, name, sem, matric, fsc, ecat, gpa, merit, pref, room, mess, bill) " +
                                 "VALUES (@roll, @name, @sem, @matric, @fsc, @ecat, @gpa, @merit, @pref, @room, @mess, @bill)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@roll", s.roll);
                        cmd.Parameters.AddWithValue("@name", s.name);
                        cmd.Parameters.AddWithValue("@sem", s.sem);
                        cmd.Parameters.AddWithValue("@matric", s.matric);
                        cmd.Parameters.AddWithValue("@fsc", s.fsc);
                        cmd.Parameters.AddWithValue("@ecat", s.ecat);
                        cmd.Parameters.AddWithValue("@gpa", s.gpa);
                        cmd.Parameters.AddWithValue("@merit", s.merit);
                        cmd.Parameters.AddWithValue("@pref", s.pref);
                        cmd.Parameters.AddWithValue("@room", s.room);
                        cmd.Parameters.AddWithValue("@mess", s.mess);
                        cmd.Parameters.AddWithValue("@bill", s.bill);
                        cmd.ExecuteNonQuery();
                    }
                }
                students.Add(s);
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
        }

        public void removeStudent(Student s)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Students WHERE roll = @roll";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@roll", s.roll);
                        cmd.ExecuteNonQuery();
                    }
                }
                students.Remove(s);
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
        }

        public void SaveStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    foreach (Student s in students)
                    {
                        string sql = "UPDATE Students SET name = @name, sem = @sem, matric = @matric, " +
                                     "fsc = @fsc, ecat = @ecat, gpa = @gpa, merit = @merit, pref = @pref, " +
                                     "room = @room, mess = @mess, bill = @bill WHERE roll = @roll";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@roll", s.roll);
                            cmd.Parameters.AddWithValue("@name", s.name);
                            cmd.Parameters.AddWithValue("@sem", s.sem);
                            cmd.Parameters.AddWithValue("@matric", s.matric);
                            cmd.Parameters.AddWithValue("@fsc", s.fsc);
                            cmd.Parameters.AddWithValue("@ecat", s.ecat);
                            cmd.Parameters.AddWithValue("@gpa", s.gpa);
                            cmd.Parameters.AddWithValue("@merit", s.merit);
                            cmd.Parameters.AddWithValue("@pref", s.pref);
                            cmd.Parameters.AddWithValue("@room", s.room);
                            cmd.Parameters.AddWithValue("@mess", s.mess);
                            cmd.Parameters.AddWithValue("@bill", s.bill);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
        }

        public void UpdateStudent(Student s)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Students SET name = @name, sem = @sem, matric = @matric, " +
                                 "fsc = @fsc, ecat = @ecat, gpa = @gpa, merit = @merit, pref = @pref, " +
                                 "room = @room, mess = @mess, bill = @bill WHERE roll = @roll";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@roll", s.roll);
                        cmd.Parameters.AddWithValue("@name", s.name);
                        cmd.Parameters.AddWithValue("@sem", s.sem);
                        cmd.Parameters.AddWithValue("@matric", s.matric);
                        cmd.Parameters.AddWithValue("@fsc", s.fsc);
                        cmd.Parameters.AddWithValue("@ecat", s.ecat);
                        cmd.Parameters.AddWithValue("@gpa", s.gpa);
                        cmd.Parameters.AddWithValue("@merit", s.merit);
                        cmd.Parameters.AddWithValue("@pref", s.pref);
                        cmd.Parameters.AddWithValue("@room", s.room);
                        cmd.Parameters.AddWithValue("@mess", s.mess);
                        cmd.Parameters.AddWithValue("@bill", s.bill);
                        cmd.ExecuteNonQuery();
                    }
                }
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].roll == s.roll)
                    {
                        students[i] = new Student(s);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
        }

        public Student GetByRoll(int roll)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT roll, name, sem, matric, fsc, ecat, gpa, merit, pref, room, mess, bill FROM Students WHERE roll = @roll";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@roll", roll);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Student(
                                    reader["name"].ToString(),
                                    Convert.ToInt32(reader["roll"]),
                                    Convert.ToInt32(reader["sem"]),
                                    Convert.ToSingle(reader["matric"]),
                                    Convert.ToSingle(reader["fsc"]),
                                    Convert.ToSingle(reader["ecat"]),
                                    Convert.ToSingle(reader["gpa"]),
                                    Convert.ToSingle(reader["merit"]),
                                    Convert.ToInt32(reader["pref"]),
                                    reader["room"].ToString(),
                                    Convert.ToInt32(reader["mess"]),
                                    Convert.ToSingle(reader["bill"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
            return null;
        }

        public List<Room> GetRooms()
        {
            List<Room> rooms = new List<Room>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT RoomType, Capacity, RoomPrice FROM Rooms";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int? capacity = null;
                                if (reader["Capacity"] != DBNull.Value)
                                {
                                    capacity = Convert.ToInt32(reader["Capacity"]);
                                }
                                rooms.Add(new Room(
                                    reader["RoomType"].ToString(),
                                    capacity,
                                    Convert.ToInt32(reader["RoomPrice"])));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                throw;
            }
            return rooms;
        }

        public int execCount()
        {
            int c = 0;
            foreach (Student s in students)
            {
                if (s.room == "Executive Cubicle")
                {
                    c++;
                }
            }
            return c;
        }

        public int stdCount()
        {
            int c = 0;
            foreach (Student s in students)
            {
                if (s.room == "Standard Cubicle")
                {
                    c++;
                }
            }
            return c;
        }
    }
}
