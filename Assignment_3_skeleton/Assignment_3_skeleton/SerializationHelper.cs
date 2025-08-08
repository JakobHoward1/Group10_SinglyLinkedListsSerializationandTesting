using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Assignment_3_skeleton
{
    public static class SerializationHelper
    {
        // Serialize SLL object to binary file
        public static void SerializeSLL(SLL list, string fileName)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = File.Create(fileName))
            {
                formatter.Serialize(stream, list);
            }
        }

        // Deserialize SLL object from binary file
        public static SLL DeserializeSLL(string fileName)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = File.OpenRead(fileName))
            {
                return (SLL)formatter.Deserialize(stream);
            }
        }
    }
}