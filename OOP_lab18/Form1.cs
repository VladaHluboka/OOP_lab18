using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OOP_lab18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Array myArr;
        private void ShowArray()
        {
            if (myArr == null) return;

            ViewRes1.Clear();
            double[] currentData = myArr.GetData();

            string res = "Ваш масив: ";
            for (int i = 0; i < currentData.Length; i++)
            {
                res += currentData[i].ToString() + "  ";
            }
            ViewRes1.Text = res;
        }
        private void buttArr1_Click(object sender, EventArgs e)
        {
            ShowArray();
        }

        private void buttAdd1_Click(object sender, EventArgs e)
        {
            if (myArr == null)
            {
                int n = (int)NumN1.Value;
                myArr = new Array(n);
            }

            if (!myArr.IsFull)
            {
                if (double.TryParse(txtNums1.Text, out double val))
                {
                    myArr.AddElement(val); //додаємо в масив
                    txtNums1.Clear(); //очищуємо поле для наступного числа
                    txtNums1.Focus(); //ставимо курсор назад
                }
                else
                {
                    MessageBox.Show("Введіть коректне число");
                }
            }
            else
            {
                MessageBox.Show("Масив заповнений");
            }
        }

        private void buttNeg1_Click(object sender, EventArgs e)
        {
            if(myArr != null)
            {
                int count = myArr.GetNegativeCount();
                ViewRes1.Text += $"\nКількість від'ємних чисел: {count}";
            }
        }

        private void buttSum1_Click(object sender, EventArgs e)
        {
            if (myArr != null)
            {
                double sum = myArr.GetSumAfterMin();
                ViewRes1.Text += $"\nСума модулів після мінімально числа: {sum}";
            }
        }

        private void buttSort1_Click(object sender, EventArgs e)
        {
            if (myArr != null)
            {
                myArr.PosiveSort();

                ShowArray();

                ViewRes1.Text += "\nМасив замінено та відсортовано";
            }
            else
            {
                MessageBox.Show("Спочатку створіть та заповніть масив");
            }
        }

        private void NumN1_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                return;
            }
            
            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc>
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter>
                    // встановити курсор на кнопку OK
                    buttAdd1.Focus();
                return;
            }
            // інші символи заборонені
            e.Handled = true;

        }

        private void txtNums1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра і пробіл
                return;
            }
            if (e.KeyChar == '.') e.KeyChar = ',';
            if (e.KeyChar == ',')
            {
                if ((txtNums1.Text.IndexOf(',') != -1) ||
                (txtNums1.Text.Length == 0))
                {
                    e.Handled = true;
                }
                return;
            }

                if (e.KeyChar == '-')
            {
                if (txtNums1.SelectionStart != 0 || txtNums1.Text.Contains("-"))
                {
                    e.Handled = true;
                }
                return;
                //Якщо перед курсором стоїть пробіл, значить починається нове число, дозволяємо мінус
                if (txtNums1.SelectionStart > 0 && txtNums1.Text[txtNums1.SelectionStart - 1] == ' ')
                {
                    return;
                }
                e.Handled = true;
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc>
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter>
                    // встановити курсор на кнопку OK
                    buttAdd1.Focus();
                return;
            }
            // інші символи заборонені
            e.Handled = true;
        }

        //ДРУГЕ ЗАВДАННЯ
        Matrix myMatrix;
        private void buttArr2_Click(object sender, EventArgs e)
        {
            myMatrix = new Matrix((int)numRows2.Value, (int)numCols2.Value);

            for (int i = 0; i < numRows2.Value; i++)
            {
                for (int j = 0; j < numCols2.Value; j++)
                {
                    object cellValue = ShowMatrix2.Rows[i].Cells[j].Value;
                    if(!double.TryParse(cellValue?.ToString(), out double val))
                    {
                        val = 0;
                    } 
                    myMatrix.SettingElement(i, j, val);
                }
            }
            txtShow2.Text = "Матриця успішно зчитана\n";
            txtShow2.Text = myMatrix.Print();
        }

        private void buttShowCol2_Click(object sender, EventArgs e)
        {
            if (myMatrix == null)
            {
                txtShow2.Text = "Спочатку введіть масив часел";
                return;
            }
            txtShow2.Text = myMatrix.GetSecondColumn();
        }

        private void buttShowRow2_Click(object sender, EventArgs e)
        {
            if (myMatrix == null)
            {
                txtShow2.Text = "Спочатку введіть масив часел";
                return;
            }
            int mIndex = (int)numSetRowM2.Value;

            txtShow2.Text = myMatrix.GetRowM(mIndex - 1);
        }

        private void numRows2_ValueChanged(object sender, EventArgs e)
        {
            ShowMatrix2.RowCount = (int)numRows2.Value;

        }

        private void numCols2_ValueChanged(object sender, EventArgs e)
        {
            ShowMatrix2.ColumnCount = (int)numCols2.Value;

        }
    }
}
