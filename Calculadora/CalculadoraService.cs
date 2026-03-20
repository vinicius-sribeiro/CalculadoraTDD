using System;
using System.Collections.Generic;
using System.Text;

namespace Calculadora
{
    public class CalculadoraService
    {
        private List<string> listHistory;
        private string _data;

        public CalculadoraService(string data)
        {
            listHistory = new List<string>();   
            _data = data;
        }

        public int Sum(int v1, int v2)
        {
            int res = v1 + v2;
            listHistory.Insert(0, $"{v1} + {v2} = {res} [{_data}]");

            return res; // Retorna o valor padrão do tipo de retorno
        }
        public int Subtract(int v1, int v2)
        {
            int res = v1 - v2;
            listHistory.Insert(0, $"{v1} - {v2} = {res} [{_data}]");

            return res; // Retorna o valor padrão do tipo de retorno
        }
        public int Multiply(int v1, int v2)
        {
            int res = v1 * v2;
            listHistory.Insert(0, $"{v1} * {v2} = {res} [{_data}]");

            return res; // Retorna o valor padrão do tipo de retorno
        }
        public int Divide(int v1, int v2)
        {
            int res = v1 / v2;
            listHistory.Insert(0, $"{v1} / {v2} = {res} [{_data}]");

            return res; // Retorna o valor padrão do tipo de retorno
        }

        public List<string> History()
        {
            listHistory.RemoveRange(3, listHistory.Count - 3);
            return listHistory;
        }
    }
}
