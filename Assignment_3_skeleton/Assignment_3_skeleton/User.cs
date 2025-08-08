using System;
using System.Runtime.Serialization;

namespace Assignment_3_skeleton
{
    [Serializable]
    [DataContract]
    public class User
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Password { get; set; }

        public User(int id, string name, string email, string password)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
        }

        // Getters
        public int getId() => Id;
        public string getName() => Name;
        public string getEmail() => Email;

        // Setters
        public void setId(int id) => Id = id;
        public void setName(string name) => Name = name;
        public void setEmail(string email) => Email = email;
        public void setPassword(string password) => Password = password;

        // Equals method
        public bool equals(Object obj)
        {
            if (!(obj is User)) return false;
            User other = (User)obj;
            return Id == other.Id && Name == other.Name && Email == other.Email;
        }
    }
}