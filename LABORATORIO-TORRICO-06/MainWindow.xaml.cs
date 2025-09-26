using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LABORATORIO_TORRICO_06
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Cadena de conexión a la base de datos
        private readonly string connectionString = "Data Source=LAB1502-007\\SQLEXPRESS;Initial Catalog=Neptuno;Integrated Security=True;TrustServerCertificate=True";
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Cargar la lista de clientes al iniciar la aplicación
            ListarClientes();
        }

        #region Métodos CRUD

        // Listar todos los clientes
        private void ListarClientes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Clientes";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dgClientes.ItemsSource = dataTable.DefaultView;
                }

                MostrarMensaje("Clientes cargados correctamente.", "Información", MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al listar clientes: {ex.Message}", "Error", MessageBoxImage.Error);
            }
        }

        // Insertar un nuevo cliente
        private void InsertarCliente()
        {
            try
            {
                // Validar que los campos obligatorios no estén vacíos
                if (string.IsNullOrWhiteSpace(txtIdCliente.Text) || string.IsNullOrWhiteSpace(txtNombreCompania.Text))
                {
                    MostrarMensaje("El ID Cliente y el Nombre de la Compañía son obligatorios.", "Advertencia", MessageBoxImage.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Clientes (idCliente, NombreCompañia, NombreContacto, CargoContacto, Direccion, Ciudad) 
                                    VALUES (@IdCliente, @NombreCompania, @NombreContacto, @CargoContacto, @Direccion, @Ciudad)";
                    
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text.Trim());
                    command.Parameters.AddWithValue("@NombreCompania", txtNombreCompania.Text.Trim());
                    command.Parameters.AddWithValue("@NombreContacto", string.IsNullOrWhiteSpace(txtNombreContacto.Text) ? DBNull.Value : (object)txtNombreContacto.Text.Trim());
                    command.Parameters.AddWithValue("@CargoContacto", string.IsNullOrWhiteSpace(txtCargoContacto.Text) ? DBNull.Value : (object)txtCargoContacto.Text.Trim());
                    command.Parameters.AddWithValue("@Direccion", string.IsNullOrWhiteSpace(txtDireccion.Text) ? DBNull.Value : (object)txtDireccion.Text.Trim());
                    command.Parameters.AddWithValue("@Ciudad", string.IsNullOrWhiteSpace(txtCiudad.Text) ? DBNull.Value : (object)txtCiudad.Text.Trim());

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MostrarMensaje("Cliente agregado correctamente.", "Éxito", MessageBoxImage.Information);
                        LimpiarFormulario();
                        ListarClientes();
                    }
                    else
                    {
                        MostrarMensaje("No se pudo agregar el cliente.", "Error", MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al insertar cliente: {ex.Message}", "Error", MessageBoxImage.Error);
            }
        }

        // Actualizar un cliente existente
        private void ActualizarCliente()
        {
            try
            {
                // Validar que los campos obligatorios no estén vacíos
                if (string.IsNullOrWhiteSpace(txtIdCliente.Text) || string.IsNullOrWhiteSpace(txtNombreCompania.Text))
                {
                    MostrarMensaje("El ID Cliente y el Nombre de la Compañía son obligatorios.", "Advertencia", MessageBoxImage.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Clientes 
                                    SET NombreCompañia = @NombreCompania, 
                                        NombreContacto = @NombreContacto, 
                                        CargoContacto = @CargoContacto, 
                                        Direccion = @Direccion, 
                                        Ciudad = @Ciudad
                                    WHERE idCliente = @IdCliente";
                    
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text.Trim());
                    command.Parameters.AddWithValue("@NombreCompania", txtNombreCompania.Text.Trim());
                    command.Parameters.AddWithValue("@NombreContacto", string.IsNullOrWhiteSpace(txtNombreContacto.Text) ? DBNull.Value : (object)txtNombreContacto.Text.Trim());
                    command.Parameters.AddWithValue("@CargoContacto", string.IsNullOrWhiteSpace(txtCargoContacto.Text) ? DBNull.Value : (object)txtCargoContacto.Text.Trim());
                    command.Parameters.AddWithValue("@Direccion", string.IsNullOrWhiteSpace(txtDireccion.Text) ? DBNull.Value : (object)txtDireccion.Text.Trim());
                    command.Parameters.AddWithValue("@Ciudad", string.IsNullOrWhiteSpace(txtCiudad.Text) ? DBNull.Value : (object)txtCiudad.Text.Trim());

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MostrarMensaje("Cliente actualizado correctamente.", "Éxito", MessageBoxImage.Information);
                        LimpiarFormulario();
                        ListarClientes();
                    }
                    else
                    {
                        MostrarMensaje("No se encontró el cliente con el ID especificado.", "Advertencia", MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al actualizar cliente: {ex.Message}", "Error", MessageBoxImage.Error);
            }
        }

        // Eliminar un cliente
        private void EliminarCliente()
        {
            try
            {
                // Validar que se haya especificado un ID de cliente
                if (string.IsNullOrWhiteSpace(txtIdCliente.Text))
                {
                    MostrarMensaje("Debe especificar el ID del cliente a eliminar.", "Advertencia", MessageBoxImage.Warning);
                    return;
                }

                // Pedir confirmación antes de eliminar
                MessageBoxResult result = MessageBox.Show($"¿Está seguro que desea eliminar el cliente con ID {txtIdCliente.Text}?", 
                                                        "Confirmar Eliminación", 
                                                        MessageBoxButton.YesNo, 
                                                        MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Clientes WHERE idCliente = @IdCliente";
                        
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text.Trim());

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MostrarMensaje("Cliente eliminado correctamente.", "Éxito", MessageBoxImage.Information);
                            LimpiarFormulario();
                            ListarClientes();
                        }
                        else
                        {
                            MostrarMensaje("No se encontró el cliente con el ID especificado.", "Advertencia", MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al eliminar cliente: {ex.Message}", "Error", MessageBoxImage.Error);
            }
        }

        #endregion

        #region Eventos de UI

        // Evento del botón Agregar
        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            InsertarCliente();
        }

        // Evento del botón Actualizar
        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            ActualizarCliente();
        }

        // Evento del botón Eliminar
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            EliminarCliente();
        }

        // Evento del botón Listar
        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            ListarClientes();
        }

        // Evento del botón Limpiar
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        // Evento de selección en el DataGrid
        private void dgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgClientes.SelectedItem;
                
                txtIdCliente.Text = row["idCliente"].ToString();
                txtNombreCompania.Text = row["NombreCompañia"].ToString();
                txtNombreContacto.Text = row["NombreContacto"] != DBNull.Value ? row["NombreContacto"].ToString() : string.Empty;
                txtCargoContacto.Text = row["CargoContacto"] != DBNull.Value ? row["CargoContacto"].ToString() : string.Empty;
                txtDireccion.Text = row["Direccion"] != DBNull.Value ? row["Direccion"].ToString() : string.Empty;
                txtCiudad.Text = row["Ciudad"] != DBNull.Value ? row["Ciudad"].ToString() : string.Empty;
            }
        }

        #endregion

        #region Métodos auxiliares

        // Método para mostrar mensajes al usuario
        private void MostrarMensaje(string mensaje, string titulo, MessageBoxImage icono)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, icono);
        }

        // Método para limpiar el formulario
        private void LimpiarFormulario()
        {
            txtIdCliente.Text = string.Empty;
            txtNombreCompania.Text = string.Empty;
            txtNombreContacto.Text = string.Empty;
            txtCargoContacto.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtCiudad.Text = string.Empty;
            dgClientes.SelectedItem = null;
        }

        #endregion
    }
}