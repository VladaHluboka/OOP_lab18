using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_lab18
{
    internal class Matrix
    {
        private double[,] data;
        private int m;
        private int k;
        public double[,] GetData()
        {
            return data; // Повертаємо посилання на масив
        }

        public Matrix(int m, int k)
        {
            this.m = m; //зберігаємо значення у приватне поле класу
            this.k = k;
            data = new double[m, k];
        }

        public void SettingElement(int m, int k, double value)
        {
            data[m, k] = value;
        }
        
        public string Print()
        {
            string res = "Повна матриця: \n";

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    res += data[i, j] + "\t";
                }
                res += "\n";
            }
            return res;
        }
        public string GetSecondColumn()
        {
            if (k < 2)
            {
                return "Другого стовпця не існує";
            }
            string result = "Елементи другого стовпця:\n ";
            for (int i = 0; i < m; i++)
            {
                result += data[i, 1] + " ";
            }
            return result;
        }

        public string GetRowM(int rowIndex)
        {
            if (m <= rowIndex || rowIndex < 0)
            {
                return "Такого рядка не існує";
            }
            string resultM = $"Елементи {rowIndex + 1}-го рядка:\n ";
            for (int j = 0; j < k; j++)
            {
                resultM += data[rowIndex, j] + " ";
            }
            return resultM;
        }
    }
}
