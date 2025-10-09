using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //libreria para manejar archivos
using System.Text.RegularExpressions; //comaprar formatos de texto
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;   //conexion bd

namespace _3MLIDTS_IllyanaEngle_04cs
{
    public partial class Form1 : Form
    {
        string conexionSQL = "Server=localhost;Database=formulario3m;Port=3307;Uid=root;Pwd=";
        public Form1()
        {
            InitializeComponent();

            //agregar controladores de eventos TextChanged a los campos
            txtEdad.TextChanged += ValidarEdad;
            txtEstatura.TextChanged += ValidarEstatura;
            txtTelefono.Leave += ValidarTelefono;
            txtNombre.TextChanged += ValidarNombre;
            txtApellidos.TextChanged += ValidarApellidos;
        }
        private void InsertarRegistro(string nombre, string apellidos, int edad, decimal estatura, string telefono, string genero)
        {
            using (MySqlConnection conection = new MySqlConnection(conexionSQL))
            {
                conection.Open();

                string insertQuery = "INSERT INTO registros_usuario (Nombre, Apellidos, Edad, Estatura, " +
                    "Telefono, Genero) VALUES (@Nombre, @Apellidos, @Edad, @Estatura, " +
                    "@Telefono, @Genero)";

                using (MySqlCommand command = new MySqlCommand(insertQuery, conection))
                {
                    command.Parameters.AddWithValue("@Nombre", nombre);
                    command.Parameters.AddWithValue("@Apellidos", apellidos);
                    command.Parameters.AddWithValue("@Edad", edad);
                    command.Parameters.AddWithValue("@Estatura", estatura);
                    command.Parameters.AddWithValue("@Telefono", telefono);
                    command.Parameters.AddWithValue("@Genero", genero);

                    command.ExecuteNonQuery();

                }
                conection.Close();
            }
        }
        private void ValidarNombre(object sender, EventArgs e) {
            TextBox textBox = (TextBox)sender;
            if(!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores validos para el nombre","Error Nombre",MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor ingrese valores validos para los apellidos", "Error Apellido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }

        }
        private bool EsEstaturaValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
        }
        private bool EsEdadValdia(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }
        private bool EsEnteroValido10Digitos(string valor)
        {
            //long resultado;
            // return long.TryParse(valor, out resultado) && valor.Lenght == 10;
            return valor.Length == 10 && valor.All(char.IsDigit) && long.TryParse(valor,out _);
            //string formato = @"^d{10$";
            //return Regex.IsMatch(valor, formato);
        }
        private void ValidarTelefono (object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;
            if (textBox.Text.Length == 10 && EsEnteroValido10Digitos(textBox.Text))
            {
                textBox.BackColor = Color.Green;
            }
            else
            {
                textBox.BackColor = Color.Red;
                MessageBox.Show("Por favor ingrese valores validos para el telefono", "Error telefono ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            
        }
        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsEstaturaValida(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores validos para la estatura", "Error Estatura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsEdadValdia(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores validos para la edad", "Error Edad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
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
                if (archivoExiste == false)
                {
                    File.WriteAllText(ruta,datos);
                    InsertarRegistro(Nombre, Apellidos, int.Parse(Edad), decimal.Parse(Estatura), Telefono, genero);
                }
               else
                {
                    //verificar si el archivo ya existe
                    using (StreamWriter writer = new StreamWriter(ruta, true))
                    {
                        if (archivoExiste)
                        {
                            //Si el archivo existe añadir un espacio en blanco
                            writer.WriteLine();
                            //programacion de funcionalidad de insert SQL
                           /* InsertarRegistro(Nombre, Apellidos, int.Parse(Edad), decimal.Parse(Estatura), Telefono, genero);
                            MessageBox.Show("Datos Ingresados correctamente");*/
                        }
                        writer.WriteLine(datos);
                        InsertarRegistro(Nombre, Apellidos, int.Parse(Edad), decimal.Parse(Estatura), Telefono, genero);
                        MessageBox.Show("Datos Insertados en la Base da Datos \n\n" +datos, "Informacion BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        /*else
                        {
                            writer.WriteLine(datos);
                            //programacion de funcionalidad de insert SQL
                            InsertarRegistro(Nombre, Apellidos, int.Parse(Edad), decimal.Parse(Estatura), Telefono, genero);
                            MessageBox.Show("Datos ingresados correctamente");
                        }*/
                    } 
                }
                //MessageBox.Show(datos, "Informacion de Registro",MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void gbGenero_Enter(object sender, EventArgs e)
        {

        }

        private void txtEstatura_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEstatura_Click(object sender, EventArgs e)
        {

        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEdad_Click(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTelefono_Click(object sender, EventArgs e)
        {

        }

        private void txtApellidos_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblApellidos_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }
    }
}
