namespace цдс
{
    internal class Program
    {


        public static void Main()
        {
            DoubleCircularLinkedList DCLlist = new DoubleCircularLinkedList();

            Console.WriteLine($"Пустой список: '{DCLlist.Print(true)}'");
            Console.WriteLine($"Количество элементов: {DCLlist.GetCount()}");

            DCLlist.PushBack(1);
            DCLlist.PushBack(2);
            DCLlist.PushBack(3);
            DCLlist.PushBack(2);
            DCLlist.PushFront(0);
            Console.WriteLine($"После PushBack 1, 2, 3, 2 и после PushFront 0: {DCLlist.Print(true)}");
            Console.WriteLine($"Обратный порядок: {DCLlist.Print(false)}");
            Console.WriteLine($"Печать от Head в прямом порядке: {DCLlist.Print(DCLlist.Head, true)}");
            Console.WriteLine($"Печать от последнего узла в обратном порядке: {DCLlist.Print(DCLlist.Head.Previous, false)}");

            Console.WriteLine($"Количество элементов: {DCLlist.GetCount()}");

            Node firstNode = DCLlist.Find(2);
            Node lastNode = DCLlist.FindLast(2);
            Console.WriteLine($"Find(2): {firstNode?.Value}");
            Console.WriteLine($"FindLast(2): {lastNode?.Value}");
            Console.WriteLine($"Find(99): {DCLlist.Find(99)?.Value.ToString() ?? "элемент не найден"}");

            DCLlist.AddAfter(firstNode, 20);
            Console.WriteLine($"После AddAfter 20 после 2: {DCLlist.Print(true)}");

            DCLlist.AddBefore(lastNode, 19);
            Console.WriteLine($"После AddBefore 19 перед последним 2: {DCLlist.Print(true)}");

            Console.WriteLine($"Remove(20): {DCLlist.Remove(20)}");
            Console.WriteLine($"После Remove(20): {DCLlist.Print(true)}");

            Console.WriteLine($"RemoveLast(2): {DCLlist.RemoveLast(2)}");
            Console.WriteLine($"После RemoveLast(2): {DCLlist.Print(true)}");

            DCLlist.RemoveNode(firstNode);
            Console.WriteLine($"После RemoveNode 2: {DCLlist.Print(true)}");

            DCLlist.RemoveFirst();
            Console.WriteLine($"После RemoveFirst(): {DCLlist.Print(true)}");
            DCLlist.RemoveLast();
            Console.WriteLine($"После RemoveLast(): {DCLlist.Print(true)}");
            Console.WriteLine($"Итоговое количество элементов: {DCLlist.GetCount()}");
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

        public class DoubleCircularLinkedList
        {
            public Node Head;
            private int count = 0;

            public int GetCount()
            {
                return count;
            }

            public string Print(bool forward)
            {
                if (count == 0)
                {
                    return string.Empty;
                }

                if (forward)
                {
                    return Print(Head, forward);
                }

                return Print(Head.Previous, forward);
            }

            public string Print(Node node, bool forward)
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

                    if (forward)
                        current = current.Next;
                    else
                        current = current.Previous;
                } while (current != node);

                return result;
            }

            public Node Find(int key)
            {
                if (count == 0)
                {
                    return null;
                }

                Node current = Head;
                do
                {
                    if (current.Value == key)
                    {
                        return current;
                    }

                    current = current.Next;
                } while (current != Head);

                return null;
            }

            public Node FindLast(int key)
            {
                if(count == 0) 
                {
                    return null;
                }

                Node current = Head, last = null;

                do
                {
                    if (current.Value == key)
                    {
                        last = current;
                    }
                    current = current.Next;
                }
                while (current != Head);

                return last;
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
                    AddBeforeInternal(Head, newNode);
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
                    AddBeforeInternal(Head, newNode);
                    Head = newNode;
                }
            }

            public void AddBefore(Node node, int item)
            {
                Node newNode = new Node(item);

                AddBeforeInternal(node, newNode);
                if (node == Head)
                {
                    Head = newNode;
                }
            }

            private void AddBeforeInternal(Node node, Node newNode)
            {
                newNode.Next = node;
                newNode.Previous = node.Previous;
                node.Previous.Next = newNode;
                node.Previous = newNode;
                count++;
            }

            private void InsertNodeToEmptyList(Node node)
            {
                node.Next = node;
                node.Previous = node;
                Head = node;
                count++;
            }

            public void AddAfter(Node node, int item)
            {
                if (node == null)
                {
                    return;
                }

                AddBeforeInternal(node.Next, new Node(item));
            }


            public void RemoveNode(Node node)
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                if (node.Next == node && node == Head)
                {
                    Head = null;
                }
                else
                {
                    node.Next.Previous = node.Previous;
                    node.Previous.Next = node.Next;
                    if (Head == node)
                    {
                        Head = node.Next;
                    }
                }

                count--;
            }

            public void RemoveFirst()
            {
                RemoveNode(Head);
            }

            public void RemoveLast()
            {
                if (count == 0)
                {
                    throw new Exception("Список пуст");
                }

                RemoveNode(Head.Previous);
            }

            public bool Remove(int item)
            {
                Node node = Find(item);

                if (node != null)
                {
                    RemoveNode(node);
                    return true;
                }

                return false;
            }

            public bool RemoveLast(int item)
            {
                Node node = FindLast(item);
                if (node == null) return false;
                RemoveNode(node);
                return true;
            }

        }
    }
}
