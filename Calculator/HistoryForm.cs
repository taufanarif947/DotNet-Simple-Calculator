using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Calculator
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            loadhistory();
        }
        static string[] data
        {
            get
            {
                return File.ReadAllLines("h");
            }
        }
        
        public void loadhistory()
        {
            flowLayoutPanel1.Controls.Clear();
            foreach(string l in data)
            {
                if (!string.IsNullOrEmpty(l))
                {
                    string[] a = l.Split('=');
                    foreach(string bvb in a)
                    {
                        Button w = new Button();
                        w.Text = bvb;
                        w.FlatStyle = FlatStyle.Flat;
                        w.Margin = new Padding(0);
                        w.FlatAppearance.BorderSize = 0;
                        w.Width = flowLayoutPanel1.Width - 25;
                        w.Click += W_Click;
                        w.Font = new Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        flowLayoutPanel1.Controls.Add(w);
                    }
                    Label wd = new Label();
                    wd.Text = "";
                    wd.Width = flowLayoutPanel1.Width - 25;
                    flowLayoutPanel1.Controls.Add(wd);
                }
            }
        }

        private void W_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button.Text.IndexOfAny(new[] { '+', '-', '/','*' }) >= 0)
            {
                MainForm.inputTextPlus.Text = button.Text;
                
            }
            else
            {
                MainForm.inputText.Text = button.Text;
            }
            
        }
    }
}
