namespace ADT_Notazione;

class MyQueue<T> : I_StdQueue<T>
{
    private Node<T>? Start;
    private Node<T>? End;
    public MyQueue()
    {
        Start = null;
    }

    public MyQueue(IEnumerable<T> values)
    {
        foreach (T val in values)
        {
            Enqueue(val);
        }
    }

    public bool IsEmpty()
    {
        return (Start == null);
    }
    public void Enqueue(T value)
    {
        if (!IsEmpty())
        {
            Node<T> latest = new Node<T>(value);
            End.Next = latest;
            End = latest;
        }
        else
        {
            Start = new Node<T>(value);
            End = Start;
        }
    }
    public T Dequeue()
    {
        if (IsEmpty())
            throw new ArgumentException();

        Node<T> StartNode_ToReturn = Start;
        Start = Start.Next;

        return StartNode_ToReturn.Value;
    }
    public T Peek()
    {
        if (Start == null)
        {
            throw new IndexOutOfRangeException("La collezione è vuota");
        }
        else
        {
            return Start.Value;
        }
    }
    public void Clear()
    {
        Start = null;
        End = null;
    }


    class Node<T>
    {
        public Node<T>? Next {get; set;}
        public T Value {get; set;}

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }
}
