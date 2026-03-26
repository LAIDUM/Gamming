using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace гаммирование
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;  
            string key = textBox2.Text;   

            StringBuilder result = new StringBuilder();

            
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]))
                {
                    char resultChar;
                    int keyDigit = int.Parse(key[i % key.Length].ToString());

                    if (char.IsUpper(text[i]))
                    {
                        resultChar = (char)(((text[i] - 'A' + keyDigit) %26) +'A');
                    }
                    else 
                    {
                        resultChar = (char)(((text[i] - 'a' + keyDigit) %26) +'a');
                    }

                    result.Append(resultChar);
                }
                else
                {
                    result.Append(text[i]);
                }
            }

            textBox3.Text = result.ToString();
        }
    }
}
