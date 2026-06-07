using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(textnota1.Text);//estamos guardando una variable utilizando nuestro TextBox
            byte nota2 = byte.Parse(textnota2.Text);//estamos guardando una variable utilizando nuestro TextBox
            byte nota3 = byte.Parse(textnota3.Text);//estamos guardando una variable utilizando nuestro TextBox 
            float Promedio = ((nota1 + nota2 + nota3) / 3);//esta es la formula de nuestro promedio 
            MessageBox.Show("El resultado es" + Promedio);//mostramos el resultado en la pantalla 
        }
    }
}
