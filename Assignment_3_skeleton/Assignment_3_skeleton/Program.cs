using System;
using System.IO;

namespace Assignment_3_skeleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SLL userList = new SLL();

            // Create sample users
            User user1 = new User(1, "Alice", "alice@example.com", "pass123");
            User user2 = new User(2, "Bob", "bob@example.com", "secret456");
            User user3 = new User(3, "Carol", "carol@example.com", "mypassword");
            User user4 = new User(4, "Dave", "dave@example.com", "dave123");

            // Add users to linked list
            userList.AddLast(user1);
            userList.AddLast(user2);
            userList.AddFirst(user3); // Carol at the start
            userList.Add(user4, 2); // Dave at index 2

            // Display users before serialization
            Console.WriteLine("Original list:");
            DisplayUsers(userList);

            // Test the reverse functionality
            Console.WriteLine("\nReversing the list...");
            userList.Reverse();
            Console.WriteLine("Reversed list:");
            DisplayUsers(userList);

            // Reverse back to original
            userList.Reverse();

            string filePath = "users.bin";

            // Serialize the SLL to a binary file
            SerializationHelper.SerializeSLL(userList, filePath);
            Console.WriteLine($"\nSLL serialized to: {Path.GetFullPath(filePath)}");

            // Clear the original list
            userList.Clear();
            Console.WriteLine("\nOriginal list cleared. Count: " + userList.Count());

            // Deserialize the SLL from the binary file
            SLL deserializedList = SerializationHelper.DeserializeSLL(filePath);
            Console.WriteLine("\nDeserialized SLL from binary file:");
            DisplayUsers(deserializedList);

            // Test other operations
            Console.WriteLine("\nTesting RemoveFirst:");
            deserializedList.RemoveFirst();
            DisplayUsers(deserializedList);

            Console.WriteLine("\nTesting RemoveLast:");
            deserializedList.RemoveLast();
            DisplayUsers(deserializedList);

            // Clean up
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        static void DisplayUsers(SLL list)
        {
            for (int i = 0; i < list.Count(); i++)
            {
                User u = (User)list.GetValue(i);
                Console.WriteLine($"{u.Id}: {u.Name} ({u.Email})");
            }
        }
    }
}