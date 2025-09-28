using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace TP5_ejercicio1
{
    public class VerificarCampos
    {
        public static bool ValidarYMarcar(TextBox textBox, Label lblError)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.CssClass = "error";
                lblError.Visible = true;
                //textBox.Style.Add("border-color", "red");
                return false;
            }
            else
            {
                //textBox.Style.Remove("border-color");
                Limpiar(textBox, lblError);
                return true;
            }
        }

        public static bool ValidarDDL(DropDownList ddl, Label lblError)
        {
            if (ddl.SelectedIndex == 0)
            {
                ddl.CssClass = "error";
                lblError.Visible = true;
                return false;
            }
            else
            {
                Limpiar(ddl, lblError);
                return true;
            }
        }

        public static void LimpiarEstilos(params TextBox[] textBoxes)
        {
            foreach (TextBox tb in textBoxes)
            {
                tb.Style.Remove("border-color");
            }
        }

        public static void Limpiar(WebControl control, Label lblError)
        {
            control.CssClass = control.CssClass.Replace("error", "").Trim();
            lblError.Visible = false;
        }
    }
}