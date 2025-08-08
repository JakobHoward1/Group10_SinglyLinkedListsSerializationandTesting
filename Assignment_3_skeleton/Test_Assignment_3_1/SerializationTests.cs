using Assignment_3_skeleton;
using NUnit.Framework;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Test_Assignment_3
{
    // Unit tests for serialization and deserialization functionality
    [TestFixture]
    public class SerializationTests
    {
        private SLL users;
        private MemoryStream stream;

        // SetUp runs before every test method
        [SetUp]
        public void Setup()
        {
            // Initialize test SLL with user data
            users = new SLL();
            users.AddLast(new User(1, "Joe Blow", "jblow@gmail.com", "password"));
            users.AddLast(new User(2, "Joe Schmoe", "joe.schmoe@outlook.com", "abcdef"));
            users.AddLast(new User(3, "Colonel Sanders", "chickenlover1890@gmail.com", "kfc5555"));
            users.AddLast(new User(4, "Ronald McDonald", "burgers4life63@outlook.com", "mcdonalds999"));

            stream = new MemoryStream();
        }

        // TearDown runs after every test method
        [TearDown]
        public void TearDown()
        {
            // Clean up test data
            users.Clear();
            stream?.Dispose();
        }

        // Test for checking if serialization works
        [Test]
        public void TestSerialization()
        {
            BinaryFormatter formatter = new BinaryFormatter();

            // Serialize the SLL to memory stream
            formatter.Serialize(stream, users);

            // Assert that data was written to stream
            Assert.IsTrue(stream.Length > 0);
        }

        // Test for checking deserialization returns expected values
        [Test]
        public void TestDeSerialization()
        {
            BinaryFormatter formatter = new BinaryFormatter();

            // First serialize users
            formatter.Serialize(stream, users);

            // Reset stream position for reading
            stream.Position = 0;

            // Then deserialize back into an SLL
            SLL deserializedUsers = (SLL)formatter.Deserialize(stream);

            // Check that the count matches
            Assert.AreEqual(users.Count(), deserializedUsers.Count());

            // Verify each user is deserialized correctly
            for (int i = 0; i < users.Count(); i++)
            {
                User originalUser = (User)users.GetValue(i);
                User deserializedUser = (User)deserializedUsers.GetValue(i);

                Assert.AreEqual(originalUser.Id, deserializedUser.Id);
                Assert.AreEqual(originalUser.Name, deserializedUser.Name);
                Assert.AreEqual(originalUser.Email, deserializedUser.Email);
                Assert.AreEqual(originalUser.Password, deserializedUser.Password);
            }
        }
    }
}