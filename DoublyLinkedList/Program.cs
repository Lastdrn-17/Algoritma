namespace Двусвязный_список
{
    internal class Program
    {
        public static void Main()
        {
            DoubleLinkedList list = new DoubleLinkedList();

            Console.WriteLine($"Пустой список: '{list.Print()}'");
            Console.WriteLine($"Количество элементов: {list.GetCount()}");

            list.PushBack(1);
            list.PushBack(2);
            list.PushBack(3);
            list.PushBack(2);
            list.PushFront(0);
            Console.WriteLine($"После PushBack 1, 2, 3, 2 и после PushFront 0: {list.Print()}");

            Console.WriteLine($"Количество элементов: {list.GetCount()}");

            Node firstNode = list.Find(2);
            Node lastNode = list.FindLast(2);
            Console.WriteLine($"Find(2): {firstNode?.Value}");
            Console.WriteLine($"FindLast(2): {lastNode?.Value}");
            Console.WriteLine($"Find(99): {list.Find(99)?.Value.ToString() ?? "элемент не найден"}");

            list.AddAfter(firstNode, 20);
            Console.WriteLine($"После AddAfter 20 после 2: {list.Print()}");

            list.AddBefore(lastNode, 19);
            Console.WriteLine($"После AddBefore 19 перед 2: {list.Print()}");

            list.Group();
            Console.WriteLine($"После Group(): {list.Print()}");

            Console.WriteLine($"Remove(20): {list.Remove(20)}");
            Console.WriteLine($"После Remove(20): {list.Print()}");

            Console.WriteLine($"RemoveLast(2): {list.RemoveLast(2)}");
            Console.WriteLine($"После RemoveLast(2): {list.Print()}");

            list.RemoveNode(firstNode);
            Console.WriteLine($"После RemoveNode 2: {list.Print()}");

            list.RemoveFirst();
            Console.WriteLine($"После RemoveFirst(): {list.Print()}");
            list.RemoveLast();
            Console.WriteLine($"После RemoveLast(): {list.Print()}");
            Console.WriteLine($"Итоговое количество элементов: {list.GetCount()}");
        }

        public class Node
        {
            public Node Next;
            public Node Previous;
            public int Value;

            public Node(int value)
            {
                Value = value;
            }
        }

        public class DoubleLinkedList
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
                    newNode.Previous = tail;
                }

                count++;
            }

            public void PushFront(int item)
            {
                Node newNode = new Node(item);

                if (count != 0)
                {
                    newNode.Next = Head;
                    Head.Previous = newNode;
                }

                Head = newNode;
                count++;
            }

            public void AddBefore(Node node, int item)
            {
                if (node == null)
                {
                    return;
                }

                if (node == Head)
                {
                    PushFront(item);
                    return;
                }

                Node newNode = new Node(item);

                newNode.Next = node;
                newNode.Previous = node.Previous;

                node.Previous.Next = newNode;
                node.Previous = newNode;

                count++;
            }

            public void AddAfter(Node node, int item) 
            {
                if(node == null)
                {
                    return;
                }

                if (node == FindTail()) 
                {
                    PushBack(item);
                    return;
                }

                Node newNode = new Node(item);

                newNode.Next = node.Next;
                newNode.Previous = node;
                node.Next.Previous = newNode;
                node.Next = newNode;
                count++;
            }

            public void RemoveFirst()
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                Head = Head.Next;
                if (Head != null)
                {
                    Head.Previous = null;
                }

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
                    RemoveFirst();
                    return;
                }

                Node prev = node.Previous;

                prev.Next = node.Next;

                if (node.Next != null)
                {
                    node.Next.Previous = prev;
                }

                count--;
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

            public bool RemoveLast(int item)
            {
                Node node = FindLast(item);
                if (node == null) return false;
                RemoveNode(node);
                return true;
            }

            public Node FindLast(int key)
            {
                Node current = Head, last = null;
                while (current != null)
                {
                    if (current.Value == key) { last = current; }
                    current = current.Next;
                }
                return last;
            }

            public void Group()
            {
                if (Head == null)
                    return;
                Node odd = Head, even = Head.Next, evenHead = even;
                while (even != null && even.Next != null)
                {
                    odd.Next = even.Next;
                    odd.Next.Previous = odd;
                    odd = odd.Next;
                    even.Next = odd.Next;

                    if (even.Next != null)
                        even.Next.Previous = even;

                    even = even.Next;
                }

                odd.Next = evenHead;
                if (evenHead != null)
                    evenHead.Previous = odd;
            }

        }

    }
}
