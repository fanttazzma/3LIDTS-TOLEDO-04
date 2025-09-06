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

namespace _3LIDTS_TOLEDO_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;

        }

        private void lbEstatus_Click(object sender, EventArgs e)
        {

        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            String nombre = tbNombre.Text;
            String apellido = tbApellido.Text;
            String edad = tbEdad.Text;
            String estatura = tbEstatura.Text;
            String telefono = tbTelefono.Text;
            String genero = "";
            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            string datos = $"Nombre : {nombre}\n\rApellidos: {apellido}\r\n" +
                $"Telefono : {telefono}\r\nEstatura : {estatura}\r\n" +
                $"Edad : {edad} \r\nGenero : {genero}\r\n";
            string ruta = "C:\\Users\\fantt\\Downloads\\3OLIDTS.text";

            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                {
                    writer.WriteLine();

                }
                writer.WriteLine(datos);

            }
            MessageBox.Show(datos, "Valores ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
