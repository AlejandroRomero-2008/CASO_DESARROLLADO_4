using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CASO_DESARROLLADO_4
{
    public class Factura
    {
       
            // 1. Declaración de atributos privados (todos con guion bajo)
            private int _numFactura;
            private DateTime _fechaFact; 
            private double _montoFact;   

            static private double acumulado;
            static private int n;

            // Método constructor con parámetros
            public Factura(int numFactura, DateTime fechaFact, double montoFact)
            {
                // 2. Se asignan los valores a los atributos privados, no a las propiedades
                this._numFactura = numFactura; 
                this._fechaFact = fechaFact;   
                this._montoFact = montoFact;  
                acumulado += montoFact;
                n++;
            }

             // Metodos GET's
             //public int _numFacturam { get; }
            public int numFacturam
            {
                get { return _numFactura; }
            }
           
            public DateTime fechaFact
            {
                get { return _fechaFact; }
            }

            public double montoFact
            {
                get { return _montoFact; }
            }

            public int totalFacturas()
            {
                return n;
            }

            public double calculaTotalSubtotal()
            {
                return acumulado;
            }

            public double calculaComision()
            {
                return 0.12 * calculaTotalSubtotal();
            }
        
    }
}
