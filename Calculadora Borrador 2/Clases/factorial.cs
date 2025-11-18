using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calculadora_Borrador_2.Clases
{
    public class ClaseFactorial
    {
        public int CalcularFactorial(int n)
        {
            if (n == 0)
                return 1;
            else
                return n * CalcularFactorial(n - 1);
        }
    }
}