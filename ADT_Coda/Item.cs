using System;
using System.Collections.Generic;
using System.Text;

namespace ADT_Notazione
{
    // Classe base
    public abstract class Item
    {
    }

    public class Numero : Item
    {
        public double Valore { get; }

        public Numero(double valore)
        {
            Valore = valore;
        }

        public override string ToString() => $"Numero({Valore})";
    }

    public class Operator : Item
    {
        public char Simbolo { get; }

        public Operator(char simbolo)
        {
            Simbolo = simbolo;
        }

        public override string ToString() => $"Operator({Simbolo})";
    }

    public class ParentesiAperta : Item
    {
        public override string ToString() => "ParentesiAperta(()";
    }

    public class ParentesiChiusa : Item
    {
        public override string ToString() => "ParentesiChiusa())";
    }
}