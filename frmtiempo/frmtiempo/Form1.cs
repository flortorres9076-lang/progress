using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmtiempo
{
    public partial class Form1 : Form
    {
        int contador = 0;

        public Form1()
        {
            InitializeComponent();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (contador < 100)
            //{
            //  contador++;
            //txtcontador.Text = Convert.ToString(contador);
            //progressBar1.Value = contador;
            //progressBar1.Increment(1);
            //}
            //else
            //{
            //timer1.Stop();
            //}

            //segunda forma de hacerlo

            if (progressBar1.Value < 100)
            {
                progressBar1.Increment(1);
                txtcontador.Text = Convert.ToString(progressBar1.Value);
            }
            else
            {
                timer1.Stop();
            }

        }   

        

        private void btnioc_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnd_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
