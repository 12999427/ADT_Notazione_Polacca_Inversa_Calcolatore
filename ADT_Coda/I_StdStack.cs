namespace ADT_Notazione;

interface I_StdStack<T>
{
    bool IsEmpty();
    void Push(T value);
    T Pop();
    T Peek();
    void Clear(); 
}
