namespace Односвязный_список
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SinglyLinkedList list = new SinglyLinkedList();

            Console.WriteLine($"Пустой список: '{list.Print()}'");
            Console.WriteLine($"Количество элементов: {list.GetCount()}");

            list.PushBack(1);
            list.PushBack(2);
            list.PushBack(3);
            list.PushBack(2);
            list.PushFront(0);
            Console.WriteLine($"После PushBack 1, 2, 3, 2 и PushFront 0: {list.Print()}");
            Console.WriteLine($"Количество элементов: {list.GetCount()}");

            Node firstNode = list.Find(2);
            Node lastNode = list.FindLast(2);
            Console.WriteLine($"Find(2): {firstNode.Value}");
            Console.WriteLine($"FindLast(2): {lastNode.Value}");
            Console.WriteLine($"FindByIndex(2): {list.FindByIndex(2).Value}");
            Console.WriteLine($"FindByIndex(10): {(list.FindByIndex(10) == null ? "null" : "найден")}");

            list.AddAfter(firstNode, 20);
            list.AddBefore(lastNode, 19);
            Console.WriteLine($"После AddAfter 20 после 2 и AddBefore 19 до 2: {list.Print()}");

            Console.WriteLine($"Remove(20): {list.Remove(20)}");
            Console.WriteLine($"Remove(100): {list.Remove(100)}");
            Console.WriteLine($"RemoveLast(2): {list.RemoveLast(2)}");
            list.RemoveNode(firstNode);
            Console.WriteLine($"После RemoveNode 2: {list.Print()}");

            list.RemoveFirst();
            Console.WriteLine($"После RemoveFirst: {list.Print()}");

            list.RemoveLast();
            Console.WriteLine($"После RemoveLast(): {list.Print()}");

            list.PushBackRange(new int[] { 5, 5, 7 });
            Console.WriteLine($"После PushBackRange 5, 5, 7: {list.Print()}");

            Console.WriteLine($"RemoveAll(5): удалено {list.RemoveAll(5)}");
            Console.WriteLine($"После RemoveAll(5): {list.Print()}");

            list.Reverse();
            Console.WriteLine($"После Reverse: {list.Print()}");
            Console.WriteLine($"Количество элементов: {list.GetCount()}");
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

        public class SinglyLinkedList
        {
            public Node Head;
            private int count = 0;

            public int GetCount()
            {
                return count;
            }

            public string Print()
            {
                string result = "";
                Node current = Head;
                while (current != null)
                {
                    result += current.Value + " ";
                    current = current.Next;
                }

                return result;
            }

            public Node Find(int key)
            {
                if (count == 0)
                {
                    return null;
                }

                Node current = Head;
                while (current.Value != key)
                {
                    current = current.Next;
                    if (current == null)
                    {
                        return null;
                    }
                }

                return current;
            }

            public Node FindByIndex(int index)
            {
                if (index < 0 || index >= count)
                    return null;
                int cur = 0;
                Node node = Head;
                while (cur != index)
                {
                    node = node.Next;
                    cur++;

                }

                return node;
            }

            public Node FindLast(int key)
            {
                Node node = Head;
                Node result = null;
                while (node != null)
                {
                    if (node.Value == key)
                    {
                        result = node;
                    }
                    node = node.Next;

                }

                return result;
            }

            private Node FindTail()
            {
                if (count == 0)
                {
                    return null;
                }

                Node current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }

                return current;
            }

            public void PushBack(int item)
            {
                Node newNode = new Node(item);
                if (count == 0)
                {
                    Head = newNode;
                }
                else
                {
                    Node tail = FindTail();
                    tail.Next = newNode;
                }

                count++;
            }

            public void PushFront(int item)
            {
                Node newNode = new Node(item);

                if (count != 0)
                {
                    newNode.Next = Head;
                }

                Head = newNode;
                count++;
            }

            public void AddAfter(Node node, int item)
            {
                if (node == null)
                {
                    return;
                }

                Node newNode = new Node(item);

                newNode.Next = node.Next;
                node.Next = newNode;

                count++;
            }

            public void AddBefore(Node node, int item)
            {
                if (node == null)
                {
                    return;
                }
                if (Head == node)
                {
                    PushFront(item);
                }
                else
                {
                    Node current = Head;
                    while (current.Next != node)
                    {
                        current = current.Next;
                    }
                    AddAfter(current, item);
                }
            }

            public void PushBackRange(int[] array)
            {
                foreach (var item in array)
                {
                    PushBack(item);
                }
            }

            public void RemoveFirst()
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                Head = Head.Next;
                count--;
            }

            public void RemoveLast()
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                if (count == 1)
                {
                    Head = null;
                }
                else
                {
                    Node current = Head;
                    while (current.Next.Next != null)
                    {
                        current = current.Next;
                    }

                    current.Next = null;
                }

                count--;
            }

            public void RemoveNode(Node node)
            {
                if (Head == node)
                {
                    Head = node.Next;
                }
                else
                {
                    Node current = Head;
                    while (current.Next != null)
                    {
                        if (current.Next == node)
                        {
                            break;
                        }

                        current = current.Next;
                    }

                    current.Next = node.Next;
                }

                count--;
            }

            public bool Remove(int item)
            {
                var node = Find(item);
                if (node != null)
                {
                    RemoveNode(node);
                    return true;
                }
                return false;
            }

            public bool RemoveLast(int item)
            {
                var node = FindLast(item);
                if (node != null)
                {
                    RemoveNode(node);
                    return true;
                }
                return false;
            }

            public int RemoveAll(int item)
            {
                int removedItemsCount = 0;
                Node node = Find(item);
                while (node != null)
                {
                    RemoveNode(node);
                    node = Find(item);
                    removedItemsCount++;
                }

                return removedItemsCount;
            }

            public void Reverse()
            {
                Node previous = null;
                Node current = Head;
                while (current != null)
                {
                    Node nextTemp = current.Next;
                    current.Next = previous;
                    previous = current;
                    current = nextTemp;
                }

                Head = previous;
            }
        }
    }
}
