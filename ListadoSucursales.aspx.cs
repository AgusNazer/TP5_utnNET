using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP5_ejercicio1
{
    public partial class ListadoSucursales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvSucursales.DataSource = Negocio.ObtenerTodasSucursales();
                gvSucursales.DataBind();
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBusquedaId.Text.Trim()) && !int.TryParse(txtBusquedaId.Text.Trim(), out int id))
            {
                lblMensajeError.Text = "El campo de sucursal ID solo acepta carácteres numéricos.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtDesdeIdSucursal.Text.Trim()) && !int.TryParse(txtDesdeIdSucursal.Text.Trim(), out int idDesde))
            {
                lblMensajeError.Text = "El campo de desde sucursal ID solo acepta carácteres numéricos.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtHastaIdSucursal.Text.Trim()) && !int.TryParse(txtHastaIdSucursal.Text.Trim(), out int idHasta))
            {
                lblMensajeError.Text = "El campo de hasta sucursal ID solo acepta carácteres numéricos.";
                return;
            }

            Filtros filtros = new Filtros();

            if (int.TryParse(txtBusquedaId.Text.Trim(), out int idSucursal))
            {
                filtros.IdSucursal = idSucursal;
            }

            if (!string.IsNullOrEmpty(txtBusquedaProvincia.Text.Trim()))
            {
                filtros.Provincia = txtBusquedaProvincia.Text.Trim();
            }

            if (!string.IsNullOrEmpty(txtBusquedaNombre.Text.Trim()))
            {
                filtros.NombreSucursal = txtBusquedaNombre.Text.Trim();
            }

            if (int.TryParse(txtDesdeIdSucursal.Text.Trim(), out int idDesdeSuc))
            {
                filtros.IdDesde = idDesdeSuc;
            }

            if (int.TryParse(txtHastaIdSucursal.Text.Trim(), out int idHastaSuc))
            {
                filtros.IdHasta = idHastaSuc;
            }

            DataTable dataTable = Negocio.ObtenerSucursalesFiltradas(filtros);

            if (dataTable.Rows.Count == 0)
            {
                lblMensajeError.Text = "No se encontraron sucursales correspondientes al filtro.";
                gvSucursales.DataSource = null;
                gvSucursales.DataBind();
            }
            else
            {
                lblMensajeError.Text = "";
                gvSucursales.DataSource = dataTable;
                gvSucursales.DataBind();
            }
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            gvSucursales.DataSource = Negocio.ObtenerTodasSucursales();
            gvSucursales.DataBind();

            limpiarCampos();
        }

        private void limpiarCampos()
        {
            lblMensajeError.Text = string.Empty;
            txtBusquedaId.Text = string.Empty;
            txtBusquedaProvincia.Text = string.Empty;
            txtBusquedaNombre.Text = string.Empty;
            txtDesdeIdSucursal.Text = string.Empty;
            txtHastaIdSucursal.Text = string.Empty;
        }
    }
}