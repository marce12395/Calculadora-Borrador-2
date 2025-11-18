using Calculadora_Borrador_2.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calculadora_Borrador_2
{
    public partial class MAM_Calculadora : System.Web.UI.Page
    {
        Clases.ClaseSuma objSuma = new Clases.ClaseSuma();
        Clases.ClaseResta objResta = new Clases.ClaseResta();
        Clases.ClaseDivision objDivision = new Clases.ClaseDivision();
        Clases.ClaseMulti objMulti = new Clases.ClaseMulti();
        Clases.ClasePotencia objCuadrado = new Clases.ClasePotencia();
        Clases.Potencia3 objCubo = new Clases.Potencia3();
        Clases.raiz objRaiz = new Clases.raiz();
        Clases.ClaseFactorial objFactorial = new Clases.ClaseFactorial();
        Clases.ClaseFibonacci objFibo = new Clases.ClaseFibonacci();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Métodos para obtener y guardar valores en ViewState
        double Primero
        {
            get { return ViewState["primero"] != null ? (double)ViewState["primero"] : 0; }
            set { ViewState["primero"] = value; }
        }

        double Segundo
        {
            get { return ViewState["segundo"] != null ? (double)ViewState["segundo"] : 0; }
            set { ViewState["segundo"] = value; }
        }

        string Operador
        {
            get { return ViewState["operador"] != null ? ViewState["operador"].ToString() : ""; }
            set { ViewState["operador"] = value; }
        }

        // Botones de números
        protected void num0_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "0"; 
        }
        protected void num1_Click(object sender, EventArgs e) 
        {
            txtrespuesta.Text += "1";
        }
        protected void num2_Click(object sender, EventArgs e) 
        { 
            txtrespuesta.Text += "2"; 
        }
        protected void num3_Click(object sender, EventArgs e)
        { 
            txtrespuesta.Text += "3";
        }
        protected void num4_Click(object sender, EventArgs e) 
        {
            txtrespuesta.Text += "4";
        }
        protected void num5_Click(object sender, EventArgs e)
        { 
            txtrespuesta.Text += "5";
        }
        protected void num6_Click(object sender, EventArgs e)
        { 
            txtrespuesta.Text += "6"; 
        }
        protected void num7_Click(object sender, EventArgs e) 
        { 
            txtrespuesta.Text += "7"; 
        }
        protected void num8_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "8";
        }
        protected void num9_Click(object sender, EventArgs e) 
        { 
            txtrespuesta.Text += "9"; 
        }
        protected void decimal_Click(object sender, EventArgs e) 
        {
            txtrespuesta.Text += ","; 
        }
        protected void potencia2_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "^2";
        }

        protected void Poteencia3_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "^3";
        }
        protected void raiz_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "√"; 
        }

        protected void factorial_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "!";

        }

        protected void fibonnaci_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text += "φ";
        }


        // Botón CE
        protected void blimpiar_Click(object sender, EventArgs e)
        {
            txtrespuesta.Text = "";
            Primero = 0;
            Segundo = 0;
            Operador = "";
        }

        // Operadores
        //suma
        protected void bsuma_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "+";
                txtrespuesta.Text = "";
            }
        }
        //resta
        protected void bresta_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "-";
                txtrespuesta.Text = "";
            }
        }
        //división
        protected void bdivision_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "/";
                txtrespuesta.Text = "";
            }
        }
        //multiplicación
        protected void bmulti_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "*";
                txtrespuesta.Text = "";
            }
        }
        //Potencia de 2
        protected void Potencia2_Click1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "^2";
                txtrespuesta.Text = "";
            }

        }

        //Potencia de 3
        protected void Potencia3_Click1(object sender, EventArgs e) 
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "^3";  
                txtrespuesta.Text = "";
            }
        }
        //Raiz cuadrada
        protected void Raiz_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "√";
                txtrespuesta.Text = "";
            }
        }
        //Factorial
        protected void Factorial_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = double.Parse(txtrespuesta.Text);
                Operador = "!";
                txtrespuesta.Text = "";
            }
        }

        // Fibonacci
   
       
        protected void Fibonnaci_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtrespuesta.Text))
            {
                Primero = int.Parse(txtrespuesta.Text);
                Operador = "Fibo";
                txtrespuesta.Text = "";
            }
        }


        // Borrar último dígito
        protected void borrar_Click(object sender, EventArgs e)
        {
            if (txtrespuesta.Text.Length > 0)
            {
                txtrespuesta.Text = txtrespuesta.Text.Substring(0, txtrespuesta.Text.Length - 1);
            }
        }

        // IGUAL
        protected void igual_Click(object sender, EventArgs e)
        {
            
              Segundo = double.Parse(txtrespuesta.Text);
            

            double resultado = 0;

            switch (Operador)
            {
                case "+":
                    resultado = objSuma.Sumar(Primero, Segundo);
                    break;
                case "-":
                    resultado = objResta.Restar(Primero, Segundo);
                    break;
                case "/":
                    resultado = objDivision.Dividir(Primero, Segundo);
                    break;
                case "*":
                    resultado = objMulti.Multo(Primero, Segundo);
                    break;
                case "^2":
                    resultado = objCuadrado.ElevarCuadrado(Primero);
                    break;
                case "^3":
                    resultado = objCubo.ElevarCubo(Primero);
                    break;
                case "√":
                    resultado = objRaiz.RaizCuadrada(Primero);
                    break;
                case "!":
                    resultado = objFactorial.CalcularFactorial((int)Primero);
                    break;
                case "Fibo":
                    resultado = objFibo.CalcularFibonacci((int)Primero);
                    break;
            }

            txtrespuesta.Text = resultado.ToString();
        }

        protected void txtrespuesta_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}