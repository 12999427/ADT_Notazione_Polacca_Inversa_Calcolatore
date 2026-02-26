namespace ADT_Notazione;

interface I_StdQueue<T>
{
    bool IsEmpty();
    void Enqueue(T value);
    T Dequeue();
    T Peek();
    void Clear(); 
}
