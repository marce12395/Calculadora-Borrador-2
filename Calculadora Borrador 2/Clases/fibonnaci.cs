using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calculadora_Borrador_2.Clases
{
    public class ClaseFibonacci
    {
        public int CalcularFibonacci(int n)
        {
            if (n == 0)
                return 0;
            else if (n == 1)
                return 1;
            else
                return CalcularFibonacci(n - 1) + CalcularFibonacci(n - 2);
        }
    }
}