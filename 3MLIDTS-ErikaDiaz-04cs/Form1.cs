using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //libreria para manejar archivos 
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_ErikaDiaz_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // agregra controladores de eneventos txtchanched a los campos
            txtEdad.TextChanged += Validaredad;
            txtEstatura.TextChanged += ValidarEstatura;
            txtTelefono.Leave += ValidarTelefono;
            txtNombre.TextChanged += ValidarNombre;
            txtApellido.TextChanged += ValidarApellidos;
        }
        private void ValidarNombre(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Porfavor, ingrese valores correctos para el nombre (solo letras y espacios)", "Error Nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }

        }
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }

        
        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos");
                textBox.Clear();
            }

        }

        private bool EsEdadValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
            //return false;

        }

        private void ValidarEstatura(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            if (!EsEstaturaValida(textBox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para estatura", "Error Estatura", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textBox.Clear();
            }

        }

        private bool EsEstaturaValida(string valor)
        {
            float resultado;
            return float.TryParse(valor, out resultado);
            //return false;

        }
        private void ValidarTelefono(object sender, EventArgs e)
        {



        }

        private void Validaredad(object sender, EventArgs e)
        {



        }
        private void btnBoton_Click(object sender, EventArgs e)
        {

            txtNombre.Clear();
            txtApellido.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            txtEdad.Clear();
            rbtnMas.Checked = false;
            rbtnFeme.Checked = false;
            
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
