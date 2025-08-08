using Assignment_3_skeleton;
using NUnit.Framework;

namespace Test_Assignment_3
{
    [TestFixture]
    public class LinkedListTests
    {
        private ILinkedListADT linkedList;

        // Runs before each test — creates a fresh linked list
        [SetUp]
        public void Setup()
        {
            this.linkedList = new SLL();
        }

        // Runs after each test — clears the linked list
        [TearDown]
        public void TearDown()
        {
            this.linkedList.Clear();
        }

        // Verifies that a newly initialized list is empty
        [Test]
        public void TestIsEmpty()
        {
            Assert.True(this.linkedList.IsEmpty());
            Assert.AreEqual(0, this.linkedList.Count());
        }

        // Tests appending nodes to the list and verifies order and size
        [Test]
        public void TestAppendNode()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(4, this.linkedList.Count());
            Assert.AreEqual("a", this.linkedList.GetValue(0));
            Assert.AreEqual("b", this.linkedList.GetValue(1));
            Assert.AreEqual("c", this.linkedList.GetValue(2));
            Assert.AreEqual("d", this.linkedList.GetValue(3));
        }

        // Tests prepending nodes to the list and verifies reverse order
        [Test]
        public void TestPrependNodes()
        {
            this.linkedList.AddFirst("a");
            this.linkedList.AddFirst("b");
            this.linkedList.AddFirst("c");
            this.linkedList.AddFirst("d");

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(4, this.linkedList.Count());
            Assert.AreEqual("d", this.linkedList.GetValue(0));
            Assert.AreEqual("c", this.linkedList.GetValue(1));
            Assert.AreEqual("b", this.linkedList.GetValue(2));
            Assert.AreEqual("a", this.linkedList.GetValue(3));
        }

        // Tests inserting a node at a specific index
        [Test]
        public void TestInsertNode()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            // Insert "e" at index 2 — should appear between "b" and "c"
            this.linkedList.Add("e", 2);

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(5, this.linkedList.Count());
            Assert.AreEqual("a", this.linkedList.GetValue(0));
            Assert.AreEqual("b", this.linkedList.GetValue(1));
            Assert.AreEqual("e", this.linkedList.GetValue(2));
            Assert.AreEqual("c", this.linkedList.GetValue(3));
            Assert.AreEqual("d", this.linkedList.GetValue(4));
        }

        // Tests replacing the data at a specific index
        [Test]
        public void TestReplaceNode()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            // Replace element at index 2 with "e"
            this.linkedList.Replace("e", 2);

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(4, this.linkedList.Count());
            Assert.AreEqual("a", this.linkedList.GetValue(0));
            Assert.AreEqual("b", this.linkedList.GetValue(1));
            Assert.AreEqual("e", this.linkedList.GetValue(2));
            Assert.AreEqual("d", this.linkedList.GetValue(3));
        }

        // Tests deleting a node at a given index (middle of list)
        [Test]
        public void TestDeleteNode()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            // Delete the node at index 2 ("c")
            this.linkedList.Remove(2);

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(3, this.linkedList.Count());
            Assert.AreEqual("a", this.linkedList.GetValue(0));
            Assert.AreEqual("b", this.linkedList.GetValue(1));
            Assert.AreEqual("d", this.linkedList.GetValue(2));
        }

        // Tests deleting from beginning of list
        [Test]
        public void TestDeleteFromBeginning()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");

            // Remove first element
            this.linkedList.RemoveFirst();

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(2, this.linkedList.Count());
            Assert.AreEqual("b", this.linkedList.GetValue(0));
            Assert.AreEqual("c", this.linkedList.GetValue(1));
        }

        // Tests deleting from end of list
        [Test]
        public void TestDeleteFromEnd()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");

            // Remove last element
            this.linkedList.RemoveLast();

            Assert.False(this.linkedList.IsEmpty());
            Assert.AreEqual(2, this.linkedList.Count());
            Assert.AreEqual("a", this.linkedList.GetValue(0));
            Assert.AreEqual("b", this.linkedList.GetValue(1));
        }

        // Tests finding a node's index and checking if it exists
        [Test]
        public void TestFindNode()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            Assert.True(this.linkedList.Contains("b"));           // Should contain "b"
            Assert.AreEqual(1, this.linkedList.IndexOf("b"));     // Index should be 1
            Assert.AreEqual("b", this.linkedList.GetValue(1));    // Data at index 1 should be "b"
        }

        // Tests the additional functionality - Reverse
        [Test]
        public void TestReverse()
        {
            this.linkedList.AddLast("a");
            this.linkedList.AddLast("b");
            this.linkedList.AddLast("c");
            this.linkedList.AddLast("d");

            // Reverse the list
            ((SLL)this.linkedList).Reverse();

            Assert.AreEqual(4, this.linkedList.Count());
            Assert.AreEqual("d", this.linkedList.GetValue(0));
            Assert.AreEqual("c", this.linkedList.GetValue(1));
            Assert.AreEqual("b", this.linkedList.GetValue(2));
            Assert.AreEqual("a", this.linkedList.GetValue(3));
        }
    }
}