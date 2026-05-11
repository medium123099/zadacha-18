using System;
using System.Collections.Generic;

namespace MyTreeHeap
{
    internal class Program
    {

        public class MyTreeMap<T, K> where T : IComparable<T>
        {

            public class Node
            {
                private T key;
                private K value;
                private Node left;
                private Node right;
                private Node parent;
                public T Key
                {
                    get { return key; }
                    set { key = value; }
                }

                public K Value
                {
                    get { return value; }
                    set { this.value = value; }
                }

                public Node Left
                {
                    get { return left; }
                    set { left = value; }
                }

                public Node Right
                {
                    get { return right; }
                    set { right = value; }
                }

                public Node Parent
                {
                    get { return parent; }
                    set { parent = value; }
                }
                public Node(T key, K value)
                {
                    this.key = key;
                    this.value = value;
                    left = null;
                    right = null;
                    parent = null;
                }
            }


            private IComparer<T> comparator;
            private Node root;
            private int size;

            // дефолтный конструктор
            public MyTreeMap()
            {
                root = null;
                size = 0;
                comparator = null;
            }

            //конструктор с компаратором
            public MyTreeMap(IComparer<T> comp)
            {
                root = null;
                size = 0;
                comparator = comp;
            }


            public void Clear()
            {
                size = 0;
                root = null;
            }

            //нал-е ключа
            public bool ContainsKey(T key)
            {
                return GetNode(key) != null;
            }

            //нал-е значения
            public bool ContainsValue(K value)
            {
                return ContainsValueRecursive(root, value);
            }

            private bool ContainsValueRecursive(Node node, K value)
            {
                if (node == null)
                    return false;

                if (Equals(value, node.Value))
                    return true;

                return ContainsValueRecursive(node.Left, value) ||
                       ContainsValueRecursive(node.Right, value);
            }

            //  возврат всех пар
            public HashSet<KeyValuePair<T, K>> EntrySet()
            {
                HashSet<KeyValuePair<T, K>> set = new HashSet<KeyValuePair<T, K>>();
                AddEntryToSet(root, set);
                return set;
            }

            private void AddEntryToSet(Node node, HashSet<KeyValuePair<T, K>> set)
            {
                if (node == null)
                    return;

                set.Add(new KeyValuePair<T, K>(node.Key, node.Value));
                AddEntryToSet(node.Left, set);
                AddEntryToSet(node.Right, set);
            }

            // получение значения по ключу
            public K Get(T key)
            {
                Node node = GetNode(key);
                return node != null ? node.Value : default(K);
            }


            public bool IsEmpty()
            {
                return size == 0;
            }

            // возврат всех ключей
            public HashSet<T> KeySet()
            {
                HashSet<T> keys = new HashSet<T>();
                AddKeysToSet(root, keys);
                return keys;
            }

            private void AddKeysToSet(Node node, HashSet<T> keys)
            {
                if (node == null)
                    return;

                keys.Add(node.Key);
                AddKeysToSet(node.Left, keys);
                AddKeysToSet(node.Right, keys);
            }

            // добавление ключ-значение
            public K Put(T key, K value)
            {
                if (root == null)
                {
                    root = new Node(key, value);
                    size++;
                    return default(K);
                }

                Node current = root;
                Node parent = null;
                int cmp = 0;

                while (current != null)
                {
                    parent = current;
                    cmp = Compare(key, current.Key);

                    if (cmp < 0)
                        current = current.Left;
                    else if (cmp > 0)
                        current = current.Right;
                    else
                    {
                        K oldValue = current.Value;
                        current.Value = value;
                        return oldValue;
                    }
                }

                Node newNode = new Node(key, value);
                newNode.Parent = parent;

                if (cmp < 0)
                    parent.Left = newNode;
                else
                    parent.Right = newNode;

                size++;
                return default(K);
            }


            public K Remove(T key)
            {
                Node nodeToRemove = GetNode(key);
                if (nodeToRemove == null)
                    return default(K);

                K oldValue = nodeToRemove.Value;
                RemoveNode(nodeToRemove);
                size--;
                return oldValue;
            }

            // возврат количества элементов
            public int Size()
            {
                return size;
            }

            // первый (мин.) ключ
            public T FirstKey()
            {


                Node minNode = GetMinNode(root);
                return minNode.Key;
            }

            // последний (макс.) ключ
            public T LastKey()
            {


                Node maxNode = GetMaxNode(root);
                return maxNode.Key;
            }

            // возврат отображения с ключами меньше end
            public MyTreeMap<T, K> HeadMap(T end)
            {
                MyTreeMap<T, K> result = new MyTreeMap<T, K>(comparator);
                AddHeadMapRecursive(root, end, result);
                return result;
            }

