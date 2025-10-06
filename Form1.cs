using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)

        {

        }

        private void button2_Click(object sender, EventArgs e)

        {
            string s1 = textBox1.Text;
            string s2 = textBox2.Text;

            int pos = s1.IndexOf(s2);

            if (pos != -1)
            {
                s1 = s1.Remove(pos, s2.Length);
                textBoxResult.Text = "Новий рядок: " + s1;
            }
            else
            {
                textBoxResult.Text = "Підрядок не знайдено.";
            }
        }


        private void button1_Click(object sender, EventArgs e)

        {
            string s = textBox1.Text;
            int count = 0;

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] >= '0' && s[i] <= '9')
                    count++;
            }

            textBoxResult.Text = "Кількість цифр у рядку: " + count.ToString();
        }


        private void button3_Click(object sender, EventArgs e)

        {
            string sentence = textBox1.Text;
            string word = textBox3.Text;

            string[] words = sentence.Split(' ');

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i] != word)
                    result.Append(words[i] + " ");
            }

            textBoxResult.Text = "Результат: " + result.ToString().Trim();
        }


        private void button4_Click(object sender, EventArgs e)

        {
            string sentence = textBox1.Text;
            string[] words = sentence.Split(' ');

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                if ((i + 1) % 2 == 0)
                    result.Append(words[i] + "! ");
                else
                    result.Append(words[i] + "? ");
            }

            textBoxResult.Text = "Результат: " + result.ToString().Trim();
        }

    }

}





