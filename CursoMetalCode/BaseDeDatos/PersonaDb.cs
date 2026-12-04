using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace BaseDeDatos
{
    public class PersonDb : DB
    {
        public PersonDb(string server, string db, string user, string password) : base(server, db, user, password)
        {

        }

        public List<Person> GetAll()
        {
            Connect();
            List<Person> personas = new List<Person>();
            
            string query = "SELECT Id, Name, Age, LocationId FROM People";
            SqlCommand command = new SqlCommand(query, _connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id         = reader.GetInt32(0);
                string name    = reader.GetString(1);
                int age        = reader.GetInt32(2);
                int locationId = reader.GetInt32(3);

                personas.Add(new Person(id, name, age, locationId));
            }
            
            Close();

            return personas;
        }

        public void Add(Person personObject)
        {
            Connect();

            string query = "INSERT INTO People(Name, Age, LocationId) " +
                           "VALUES(@name, @age, @locationId)";
            SqlCommand command = new SqlCommand(query, _connection);
            
            command.Parameters.AddWithValue("@name", personObject.Name);
            command.Parameters.AddWithValue("@age", personObject.Age);
            command.Parameters.AddWithValue("@locationId", personObject.LocationId);

            command.ExecuteNonQuery();

            Close();
        }

        public Person Get(int id)
        {
            Person persona = null;

            Connect();

            string query = "SELECT Name, Age, LocationId "+
                           "FROM People WHERE Id=@id";
            SqlCommand command = new SqlCommand(query, _connection);
            command.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string name = reader.GetString(0);
                int age     = reader.GetInt32(1);
                int locationId = reader.GetInt32(2);
                persona = new Person(id, name, age, locationId);
            }

            Close();

            return persona;
        }

        public void Edit(Person person)
        {
            Connect();
            string query = "UPDATE People SET Name=@name, Age=@age, LocationId=@locationId WHERE Id=@id";
            SqlCommand command = new SqlCommand(query, _connection);
            command.Parameters.AddWithValue("@name", person.Name);
            command.Parameters.AddWithValue("@age", person.Age);
            command.Parameters.AddWithValue("@locationId", person.LocationId);
            command.Parameters.AddWithValue("@id", person.Id);

            command.ExecuteNonQuery();

            Close();
        }

        public void Delete(int personId)
        {
            Connect();
            string query = "DELETE FROM People WHERE Id=@id";
            SqlCommand command = new SqlCommand(query, _connection);
            command.Parameters.AddWithValue("@id", personId);
            command.ExecuteNonQuery();

            Close();
        }
    }
}
