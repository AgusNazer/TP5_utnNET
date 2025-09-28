using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP5_ejercicio1
{
    public partial class EliminarSucursales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            if (!IsPostBack)
            {
                cargarSucursalesDDL();
            }
        }

        protected void btnEliminarPorId_Click(object sender, EventArgs e)
        {
            int numeroSucursal;

            bool esNumero = int.TryParse(txtNumeroSucursal.Text, out numeroSucursal);
            bool estaVacio = string.IsNullOrWhiteSpace(txtNumeroSucursal.Text);

            if (!esNumero || estaVacio)
            {
                lblMensaje.Text = "Por favor, ingresa solo números.";
                txtNumeroSucursal.Text = "";
                return;
            }

            int filasAfectadas = Negocio.EliminarSucursalPorId(numeroSucursal);

            if (filasAfectadas > 0)
            {
                lblMensaje.Text = "La sucursal con ID " + numeroSucursal + " fue eliminada con éxito";
            }
            else
            {
                lblMensaje.Text = "No existe una sucursal con ID " + numeroSucursal + ".";
            }

            txtNumeroSucursal.Text = "";
            cargarSucursalesDDL();
        }

        protected void btnEliminarPorNombre_Click(object sender, EventArgs e)
        {
            int idSucursal = int.Parse(ddlNombreSucursales.SelectedValue);

            if (idSucursal == 0)
            {
                lblMensaje.Text = "Debe seleccionar una sucursal";
                return;
            }

            int filasAfectadas = Negocio.EliminarSucursalPorId(idSucursal);

            if (filasAfectadas > 0)
            {
                lblMensaje.Text = "La sucursal fue eliminada con exito";

                //refrescar la lista despues de eliminar
                cargarSucursalesDDL();
            }
            else
            {
                lblMensaje.Text = "No existe la sucursal";
            }
        }

        private void cargarSucursalesDDL()
        {
            DataTable dt = Negocio.ObtenerTodasSucursales();

            ddlNombreSucursales.DataSource = dt;
            ddlNombreSucursales.DataTextField = "Nombre";
            ddlNombreSucursales.DataValueField = "Id_Sucursal";
            ddlNombreSucursales.DataBind();

            ddlNombreSucursales.Items.Insert(0, new ListItem("--Seleccionar Sucursal--", "0"));
        }
    }
}