            private void AddHeadMapRecursive(Node node, T end, MyTreeMap<T, K> result)
            {
                if (node == null)
                    return;

                if (Compare(node.Key, end) < 0)
                {
                    result.Put(node.Key, node.Value);
                    AddHeadMapRecursive(node.Left, end, result);
                    AddHeadMapRecursive(node.Right, end, result);
                }
                else
                {
                    AddHeadMapRecursive(node.Left, end, result);
                }
            }

            // подотображение от start до end
            public MyTreeMap<T, K> SubMap(T start, T end)
            {
                MyTreeMap<T, K> result = new MyTreeMap<T, K>(comparator);
                AddSubMapRecursive(root, start, end, result);
                return result;
            }

            private void AddSubMapRecursive(Node node, T start, T end, MyTreeMap<T, K> result)
            {
                if (node == null)
                    return;

                int cmpStart = Compare(node.Key, start);
                int cmpEnd = Compare(node.Key, end);

                if (cmpStart >= 0 && cmpEnd < 0)
                {
                    result.Put(node.Key, node.Value);
                }

                AddSubMapRecursive(node.Left, start, end, result);
                AddSubMapRecursive(node.Right, start, end, result);
            }

            // ключи больше start
            public MyTreeMap<T, K> TailMap(T start)
            {
                MyTreeMap<T, K> result = new MyTreeMap<T, K>(comparator);
                AddTailMapRecursive(root, start, result);
                return result;
            }

            private void AddTailMapRecursive(Node node, T start, MyTreeMap<T, K> result)
            {
                if (node == null)
                    return;

                if (Compare(node.Key, start) > 0)
                {
                    result.Put(node.Key, node.Value);
                    AddTailMapRecursive(node.Left, start, result);
                    AddTailMapRecursive(node.Right, start, result);
                }
                else
                {
                    AddTailMapRecursive(node.Right, start, result);
                }
            }

            // возврат пары с ключом меньше заданного
            public KeyValuePair<T, K>? LowerEntry(T key)
            {
                Node node = GetLowerNode(root, key);
                return node != null ? new KeyValuePair<T, K>(node.Key, node.Value) : null;
            }

            // возврат пары с ключом меньше или равным заданному
            public KeyValuePair<T, K>? FloorEntry(T key)
            {
                Node node = GetFloorNode(root, key);
                return node != null ? new KeyValuePair<T, K>(node.Key, node.Value) : null;
            }

            // возврат пары с ключом больше заданного
            public KeyValuePair<T, K>? HigherEntry(T key)
            {
                Node node = GetHigherNode(root, key);
                return node != null ? new KeyValuePair<T, K>(node.Key, node.Value) : null;
            }

            // возврат пары с ключом больше или равным заданному
            public KeyValuePair<T, K>? CeilingEntry(T key)
            {
                Node node = GetCeilingNode(root, key);
                return node != null ? new KeyValuePair<T, K>(node.Key, node.Value) : null;
            }

            // возврат ключа, который меньше заданного
            public T LowerKey(T key)
            {
                Node node = GetLowerNode(root, key);
                return node != null ? node.Key : default(T);
            }

            // возврат ключа, который меньше или равен заданному
            public T FloorKey(T key)
            {
                Node node = GetFloorNode(root, key);
                return node != null ? node.Key : default(T);
            }

            // возврат ключа, который больше заданного
            public T HigherKey(T key)
            {
                Node node = GetHigherNode(root, key);
                return node != null ? node.Key : default(T);
            }

            // возврат ключа, который больше или равен заданному
            public T CeilingKey(T key)
            {
                Node node = GetCeilingNode(root, key);
                return node != null ? node.Key : default(T);
            }

            // удаление и возврат первого элемента
            public KeyValuePair<T, K>? PollFirstEntry()
            {
                if (root == null)
                    return null;

                Node minNode = GetMinNode(root);
                K value = minNode.Value;
                T key = minNode.Key;
                RemoveNode(minNode);
                size--;
                return new KeyValuePair<T, K>(key, value);
            }

            // удаление и возврат последнего эл
            public KeyValuePair<T, K>? PollLastEntry()
            {
                if (root == null)
                    return null;

                Node maxNode = GetMaxNode(root);
                K value = maxNode.Value;
                T key = maxNode.Key;
                RemoveNode(maxNode);
                size--;
                return new KeyValuePair<T, K>(key, value);
            }

            // возврат первого эл без удаления
            public KeyValuePair<T, K>? FirstEntry()
            {
                if (root == null)
                    return null;

                Node minNode = GetMinNode(root);
                return new KeyValuePair<T, K>(minNode.Key, minNode.Value);
            }

            // возврат последнего эл без удаления
            public KeyValuePair<T, K>? LastEntry()
            {
                if (root == null)
                    return null;

                Node maxNode = GetMaxNode(root);
                return new KeyValuePair<T, K>(maxNode.Key, maxNode.Value);
            }

