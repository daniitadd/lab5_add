using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double a, b, Eps;
        int L, k, Kmax;

        double f(double x, ref int k1) // ліві частини рівнянь
        {
            switch (k1)
            {
                case 0: return x * x - 4;                          // x² - 4 = 0 → корені ±2
                case 1:
                    if (x <= 0) return double.NaN;                 // логарифм визначений тільки для x>0
                    return 3 * x - 4 * Math.Log(x) - 5;            // 3x - 4ln(x) - 5 = 0
                case 2: return Math.Cos(x) - x;              // cos(x) - x = 0
            }
            return 0;
        }

        double fp(double x, double d, ref int k1) // перша похідна (наближено)
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        double f2p(double x, double d, ref int k1) // друга похідна (наближено)
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        // ===== Метод ділення навпіл (void) =====
        void MDP(double a, double b, double Eps, ref int k1)
        {
            double c = 0, Fc;
            L = 0;
            while (b - a > Eps)
            {
                c = 0.5 * (b + a);
                L++;
                Fc = f(c, ref k1);
                if (Math.Abs(Fc) < Eps)
                {
                    textBox5.Text = c.ToString();
                    textBox6.Text = L.ToString();
                    return;
                }
                if (f(a, ref k1) * Fc > 0)
                    a = c;
                else
                    b = c;
            }
            textBox5.Text = c.ToString();
            textBox6.Text = L.ToString();
        }

        // ===== Метод Ньютона (void) =====
        void MN(double a, double b, double Eps, ref int k1, int Kmax)
        {
            double x, Dx, D;
            int i;
            L = 0;
            D = Eps / 100.0;
            x = b;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;

            for (i = 1; i <= Kmax; i++)
            {
                double denom = fp(x, D, ref k1);
                if (denom == 0)
                {
                    MessageBox.Show("Похідна = 0, ітерація зупинена.");
                    return;
                }
                Dx = f(x, ref k1) / denom;
                x -= Dx;
                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    textBox5.Text = x.ToString();
                    textBox6.Text = L.ToString();
                    return;
                }
            }
            MessageBox.Show("За задану кількість ітерацій кореня не знайдено");
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // ======= Основна кнопка "Обчислити" =======
        private void button1_Click(object sender, EventArgs e)
        {
            // Вибір рівняння
            if (comboBox2.SelectedIndex < 0)
            {
                MessageBox.Show("Оберіть рівняння!");
                return;
            }
            k = comboBox2.SelectedIndex;

            // Зчитування даних
            if (!double.TryParse(textBox1.Text, out a))
            {
                MessageBox.Show("Введіть число в textBox1");
                return;
            }
            if (!double.TryParse(textBox2.Text, out b))
            {
                MessageBox.Show("Введіть число в textBox2");
                return;
            }
            if (!double.TryParse(textBox3.Text, out Eps))
            {
                MessageBox.Show("Введіть похибку в textBox3");
                return;
            }

            if (Eps <= 0 || Eps > 1e-1)
            {
                Eps = 1e-4;
                textBox3.Text = Eps.ToString();
            }

            // Якщо метод Ньютона
            if (radioButton2.Checked)
            {
                if (!int.TryParse(textBox4.Text, out Kmax))
                {
                    MessageBox.Show("Введіть Kmax!");
                    return;
                }
            }

            // Виклик потрібного методу
            if (radioButton1.Checked)
            {
                if (f(a, ref k) * f(b, ref k) > 0)
                {
                    MessageBox.Show("Введіть правильний інтервал [a, b]!");
                    return;
                }
                MDP(a, b, Eps, ref k);
            }
            else if (radioButton2.Checked)
            {
                MN(a, b, Eps, ref k, Kmax);
            }
        }

        // ======= Кнопка "Очистити" =======
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            if (radioButton1.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
            else if (radioButton2.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }

        // ======= Кнопка "Вихід" =======
        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
            else if (radioButton2.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }
    }
}
