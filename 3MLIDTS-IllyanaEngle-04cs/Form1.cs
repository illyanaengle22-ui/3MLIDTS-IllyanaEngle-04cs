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

namespace _3MLIDTS_IllyanaEngle_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();    
            txtEdad.Clear();
            rbMasculino.Checked = false;
            rbFeminino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = txtNombre.Text;
            string Apellidos = txtApellidos.Text;
            string Telefono = txtTelefono.Text;
            string Estatura = txtEstatura.Text;
            string Edad = txtEdad.Text;

            //obtener el genero selecionado
            string genero = "";
            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            } else if(rbFeminino.Checked)
            {
                genero = "Femenino";
            }
            if (!string.IsNullOrEmpty(txtNombre.Text)&& !string.IsNullOrEmpty(txtApellidos.Text) && !string.IsNullOrEmpty(txtTelefono.Text)&&
                !string.IsNullOrEmpty(txtEstatura.Text) && !string.IsNullOrEmpty(txtEdad.Text))
            {
                //crear una cadena con los datos
                string datos = $"Nombre:  {Nombre}\r\nApellidos: {Apellidos}\r\nTelefono: {Telefono} \r\nEstatura: {Estatura} cm\r\nEdad: {Edad} \r\nGenero: {genero}";
                //MessageBox.Show(datos, "Informacion de Registro",MessageBoxButtons.OK, MessageBoxIcon.Information);
                //string ruta = "D:/Users/gbal/Documents/Programacion_Avanzada/3MDatosAgosto2025.txt";
                //string ruta = "D:\\Users\\Neko\\Documents\\Programacion_Avanzada\\3MDatosAgosto2025.txt";
                string ruta = @"D:\Users\Neko\Documents\Programacion_Avanzada\3MDatosAgosto2025.txt";
                bool archivoExiste = File.Exists(ruta);

                using(StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExiste)
                    {
                        //Si el archivo existe añadir un espacio en blanco
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Informacion de Registro",MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
 }
}