            // ср-е 2х ключей д
            private int Compare(T key1, T key2)
            {
                if (comparator != null)
                    return comparator.Compare(key1, key2);
                else
                    return key1.CompareTo(key2);
            }

            // поиск узла по ключу
            private Node GetNode(T key)
            {
                Node current = root;

                while (current != null)
                {
                    int cmp = Compare(key, current.Key);

                    if (cmp < 0)
                        current = current.Left;
                    else if (cmp > 0)
                        current = current.Right;
                    else
                        return current;
                }

                return null;
            }

            // мин. узел в поддереве
            private Node GetMinNode(Node node)
            {
                while (node.Left != null)
                    node = node.Left;
                return node;
            }

            // макс. узел в поддереве
            private Node GetMaxNode(Node node)
            {
                while (node.Right != null)
                    node = node.Right;
                return node;
            }

            // поиск узла с ключом меньше заданного
            private Node GetLowerNode(Node node, T key)
            {
                Node result = null;
                while (node != null)
                {
                    int cmp = Compare(node.Key, key);
                    if (cmp < 0)
                    {
                        result = node;
                        node = node.Right;
                    }
                    else
                    {
                        node = node.Left;
                    }
                }
                return result;
            }

            // поиск узла с ключом меньше или равным заданному
            private Node GetFloorNode(Node node, T key)
            {
                Node result = null;
                while (node != null)
                {
                    int cmp = Compare(node.Key, key);
                    if (cmp <= 0)
                    {
                        result = node;
                        node = node.Right;
                    }
                    else
                    {
                        node = node.Left;
                    }
                }
                return result;
            }

            // поиск узла с ключом больше заданного
            private Node GetHigherNode(Node node, T key)
            {
                Node result = null;
                while (node != null)
                {
                    int cmp = Compare(node.Key, key);
                    if (cmp > 0)
                    {
                        result = node;
                        node = node.Left;
                    }
                    else
                    {
                        node = node.Right;
                    }
                }
                return result;
            }

            // поиск узла с ключом больше или равным заданному
            private Node GetCeilingNode(Node node, T key)
            {
                Node result = null;
                while (node != null)
                {
                    int cmp = Compare(node.Key, key);
                    if (cmp >= 0)
                    {
                        result = node;
                        node = node.Left;
                    }
                    else
                    {
                        node = node.Right;
                    }
                }
                return result;
            }

            // удаление узла из дерева
            private void RemoveNode(Node node)
            {
                if (node.Left == null && node.Right == null)
                {
                    // узел без детей
                    if (node.Parent == null)
                        root = null;
                    else if (node.Parent.Left == node)
                        node.Parent.Left = null;
                    else
                        node.Parent.Right = null;
                }
                else if (node.Left == null)
                {
                    //  правый ребенок
                    if (node.Parent == null)
                        root = node.Right;
                    else if (node.Parent.Left == node)
                        node.Parent.Left = node.Right;
                    else
                        node.Parent.Right = node.Right;
                    node.Right.Parent = node.Parent;
                }
                else if (node.Right == null)
                {
                    // левый ребенок
                    if (node.Parent == null)
                        root = node.Left;
                    else if (node.Parent.Left == node)
                        node.Parent.Left = node.Left;
                    else
                        node.Parent.Right = node.Left;
                    node.Left.Parent = node.Parent;
                }
                else
                {
                    // Два ребенка - находим преемника
                    Node successor = GetMinNode(node.Right);
                    node.Key = successor.Key;
                    node.Value = successor.Value;
                    RemoveNode(successor);
                }
            }
        }

        static void Main(string[] args)
        {

            MyTreeMap<int, string> map = new MyTreeMap<int, string>();

            map.Put(5, "пять");
            map.Put(2, "два");
            map.Put(8, "восемь");
            map.Put(1, "один");
            map.Put(3, "три");

            Console.WriteLine($"Первый ключ: {map.FirstKey()}");     // конструктор-метод который инициализирует  поля класса при создании обьекта класса
            Console.WriteLine($"Последний ключ: {map.LastKey()}");   //интерфейс-ссылочный тип который задает  функционал класса но не инициализирует его
                                                                     //компаратор обьект позволяющий сранивать два обьекта
                                                                     //обоьщенный класс-класскоторый работает с данными любых типов
            var firstEntry = map.FirstEntry();
            Console.WriteLine($"Первый элемент: {firstEntry.Value.Key} -> {firstEntry.Value.Value}");

            Console.WriteLine($"Ключ 2 содержит: {map.Get(2)}");
            Console.WriteLine($"Размер: {map.Size()}");

            map.Remove(2);
            Console.WriteLine($"После удаления ключа 2, размер: {map.Size()}");
        }
    }
}