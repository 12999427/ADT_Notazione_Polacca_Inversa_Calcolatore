using System.Text;


namespace ADT_Notazione;

class Program
{
    static void Main(string[] args)
    {
        string espressione = "35 + 17 * (40 - 9) - 7";
        var queue = Notazione.OttieniNotazionePolaccaInversaEspressione(espressione);
        double ris = Notazione.CalcolaRisultatoEspressione(queue);

        Console.WriteLine($"'{espressione}' = {ris}");
    }
}

static class Notazione
{
    public static double CalcolaRisultatoEspressione(MyQueue<Item> startingQueue)
    {
        //https://www.calcont.in/Calculator/Postfix_calculator/

        MyStack<Item> stack = new();

        while (!startingQueue.IsEmpty())
        {
            Item current = startingQueue.Dequeue();

            if (current is Numero)
            {
                stack.Push(current);
            }
            else if (current is Operator op)
            {
                Numero item1 = stack.Pop() as Numero;
                Numero item2 = stack.Pop() as Numero;

                if (item1 == null || item2 == null)
                    throw new Exception("Expected number");

                Item ris = EseguiOperazioneBinaria(item2, item1, op);
                stack.Push(ris);
            }
        }

        return ((Numero)stack.Pop()).Valore;
    }

    public static Numero EseguiOperazioneBinaria(Numero n1, Numero n2, Operator operat)
    {
        switch (operat.Simbolo)
        {
            case '+': return new Numero(n1.Valore + n2.Valore);
            case '-': return new Numero(n1.Valore - n2.Valore);
            case '*': return new Numero(n1.Valore * n2.Valore);
            case '/': return new Numero(n1.Valore / n2.Valore);
            default: return null;
        }
    }

    public static MyQueue<Item> OttieniNotazionePolaccaInversaEspressione(string espressione)
    {
        MyQueue<Item> Espressione = Tokenize(espressione);

        MyQueue<Item> coda = new();
        MyStack<Item> pila = new();

        while (!Espressione.IsEmpty())
        {
            Item item = Espressione.Dequeue();

            if (item is Numero)
            {
                coda.Enqueue(item);
            }

            else if (item is Operator op)
            {
                while (!pila.IsEmpty() &&
                    pila.Peek() is Operator topOp &&
                    Precedenza(topOp) >= Precedenza(op))
                {
                    coda.Enqueue(pila.Pop());
                }

                pila.Push(op);
            }

            else if (item is ParentesiAperta)
            {
                pila.Push(item);
            }

            else if (item is ParentesiChiusa)
            {
                while (!pila.IsEmpty() && pila.Peek() is not ParentesiAperta)
                {
                    coda.Enqueue(pila.Pop());
                }

                // Rimuovo la parentesi aperta
                if (!pila.IsEmpty() && pila.Peek() is ParentesiAperta)
                {
                    pila.Pop();
                }
            }
        }

        // Svuoto la pila
        while (!pila.IsEmpty())
        {
            coda.Enqueue(pila.Pop());
        }

        return coda;
    }

    public static MyQueue<Item> Tokenize(string expression)
    {
        var items = new MyQueue<Item>();
        var numberBuffer = new StringBuilder();

        for (int i = 0; i < expression.Length; i++)
        {
            char c = expression[i];

            if (char.IsWhiteSpace(c))
                continue;

            if (char.IsDigit(c))
            {
                numberBuffer.Append(c);
            }
            else
            {
                // Se stavamo leggendo un numero, lo chiudiamo
                if (numberBuffer.Length > 0)
                {
                    items.Enqueue(new Numero(double.Parse(numberBuffer.ToString())));
                    numberBuffer.Clear();
                }

                if (IsOperator(c))
                {
                    items.Enqueue(new Operator(c));
                }
                else if (c == '(')
                {
                    items.Enqueue(new ParentesiAperta());
                }
                else if (c == ')')
                {
                    items.Enqueue(new ParentesiChiusa());
                }
                else
                {
                    throw new Exception($"Carattere non valido: {c}");
                }
            }
        }

        // Se l'espressione finisce con un numero
        if (numberBuffer.Length > 0)
        {
            items.Enqueue(new Numero(double.Parse(numberBuffer.ToString())));
        }

        return items;
    }

    private static bool IsOperator(char c)
    {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }

    private static int Precedenza(Operator op)
    {
        if (op.Simbolo == '+' || op.Simbolo == '-')
            return 1;

        if (op.Simbolo == '*' || op.Simbolo == '/')
            return 2;

        return 0;
    }
}