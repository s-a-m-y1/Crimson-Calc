using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
  
    public partial class Screen_Show : Form
    {
        decimal _Number1 = 0;
        decimal _Number2 = 0;
        decimal _Result = 0;
        enum EN_operation { Plus, Minus, Multiplied, Divided };
        EN_operation SUB;

        public Screen_Show()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Time.Text = DateTime.Now.ToString("HH:mm");
        }

        private void Screen_Show_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e) 
        {
            textBox1.Clear();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                _Number2 = decimal.Parse(textBox1.Text);
            }
             
            switch (SUB)
            {

             case EN_operation.Plus:
                
                 _Result = _Number1 + _Number2;
                       break;
                
             case EN_operation.Minus:
                    
                      _Result = _Number1 - _Number2;
                       break;


                case EN_operation.Divided:
                   if (_Number2 != 0)
                    {
                        _Result = _Number1 / _Number2;
                    }
                    else
                    {
                        MessageBox.Show("Error" ,"Ya KOKO ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _Result = 0;
                        return;
                    }
                    break;

                case EN_operation.Multiplied:

                    _Result = _Number1 * _Number2;
                    break;
                default:
                    break;
            }

            textBox1.Text = _Result.ToString();

        }

        private void button13_Click(object sender, EventArgs e)
        {
            _Number1 = decimal.Parse( textBox1.Text );
            
            SUB = EN_operation.Divided;
            textBox1.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button16_Click(object sender, EventArgs e)
        {
          
            _Number1 = decimal.Parse(textBox1.Text);
          
            SUB = EN_operation.Plus;
            textBox1.Clear();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            _Number1 = decimal.Parse(textBox1.Text);

            SUB = EN_operation.Minus;
            textBox1.Clear();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            
            _Number1 = decimal.Parse(textBox1.Text);

            SUB = EN_operation.Multiplied;
            textBox1.Clear();
        }
    }
}
