using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CRUDPELICULAS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        System.Data.OleDb.OleDbConnection conBD = new System.Data.OleDb.OleDbConnection();
        String sAcccion = "";


        public void abrirConexion()
        {
            conBD.ConnectionString =@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\castro\Documents\Peliculas.accdb;";
            try
            {
                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de coenxion" + ex);
            }
        }

        public void cerrarConexion()
        {
          conBD.Close();
        }

        public void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            butModificacion.Enabled = false;
            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        public void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            butModificacion.Enabled = true;
            butAceptar.Enabled = false;
            butCancelar.Enabled = false;
            //Se cancela la accion al finalizar
            sAcccion = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            abrirConexion();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            cerrarConexion();
            this.Close();
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {
            sAcccion = "Consulta";
            desactivarAcciones();
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            sAcccion = "Alta";
            desactivarAcciones();
        }

        private void butBaja_Click(object sender, EventArgs e)
        {
            sAcccion = "Baja";
            desactivarAcciones();
        }

        private void butModificacion_Click(object sender, EventArgs e)
        {
            sAcccion = "Modificacion";
            desactivarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            if (sAcccion == "Consulta")
            {
                // Se chequea si hay algún código metido
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        // Se realiza la consulta
                        String sConsulta = "SELECT * FROM Peliculas WHERE Codigo=" + txtCodigo.Text;
                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                        OleDbDataReader oleDbDataReader = oleComando.ExecuteReader();

                        // Se lee el resultado para ver si hay alguno
                        if (oleDbDataReader.Read())
                        {
                            // Se modifican las cajas de texto con los datos del registro leído
                            txtTitulo.Text = Convert.ToString(oleDbDataReader["Titulo"]);
                            txtDuracion.Text = Convert.ToString(oleDbDataReader["Duración"]);
                        }
                        else
                        {
                            // Si no hay ningún registro, se indica con un mensaje
                            MessageBox.Show("El código introducido no existe");
                        }
                    }
                    else
                    {
                        // Si se ha metido un código negativo, se solicita otro
                        MessageBox.Show("Introducir un código válido antes de consultar");
                    }
                }
                catch (Exception ex)
                {
                    // Si se ha introducido un código no numérico, se solicita otro
                    MessageBox.Show("Introducir un código antes de consultar");
                }
            }
            else
            {
                if (sAcccion == "Alta")
                {
                    try
                    {
                        // Se realiza la inserción
                        String sConsulta = "INSERT INTO Peliculas (Titulo, Duracion) VALUES(\"" + txtTitulo.Text + "\"" + "," +txtDuracion.Text + ")";
                        OleDbCommand oleComando = new OleDbCommand();
                        oleComando.CommandType = CommandType.Text;
                        oleComando.CommandText = sConsulta;
                        oleComando.Connection = conBD;

                        // Se ejecuta el comando de inserción
                        oleComando.ExecuteNonQuery();

                        // Se borran las cajas de texto
                        txtCodigo.Clear();
                        txtTitulo.Clear();
                        txtDuracion.Clear();
                    }
                    catch (Exception ex)
                    {
                        // Si se ha producido un error, se muestra un mensaje
                        MessageBox.Show("Error en la inserción");
                    }
                }
                else
                {
                    if (sAcccion == "Baja")
                    {
                        try
                        {
                            // Se realiza la eliminación
                            String sConsulta = "DELETE FROM Peliculas WHERE Codigo=" + txtCodigo.Text;
                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conBD;

                            // Se ejecuta el comando de eliminación
                            oleComando.ExecuteNonQuery();

                            // Se borran las cajas de texto
                            txtCodigo.Clear();
                            txtTitulo.Clear();
                            txtDuracion.Clear();
                        }
                        catch (Exception ex)
                        {
                            // Si se ha producido un error, se muestra un mensaje
                            MessageBox.Show("Error en el borrado");
                        }
                    }
                    else // Se asume que es Modificación
                    {
                        try
                        {
                            // Se realiza la modificación
                            String sConsulta = "UPDATE Peliculas "
                                + "SET Titulo='" + txtTitulo.Text + "', "
                                + "Duracion=" + txtDuracion.Text + " "
                                + "WHERE Codigo=" + txtCodigo.Text;

                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conBD;

                            // Se ejecuta el comando de modificación
                            oleComando.ExecuteNonQuery();

                            // Se borran las cajas de texto
                            txtCodigo.Clear();
                            txtTitulo.Clear();
                            txtDuracion.Clear();
                        }
                        catch (Exception ex)
                        {
                            // Si se ha producido un error, se muestra un mensaje
                            MessageBox.Show("Error al modificar");
                        }
                    }
                }
            }

            // Se termina la acción realizada
            sAcccion = "";
            // Se activan y desactivan los botones correspondientes
            activarAcciones();
        }
    }
    
}
