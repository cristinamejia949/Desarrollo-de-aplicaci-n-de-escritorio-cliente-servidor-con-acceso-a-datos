using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaFacturacion
{
    public partial class FormPrincipal : Form
    {
       
        private string conexion = ";Database=DBFACTURAS;Trusted_Connection=True;";

        public FormPrincipal()
        {
            InitializeComponent();
            CargarDatos(); // Cargar todos los DataGridViews al iniciar
            CargarComboBoxes(); // Cargar todos los ComboBoxes al iniciar
        }

        // =====================================
        // MÉTODOS PARA CARGAR DATOS EN GRIDS
        // =====================================
        private void CargarDatos()
        {
            CargarClientes();
            CargarEmpleados();
            CargarProductos();
            CargarFacturas();
        }

        private void CargarClientes()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLCLIENTES", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewClientes.DataSource = dt;
            }
        }

        private void CargarEmpleados()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLEMPLEADO", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewEmpleados.DataSource = dt;
            }
        }

        private void CargarProductos()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLPRODUCTO", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewProductos.DataSource = dt;
            }
        }

        private void CargarFacturas()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC SpConsultaFactura", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewFacturas.DataSource = dt;
            }
        }
       
        // MÉTODOS PARA CARGAR COMBOBOXES
       
        private void CargarComboBoxes()
        {
            // Roles Empleado
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdRolEmpleado, StrDescripcion FROM TBLROLES", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboRolEmpleado.DataSource = dt;
                comboRolEmpleado.ValueMember = "IdRolEmpleado";
                comboRolEmpleado.DisplayMember = "StrDescripcion";
            }

            // Categorías Producto
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdCategoria, StrDescripcion FROM TBLCATEGORIA_PROD", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboCategoriaProducto.DataSource = dt;
                comboCategoriaProducto.ValueMember = "IdCategoria";
                comboCategoriaProducto.DisplayMember = "StrDescripcion";
            }

            // Estados Factura
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdEstadoFactura, StrDescripcion FROM TBLESTADO_FACTURA", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboEstadoFactura.DataSource = dt;
                comboEstadoFactura.ValueMember = "IdEstadoFactura";
                comboEstadoFactura.DisplayMember = "StrDescripcion";
            }

            // Clientes Factura
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdCliente, StrNombre FROM TBLCLIENTES", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboClienteFactura.DataSource = dt;
                comboClienteFactura.ValueMember = "IdCliente";
                comboClienteFactura.DisplayMember = "StrNombre";
            }

            // Empleados Factura
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdEmpleado, strNombre FROM TBLEMPLEADO", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboEmpleadoFactura.DataSource = dt;
                comboEmpleadoFactura.ValueMember = "IdEmpleado";
                comboEmpleadoFactura.DisplayMember = "strNombre";
            }
        }

        // BOTONES CRUD - CLIENTES
 
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("actualizar_Cliente", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);
                cmd.Parameters.AddWithValue("@StrNombre", txtNombreCliente.Text);
                cmd.Parameters.AddWithValue("@NumDocumento", txtDocumentoCliente.Text);
                cmd.Parameters.AddWithValue("@StrDireccion", txtDireccionCliente.Text);
                cmd.Parameters.AddWithValue("@StrTelefono", txtTelefonoCliente.Text);
                cmd.Parameters.AddWithValue("@StrEmail", txtEmailCliente.Text);
                cmd.Parameters.AddWithValue("@StrUsuarioModifica", "Usuario");
                cmd.Parameters.AddWithValue("@DtmFechaModifica", DateTime.Now);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarClientes();
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("Eliminar_Cliente", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarClientes();
        }
        // BOTONES CRUD - EMPLEADOS
     
        private void btnAgregarEmpleado_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("actualizar_Empleado", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", txtIdEmpleado.Text);
                cmd.Parameters.AddWithValue("@strNombre", txtNombreEmpleado.Text);
                cmd.Parameters.AddWithValue("@NumDocumento", txtDocumentoEmpleado.Text);
                cmd.Parameters.AddWithValue("@StrDireccion", txtDireccionEmpleado.Text);
                cmd.Parameters.AddWithValue("@StrTelefono", txtTelefonoEmpleado.Text);
                cmd.Parameters.AddWithValue("@StrEmail", txtEmailEmpleado.Text);
                cmd.Parameters.AddWithValue("@IdRolEmpleado", comboRolEmpleado.SelectedValue);
                cmd.Parameters.AddWithValue("@DtmIngreso", dtpIngresoEmpleado.Value);
                cmd.Parameters.AddWithValue("@DtmRetiro", dtpRetiroEmpleado.Value);
                cmd.Parameters.AddWithValue("@strDatosAdicionales", txtDatosAdicionalesEmpleado.Text);
                cmd.Parameters.AddWithValue("@DtmFechaModifica", DateTime.Now);
                cmd.Parameters.AddWithValue("@StrUsuarioModifico", "Usuario");

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarEmpleados();
        }

        private void btnEliminarEmpleado_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("Eliminar_Empleado", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEmpleado", txtIdEmpleado.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarEmpleados();
        }

        
        // BOTONES CRUD - PRODUCTOS
   
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("actualizar_Producto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", txtIdProducto.Text);
                cmd.Parameters.AddWithValue("@StrNombre", txtNombreProducto.Text);
                cmd.Parameters.AddWithValue("@StrCodigo", txtCodigoProducto.Text);
                cmd.Parameters.AddWithValue("@NumPrecioCompra", txtPrecioCompraProducto.Text);
                cmd.Parameters.AddWithValue("@NumPrecioVenta", txtPrecioVentaProducto.Text);
                cmd.Parameters.AddWithValue("@IdCategoria", comboCategoriaProducto.SelectedValue);
                cmd.Parameters.AddWithValue("@StrDetalle", txtDetalleProducto.Text);
                cmd.Parameters.AddWithValue("@strFoto", txtFotoProducto.Text);
                cmd.Parameters.AddWithValue("@NumStock", txtStockProducto.Text);
                cmd.Parameters.AddWithValue("@DtmFechaModifica", DateTime.Now);
                cmd.Parameters.AddWithValue("@StrUsuarioModifica", "Usuario");

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarProductos();
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("Eliminar_Producto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", txtIdProducto.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarProductos();
        }

        // BOTONES CRUD - FACTURAS
     
        private void btnAgregarFactura_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("actualizar_Factura", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdFactura", txtIdFactura.Text);
                cmd.Parameters.AddWithValue("@DtmFecha", dtpFechaFactura.Value);
                cmd.Parameters.AddWithValue("@IdCliente", comboClienteFactura.SelectedValue);
                cmd.Parameters.AddWithValue("@IdEmpleado", comboEmpleadoFactura.SelectedValue);
                cmd.Parameters.AddWithValue("@NumDescuento", txtDescuentoFactura.Text);
                cmd.Parameters.AddWithValue("@NumImpuesto", txtImpuestoFactura.Text);
                cmd.Parameters.AddWithValue("@NumValorTotal", txtTotalFactura.Text);
                cmd.Parameters.AddWithValue("@IdEstado", comboEstadoFactura.SelectedValue);
                cmd.Parameters.AddWithValue("@DtmFechaModifica", DateTime.Now);
                cmd.Parameters.AddWithValue("@StrUsuarioModifica", "Usuario");

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarFacturas();
        }

        private void btnEliminarFactura_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM TBLFACTURA WHERE IdFactura=@IdFactura", conn);
                cmd.Parameters.AddWithValue("@IdFactura", txtIdFactura.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            CargarFacturas();
        }
    }
}
