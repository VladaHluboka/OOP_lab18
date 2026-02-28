using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_lab18
{
    internal class Array
    {
        private double[] data;
        private int currentIndex = 0; //лічильний введених чисел

        public double[] GetData()
        {
            return data; // Повертаємо посилання на масив
        }
        public Array(int n)
        {
            data = new double[n];
        }

        public void AddElement(double value)
        {
            if (currentIndex < data.Length)
            {
                data[currentIndex] = value;
                currentIndex++;
            }
        }

        // Перевірка, чи заповнений масив повністю
        public bool IsFull => currentIndex >= data.Length;

        public void SettingElement(int index, double value)
        {
            data[index] = value;
        }

        public int GetNegativeCount()
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if(data[i] < 0)
                {
                    count++;
                }
            }
            return count;
        }

        public double GetSumAfterMin()
        {
            double sum = 0;
            int minIndex = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (Math.Abs(data[i]) < Math.Abs(data[minIndex]))
                {
                    minIndex = i;
                }
            }
            for (int i = minIndex + 1; i < data.Length; i++)
            {
                sum += Math.Abs(data[i]);
            }
            return sum;
        }

        public void PosiveSort()
        {
            for(int i = 0; i < data.Length;i++)
            {
                if (data[i] < 0)
                {
                    data[i] = data[i] * data[i];
                }
            }
            // Алгоритм бульбашкою
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        // Обмін елементів
                        double temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }
    }
}
