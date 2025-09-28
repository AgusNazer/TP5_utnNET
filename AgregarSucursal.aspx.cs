using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP5_ejercicio1
{
    public partial class AgregarSucursal : System.Web.UI.Page
    {
        private Conexion conexion = new Conexion();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

                //carga las provincias en el DDL
                string consultaSQL = "SELECT * FROM Provincia";
                DataTable provincias = conexion.EjecutarSelect(consultaSQL);
                ddlProvincia.DataSource = provincias;
                ddlProvincia.DataTextField = "DescripcionProvincia";
                ddlProvincia.DataValueField = "Id_Provincia";
                ddlProvincia.DataBind();

                ddlProvincia.Items.Insert(0, new ListItem("--Seleccionar--", "0"));
            }
        }

        protected void btnAgregarSucursal_Click(object sender, EventArgs e)
        {
            try
            {
                string consulta = "SELECT COUNT(*) FROM Sucursal WHERE NombreSucursal = @nombre ";   //busca si existe el mismo nombre

                DataTable dt = conexion.EjecutarSelect(consulta,
                    new System.Data.SqlClient.SqlParameter("@nombre", txtNombreSucursal.Text.Trim()));
                int existe = Convert.ToInt32(dt.Rows[0][0]);

                if (existe > 0)
                {
                    lblMensaje.Text = "Ya existe una sucursal con ese nombre";
                    limpiarCampos();
                    return;
                }
                // Acá hacer logica de agregar sucursal.

                string consultaSQL = "INSERT INTO Sucursal (NombreSucursal, DescripcionSucursal, DireccionSucursal, Id_ProvinciaSucursal) " +
                             "VALUES (@nombre, @descripcion, @direccion, @Provincia)";

                int filasAfectadas = conexion.EjecutarOperacion(consultaSQL,
                    new System.Data.SqlClient.SqlParameter("@nombre", txtNombreSucursal.Text.Trim()),
                    new System.Data.SqlClient.SqlParameter("@descripcion", txtNombreDescripcion.Text.Trim()),
                    new System.Data.SqlClient.SqlParameter("@direccion", txtDireccion.Text.Trim()),
                    new System.Data.SqlClient.SqlParameter("@provincia", ddlProvincia.SelectedValue));

                if (filasAfectadas > 0)
                {
                    lblMensaje.Text = "La sucursal se ha agregado con éxito";
                    limpiarCampos();
                }
                else
                {
                    lblMensaje.Text = "Ocurrió un error al agregar la sucursal.";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error en la base de datos" + ex.Message;
            }
        }

        //limpia los textBox y deja al ddl con la opcion de elegir como predeterminado
        private void limpiarCampos()
        {
            txtNombreSucursal.Text = string.Empty;
            txtNombreDescripcion.Text = string.Empty;
            ddlProvincia.ClearSelection();
            ddlProvincia.SelectedIndex = 0;
            txtDireccion.Text = string.Empty;
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListarSucursal.aspx");
        }
    }
}