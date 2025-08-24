using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropiedadesAcceso
{
    public class Empleado
    {
        public Empleado(string nombre)
        {
            this.nombre = nombre;
        }

        /*
        public void SetSalario(double salario)
        {
            if (salario < 0)
            {
                Console.WriteLine("El salario no puede ser negativo. Se asignará 0 como salario");
                this.salario = 0;
            }
            else
            {
                this.salario = salario;
            }
        }

        public double GetSalario()
        {
            return salario;
        }
        */

        private double EvaluaSalario(double salario)
        {
            if (salario > 0)
                return 0;
            else 
                return salario;
        }

        // Creacion de propiedad

        /*
        public double Salario
        {
            get { return this.salario; }

            set { this.salario = EvaluaSalario(value); }

        }

        */

        public double Salario
        {  
            get => this.salario; 
            set => this.salario = EvaluaSalario(value);
        }

        private double salario;
        private string nombre;
    }
}
