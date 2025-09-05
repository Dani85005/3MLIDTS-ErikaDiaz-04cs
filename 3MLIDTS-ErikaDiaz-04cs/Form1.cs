using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //libreria para manejar archivos 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_ErikaDiaz_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            txtTelefono.Clear();
            rbtnFeme.Checked = false;
            rbtnFeme.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombres = txtNombre.Text;
            string apellidos = txtApellido.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string telefono = txtTelefono.Text;
            //obtenr el gene selc
            string genero = "";
            if (rbtnMas.Checked)
            {
                genero = "Masculino";
            }
            else if (rbtnFeme.Checked)
            {
                genero = "Femenino";
            }

            if (!string.IsNullOrEmpty(txtApellido.Text) && !string.IsNullOrEmpty(txtNombre.Text) && !string.IsNullOrEmpty(txtEdad.Text) && !string.IsNullOrEmpty(txtEstatura.Text) && !string.IsNullOrEmpty(txtTelefono.Text))
            {

                //crer una cadena con los datos
                string datos = $"Nombre: {nombres}\r\n Apellidos: {apellidos}\r\n Edad: {edad} \r\n Estatura: {estatura}\r\n Telefono:{telefono}\r\n Genero: {genero}";
                //MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //guardarv datos en txt
                //string ruta = "C:/User/gbal/Documents/3MDatosAgosto2025.txt";
                string ruta = @"C:\Users\edadi\Documents\3MAgosto2025.txt";
                bool archivoexiste =  File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta , true))
                {
                    if(archivoexiste)
                    {
                        // si el archivo existe 
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ingrese valores a los textbox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
