using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3_Ödevv
{
    public partial class HesapMakinesi : Form
    {

        TextBox sonSecilenKutu;

        string islem = "";
     

        public HesapMakinesi()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "1";
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "2";
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "3";
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
                sonSecilenKutu.Text += "4";
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "5";
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
                sonSecilenKutu.Text += "6";
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "7";
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "8";
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
           
                sonSecilenKutu.Text += "9";
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            
                islem = "+";
               
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            
                islem = "-";
              
        }

        private void button12_Click(object sender, EventArgs e)
        {
            
                islem = "*";
                
        }

        private void button13_Click(object sender, EventArgs e)
        {
           
                islem = "/";
               
           
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "" && textBox1.Text != "")
            {

                double sayi1 = Convert.ToDouble(textBox1.Text);
                double sayi2 = Convert.ToDouble(textBox2.Text);

               
                double sonuc = 0;

                if (islem == "+") sonuc = sayi1 + sayi2;
                else if (islem == "-") sonuc = sayi1 - sayi2;
                else if (islem == "*") sonuc = sayi1 * sayi2;
                else if (islem == "/") sonuc = sayi1 / sayi2;

                MessageBox.Show("Sonuç: " + sonuc);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        

        private void Kutu1(object sender, EventArgs e)
        {
            sonSecilenKutu = textBox1;
        }

        private void Kutu2(object sender, EventArgs e)
        {
            sonSecilenKutu = textBox2;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            sonSecilenKutu.Text += ",";
        }
    }
}
