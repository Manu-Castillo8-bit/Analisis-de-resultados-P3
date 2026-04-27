using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Análisis_de_resultados
{
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;

        public Form2()
        {
            InitializeComponent();
            //Usando la clase conexión
            //Creo un nuevo objeto de tipo conexión y lo asigno  en cn
            conexion cn = new conexion();
            //Acceso a la función conec de la clase conexión
            cn.conec();
            //Agrego la variable scn a la cadena de conexión
            sCn = cn.cadena;
            //Creo la conexión  pensandole como argumento la cadena
            conn = new SqlConnection(sCn);
            //abro la conexión
            conn.Open();
        }

        //----------------------------- INSERTAR-------------------------------

        private void insertar2_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Alumno(CodigoAlumno,Nombre,Apellido,Edad, Direccion) VALUES(@Carnet,@Nombre,@Apellido,@Edad,@Direccion)";
            string sqlM = "INSERT INTO Materia(CodigoMateria,NombreMateria,UV,Prerequisitos) VALUES(@CodigoM,@NombreMateria,@UV,@Prerequisitos)";
         
            //ALUMNO
            if (radioButton1.Checked)
            {
                try
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@Carnet", SqlDbType.VarChar)).Value = textcod2.Text;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.VarChar)).Value = textnom2.Text;
                        cmd.Parameters.Add(new SqlParameter("@Apellido", SqlDbType.VarChar)).Value = textapel2.Text;
                        cmd.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.VarChar)).Value = txtDireccion2.Text;

                        if (!int.TryParse(textedad2.Text, out int edad))
                        {
                            MessageBox.Show("Edad inválida");
                            return;
                        }
                        cmd.Parameters.Add(new SqlParameter("@Edad", SqlDbType.Int)).Value = edad;

                        cmd.ExecuteNonQuery();
                    }

                    textcod2.Text = "";
                    textnom2.Text = "";
                    textapel2.Text = "";
                    textedad2.Text = "";
                    txtDireccion2.Text = "";

                    MessageBox.Show("Registro agregado");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Error SQL ({ex.Number}): {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }

            }

            //MATERIA
            if (radioButton2.Checked)
            {
                try
                {
                    using (var cmd = new SqlCommand(sqlM, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@CodigoM", SqlDbType.VarChar)).Value = txtCodMateria2.Text;
                        cmd.Parameters.Add(new SqlParameter("@NombreMateria", SqlDbType.VarChar)).Value = txtMateria2.Text;
                        cmd.Parameters.Add(new SqlParameter("@UV", SqlDbType.VarChar)).Value = txtUV2.Text;
                        cmd.Parameters.Add(new SqlParameter("@Prerequisitos", SqlDbType.VarChar)).Value = txtPrerequisitos2.Text;
                        cmd.ExecuteNonQuery();
                    }

                    txtCodMateria2.Text = "";
                    txtMateria2.Text = "";
                    txtUV2.Text = "";
                    txtPrerequisitos2.Text = "";
                    MessageBox.Show("Registro agregado");
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void buscar2_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1(); //Instanciamos un objeto de tipo
            formu1.Show();
            this.Hide(); //Ocultamos el Form2
        }

        //----------------------ELIMINAR--------------------------
        private void Eliminar_Click(object sender, EventArgs e)
        {
            //ALUMNO
            if (radioButton1.Checked)
            {

                try
                {
                    // Verificar que haya un código para eliminar
                    if (string.IsNullOrEmpty(textcod2.Text))
                    {
                        MessageBox.Show("Por favor, ingrese el código del participante a eliminar");
                        return;
                    }

                    // Confirmar la eliminación
                    DialogResult resultado = MessageBox.Show($"¿Está seguro que desea eliminar al participante con código: {textcod2.Text}?",
                                                              "Confirmar Eliminación",
                                                              MessageBoxButtons.YesNo,
                                                              MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        // Reabrir conexión si está cerrada
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        // Consulta SQL para eliminar
                        string eliminarParticipante = "DELETE FROM Alumno WHERE CodigoAlumno = @Codigo";

                        SqlCommand comandoEliminar = new SqlCommand(eliminarParticipante, conn);
                        comandoEliminar.Parameters.AddWithValue("@Codigo", textcod2.Text);

                        int filasAfectadas = comandoEliminar.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Registro eliminado correctamente");
                            // Limpiar los textbox
                            textcod2.Clear();
                            textnom2.Clear();
                            textapel2.Clear();
                            textedad2.Clear();
                            txtDireccion2.Clear();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró un participante con ese código");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }


            if (radioButton2.Checked)
            {
                try
                {
                    // Verificar que haya un código para eliminar
                    if (string.IsNullOrEmpty(txtCodMateria2.Text))
                    {
                        MessageBox.Show("Por favor, ingrese el código de la materia a eliminar");
                        return;
                    }

                    // Confirmar la eliminación
                    DialogResult resultado = MessageBox.Show($"¿Está seguro que desea eliminar la materia con código: {txtCodMateria2.Text}?",
                                                              "Confirmar Eliminación",
                                                              MessageBoxButtons.YesNo,
                                                              MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        // Reabrir conexión si está cerrada
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        // Consulta SQL para eliminar
                        string eliminarMateria = "DELETE FROM Materia WHERE CodigoMateria = @CodigoM";

                        SqlCommand comandoEliminar = new SqlCommand(eliminarMateria, conn);
                        comandoEliminar.Parameters.AddWithValue("@CodigoM", txtCodMateria2.Text);

                        int filasAfectadas = comandoEliminar.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Registro eliminado correctamente");
                            // Limpiar los textbox
                            txtCodMateria2.Clear();
                            txtMateria2.Clear();
                            txtUV2.Clear();
                            txtPrerequisitos2.Clear();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró una materia con ese código");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                // Mostrar solo los campos relacionados con Alumno
                textcod2.Enabled = true;
                textnom2.Enabled = true;
                textapel2.Enabled = true;
                textedad2.Enabled = true;
                txtDireccion2.Enabled = true;
                label1.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                label4.Visible = true;
                label5.Visible = true;


                // Ocultar los campos relacionados con Materia
                label9.Visible = false;
                label8.Visible = false;
                label7.Visible = false;
                label6.Visible = false;
                txtCodMateria2.Enabled = false;
                txtMateria2.Enabled = false;
                txtUV2.Enabled = false;
                txtPrerequisitos2.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                // Mostrar solo los campos relacionados con Materia
                txtCodMateria2.Enabled = true;
                txtMateria2.Enabled = true;
                txtUV2.Enabled = true;
                txtPrerequisitos2.Enabled = true;
                label9.Visible = true;
                label8.Visible = true;
                label7.Visible = true;
                label6.Visible = true;
                // Ocultar los campos relacionados con Alumno
                textcod2.Enabled = false;
                textnom2.Enabled = false;
                textapel2.Enabled = false;
                textedad2.Enabled = false;
                txtDireccion2.Enabled = false;
                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = false;
                label5.Visible = false; 
            }
        }
    }
}

    



