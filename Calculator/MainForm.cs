using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.IO;

namespace Calculator
{
    public partial class MainForm : Form
    {
        public static TextBox inputText;
        public static TextBox inputTextPlus;
        public MainForm()
        {
            InitializeComponent();
            inputText = textBox3;
            inputTextPlus = textBox1;
        }

        private void numClick(object sender, EventArgs e)
        {
            Button T = sender as Button;
            addnum(T.Text);
        }
        public void addnum(string a)
        {
            if (textBox3.Text == "0")
            {
                textBox3.Text = a;
            }
            else
            { 
                textBox3.Text += a;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if(textBox3.Text == "")
            {
                textBox3.Text = "0";
            }
            if (textBox3.Text == "0") 
            {
                button3.Enabled = false;
                button17.Enabled = false;
            }
            else
            {
                button3.Enabled = true;
                button17.Enabled = true;
                if(textBox1.Text != "")
                {
                    calculate();
                }
            }
        }
        void calculate()
        {
            string apb = textBox1.Text + textBox3.Text;
            var table = new DataTable();
            double result = Convert.ToDouble(table.Compute(apb, ""));
            textBox2.Text = result.ToString();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (!textBox3.Text.Contains('.'))
            {
                textBox3.Text += ".";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(textBox3.Text != "0")
            {
                textBox3.Text = textBox3.Text.Substring(0, textBox3.Text.Length - 1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "0";
        }

        private void OPClk(object sender, EventArgs e)
        {
            Button OP = sender as Button;
            if(textBox3.Text != "0")
            {
                textBox1.Text += textBox3.Text + OP.Text;
                textBox3.Text = "0";
            }
            else
            {
                if (textBox1.Text != "")
                {
                    textBox1.Text = textBox1.Text.Substring(0,textBox1.Text.Length - 1) + OP.Text;
                }
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                if(textBox3.Text != "0")
                {
                    savetohistory(textBox1.Text + textBox3.Text + "=" + textBox2.Text +"\r\n");
                }
                else
                {
                    if (!"-+/*".Contains(textBox1.Text.Last()))
                    {
                        savetohistory(textBox1.Text + "=" + textBox2.Text + "\r\n");
                    }
                    else
                    {
                        savetohistory(textBox1.Text.Substring(0, textBox1.Text.Length - 1) + "=" + textBox2.Text + "\r\n");
                    }
                }
                textBox3.Text = textBox2.Text;
                textBox1.Text = "";
                textBox2.Text = "";
            }
        }
        void savetohistory(string a)
        {
            if (File.Exists("h"))
            {
                File.AppendAllText("h", a);
            }
            else
            {
                File.WriteAllText("h", a);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HistoryForm w = new HistoryForm();
            w.Location = new Point(this.Location.X + this.Width, this.Location.Y);
            w.Show();
        }
    }
}
