namespace циклический_односвязный_список
{
    internal class Program
    {
        public static void Main()
        {
            SinglyCircularLinkedList list = new SinglyCircularLinkedList();

            Console.WriteLine($"Пустой список: '{list.Print()}'");
            Console.WriteLine($"Количество элементов: {list.GetCount()}");

            list.PushBack(1);
            list.PushBack(2);
            list.PushBack(3);
            list.PushBack(2);
            list.PushFront(0);
            Console.WriteLine($"После PushBack 1, 2, 3, 2 и PushFront 0: {list.Print()}");

            Node firstNode = list.Find(2);
            Node lastNode = list.FindLast(2);
            Console.WriteLine($"Find(2): {firstNode.Value}");
            Console.WriteLine($"FindLast(2): {lastNode.Value}");
            Console.WriteLine($"Print(Node): {list.Print(firstNode)}");

            list.AddAfter(firstNode, 20);
            list.AddBefore(lastNode, 19);
            Console.WriteLine($"После AddAfter 20 после 2 и AddBefore 19 до 2: {list.Print()}");

            Console.WriteLine($"Remove(20): {list.Remove(20)}");
            Console.WriteLine($"RemoveLast(2): {list.RemoveLast(2)}");
            list.RemoveNode(firstNode);
            Console.WriteLine($"После RemoveNode 2: {list.Print()}");

            list.RemoveFirst();
            Console.WriteLine($"После RemoveFirst: {list.Print()}");

            list.RemoveLast();
            Console.WriteLine($"После RemoveLast(): {list.Print()}");
        }

        public class Node
        {
            public Node Next;
            public int Value;

            public Node(int value)
            {
                Value = value;
            }
        }

        public class SinglyCircularLinkedList
        {
            public Node Tail;
            private int count = 0;

            public int GetCount()
            {
                return count;
            }

            public string Print()
            {
                if (count == 0)
                {
                    return string.Empty;
                }

                return Print(Tail.Next);
            }

            public string Print(Node node)
            {
                if (count == 0)
                {
                    return string.Empty;
                }

                string result = "";
                Node current = node;
                do
                {
                    result += current.Value + " ";
                    current = current.Next;
                } while (current != node);

                return result;
            }

            public Node Find(int key)
            {
                if (count == 0)
                {
                    return null;
                }

                Node current = Tail.Next;
                do
                {
                    if (current.Value == key)
                    {
                        return current;
                    }

                    current = current.Next;
                }
                while (current != Tail.Next);

                return null;
            }

            public Node FindLast(int key)
            {
                if (count == 0)
                {
                    return null;
                }

                Node current = Tail.Next;
                Node lastFound = null;

                do
                {
                    if (current.Value == key)
                    {
                        lastFound = current;
                    }

                    current = current.Next;
                }
                while (current != Tail.Next);

                return lastFound;
            }

            private void AddAfterInternal(Node node, Node newNode)
            {
                newNode.Next = node.Next;
                node.Next = newNode;
                count++;
            }

            private void InsertNodeToEmptyList(Node node)
            {
                node.Next = node;
                Tail = node;
                count++;
            }

            public void PushBack(int item)
            {
                Node newNode = new Node(item);

                if (count == 0)
                {
                    InsertNodeToEmptyList(newNode);
                }
                else
                {
                    AddAfterInternal(Tail, newNode);
                    Tail = newNode;
                }
            }

            public void PushFront(int item)
            {
                Node newNode = new Node(item);
                if (count == 0)
                {
                    InsertNodeToEmptyList(newNode);
                }
                else
                {
                    AddAfterInternal(Tail, newNode);
                }
            }

            public void AddAfter(Node node, int item)
            {
                Node newNode = new Node(item);

                AddAfterInternal(node, newNode);
                if (node == Tail)
                {
                    Tail = newNode;
                }
            }

            public void AddBefore(Node node, int item)
            {
                Node newNode = new Node(item);
                Node current = node;
                while (current.Next != node)
                {
                    current = current.Next;
                }

                AddAfterInternal(current, newNode);
            }

            private void RemoveAfterNodeInternal(Node node)
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                if (count == 1)
                {
                    Tail = null;
                }
                else
                {
                    if (node.Next == Tail)
                    {
                        Tail = node;
                    }

                    node.Next = node.Next.Next;
                }

                count--;
            }

            public void RemoveFirst()
            {
                RemoveAfterNodeInternal(Tail);
            }

            public void RemoveNode(Node node)
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                Node current = node;
                while (current.Next != node)
                {
                    current = current.Next;
                }

                RemoveAfterNodeInternal(current);
            }

            public void RemoveLast()
            {
                RemoveNode(Tail);
            }

            public bool RemoveLast(int item)
            {
                Node node = FindLast(item);
                if (node == null)
                {
                    return false;
                }

                RemoveNode(node);
                return true;
            }

            public bool Remove(int item) 
            {
                Node node = Find(item);
                if (node == null)
                {
                    return false;
                }

                RemoveNode(node);
                return true;
            }
        }
    }
}
