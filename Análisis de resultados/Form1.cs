using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;


namespace Análisis_de_resultados
{
    public partial class Form1 : Form
    {
        //Defino una variable de tipo Connection
        private SqlConnection conn1;
        //Defino una variable de tipo DataAdapter
        private SqlDataAdapter da1;
        private SqlDataAdapter daM;
        //Defino una variable de tipo DataReader
        private SqlDataReader dr1;
        //Defino una variable que contendrá la cadena de conexión
        private string sCn1;
        //Instancio una variable OleDbConnection
        private OleDbConnection cnn;

        public Form1()
        {
            InitializeComponent();
            //Instanciar cnn antes de usarla
            cnn = new OleDbConnection();
            //Línea de conexión con el servidor de la base de datos SQL por OLEDB
            cnn.ConnectionString = "Provider=SQLOLEDB; Server=DESKTOP-AMT4TK3\\SQLEXPRESS; Database=Alumno_P4; Uid=sa; Pwd=123456";
            //Ocultamos el botón modificar
            modificar1.Visible = false;
            //Conexión por medio de SQLCLIENT
            conexion cn1 = new conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();
        }


        private void buscar1_Click(object sender, EventArgs e)
        {

        }


        //----------------------------- MODIFICAR-------------------------------

        private void modificar1_Click(object sender, EventArgs e)
        {

            // Usar comando parametrizado y SqlCommand (conn1 es SqlConnection)
            string actualizar = "UPDATE Alumno SET Nombre = @Nombres, Apellido = @Apellidos, Edad = @Edad, Direccion = @Direccion WHERE CodigoAlumno = @Codigo";
            string actualizarM = "UPDATE Materia SET NombreMateria = @NombreMateria, UV = @UV, Prerequisitos = @Prerequisitos WHERE CodigoMateria = @CodigoM";

            using (SqlCommand cmd = new SqlCommand(actualizar, conn1))
            {
                cmd.Parameters.AddWithValue("@Nombres", textnom1.Text);
                cmd.Parameters.AddWithValue("@Apellidos", textapel1.Text);
                cmd.Parameters.AddWithValue("@Edad", textedad1.Text);
                cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);

                // Asegurar que la conexión esté abierta
                if (conn1.State != ConnectionState.Open)
                    conn1.Open();

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    MessageBox.Show("Registro actualizado");
                else
                    MessageBox.Show("No se actualizó ningún registro (verifique el Código).");
            }

            using (SqlCommand cmd = new SqlCommand(actualizarM, conn1))
            {
                cmd.Parameters.AddWithValue("@NombreMateria", txtMateria1.Text);
                cmd.Parameters.AddWithValue("@UV", txtUV1.Text);
                cmd.Parameters.AddWithValue("@Prerequisitos", txtPrerequisitos1.Text);
                cmd.Parameters.AddWithValue("@CodigoM", codMateria1.Text);


                // Asegurar que la conexión esté abierta
                if (conn1.State != ConnectionState.Open)
                    conn1.Open();

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    MessageBox.Show("Registro actualizado");
                else
                    MessageBox.Show("No se actualizó ningún registro (verifique el Código).");
            }

        }



        private void Reset()
        {
            textcod1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";
            txtDireccion.Text = "";
            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            txtDireccion.Visible = false;
            modificar1.Visible = false;

            Form2 formu2 = new Form2();
            //Mostramos el Form2
            formu2.Show();
            //Ocultamos el Form1
            this.Hide();
        }

        private void Regresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 formu2 = new Form2();
            formu2.Show();
        }

        //----------------------------- BUSCAR-------------------------------
        private void buscar_Click(object sender, EventArgs e)
        {
            //Mostramos los textbox ocultos
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            txtDireccion.Visible = true;
            modificar1.Visible = true;

            // Consulta parametrizada (evita inyección SQL)
            string seleccion = "SELECT Nombre, Apellido, Edad, Direccion FROM Alumno WHERE CodigoAlumno = @Codigo";
            string seleccionM = "SELECT NombreMateria, UV, Prerequisitos FROM Materia WHERE CodigoMateria = @CodigoM";

            da1 = new SqlDataAdapter(seleccion, conn1);
            daM = new SqlDataAdapter(seleccionM, conn1);



            da1.SelectCommand.Parameters.AddWithValue("@Codigo", textcod1.Text);
            daM.SelectCommand.Parameters.AddWithValue("@CodigoM", codMateria1.Text);

            if (alumno.Checked)
            {
                using (SqlDataReader reader = da1.SelectCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        textnom1.Text = reader["Nombre"]?.ToString();
                        textapel1.Text = reader["Apellido"]?.ToString();
                        textedad1.Text = reader["Edad"]?.ToString();
                        txtDireccion.Text = reader["Direccion"]?.ToString();
                        MessageBox.Show("Datos encontrados");
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron datos para el código proporcionado.");
                        // opcional: ocultar campos si no hay datos
                    }
                }
            }
            else if (materia.Checked)
            {
                using (SqlDataReader readerM = daM.SelectCommand.ExecuteReader())
                {
                    if (readerM.Read())
                    {
                        txtMateria1.Text = readerM["NombreMateria"]?.ToString();
                        txtUV1.Text = readerM["UV"]?.ToString();
                        txtPrerequisitos1.Text = readerM["Prerequisitos"]?.ToString();
                        MessageBox.Show("Datos encontrados");
                    }


                    else
                    {
                        MessageBox.Show("No se encontraron datos para el código proporcionado.");
                        // opcional: ocultar campos si no hay datos
                    }

                }
            }
            }

        private void alumno_CheckedChanged(object sender, EventArgs e)
        {
            textcod1.Enabled= true;
            textnom1.Enabled = true;
            textapel1.Enabled = true;
            textedad1.Enabled = true;
            txtDireccion.Enabled = true;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;


            label6.Visible = false;
            label7.Visible = false;
            label8.Visible= false;
            label9.Visible = false;
            codMateria1.Enabled = false;
            txtMateria1.Enabled = false;
            txtUV1.Enabled = false;
            txtPrerequisitos1.Enabled = false;
        }

        private void materia_CheckedChanged(object sender, EventArgs e)
        {
            textcod1.Enabled = false;
            textnom1.Enabled = false;
            textapel1.Enabled = false;
            textedad1.Enabled = false;
            txtDireccion.Enabled = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;

            codMateria1.Enabled = true;
            txtMateria1.Enabled = true;
            txtUV1.Enabled = true;
            txtPrerequisitos1.Enabled = true;
            label9.Visible = true;
            label8.Visible = true;

            label7.Visible = true;

            label6.Visible = true;

        }
    }
    }






