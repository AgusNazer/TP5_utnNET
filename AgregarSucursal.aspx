<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarSucursal.aspx.cs" Inherits="TP5_ejercicio1.AgregarSucursal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link rel="stylesheet" type="text/css" href="styles.css" />
    <style type="text/css">
       /* body {
            background-color: white;
        }
        .error {
            border-color: red;
        }
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 170px;
        }
        .auto-style3 {
            width: 476px;
        }
        .auto-style4 {
            width: 301px;
        }
        .auto-style5 {
            width: 4px;
        }
           /*
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <!-- Links de navegación -->
            <asp:HyperLink ID="lnkAgregar" runat="server" 
                NavigateUrl="~/AgregarSucursal.aspx">Agregar Sucursal</asp:HyperLink>
            &nbsp; | &nbsp;
            <asp:HyperLink ID="lnkListado" runat="server" 
                 NavigateUrl="~/ListadoSucursales.aspx"> Listado de Sucursales </asp:HyperLink>
            &nbsp; | &nbsp;
            <asp:HyperLink ID="lnkEliminar" runat="server" 
                NavigateUrl="~/EliminarSucursal.aspx">Eliminar Sucursal</asp:HyperLink>

            <hr />

<table class="formulario-sucursal">
    <tr>
        <td class="titulo-grupo" colspan="1" rowspan="1" style="font-size: 30px; font-weight: bold;">GRUPO N°7</td>
        <td class="espaciador" colspan="3">&nbsp;</td>
        <td>&nbsp;</td>
        <td class="espaciador-pequeno">&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <asp:GridView ID="gvSucursales" runat="server" AutoGenerateColumns="true" />

    <tr>
        <td class="subtitulo-formulario" style="font-weight: bold; font-size: 20px;">Agregar Sucursal</td>
        <td class="espaciador" colspan="3">&nbsp;</td>
        <td>&nbsp;</td>
        <td class="espaciador-pequeno">&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
    </tr>   
    <tr>
        <td class="label-campo">Nombre Sucursal:</td>
        <td class="input-campo" colspan="3">
            <asp:TextBox ID="txtNombreSucursal" runat="server"></asp:TextBox>
            <asp:Label ID="lblNombreSucursalError" Visible="false" ForeColor="red" runat="server">El nombre es inválido.</asp:Label>
            <asp:RequiredFieldValidator ID="rfvNombreSucursales" runat="server" ControlToValidate="txtNombreSucursal" ErrorMessage="Ingrese un nombre de sucursal">*</asp:RequiredFieldValidator>
        </td>
        <td>&nbsp;</td>
        <td class="espaciador-pequeno">&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="label-campo">Descripcion:</td>
        <td class="input-campo" colspan="3">
            <asp:TextBox ID="txtNombreDescripcion" runat="server" Height="40px" Width="139px"></asp:TextBox>
            <asp:Label ID="lblNombreDescripcionError" Visible="false" ForeColor="red" runat="server">La descripción es inválida.</asp:Label>
            <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txtNombreDescripcion" ErrorMessage="Ingrese una descripcion">*</asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td class="label-campo">Provincia:</td>
        <td class="input-campo" colspan="3">
            <asp:DropDownList ID="ddlProvincia" runat="server" Height="45px" Width="175px">
                <asp:ListItem>--Seleccionar--</asp:ListItem>
            </asp:DropDownList>
            <asp:Label ID="lblProvinciaError" Visible="false" ForeColor="red" runat="server">Por favor, seleccione una opción.</asp:Label>
            <asp:CompareValidator ID="cvProvincia" runat="server" ControlToValidate="ddlProvincia" ErrorMessage="Debe seleccionar una provincia" Operator="NotEqual" ValueToCompare="0">*</asp:CompareValidator>
        </td>
    </tr>
    <tr>
        <td class="label-campo">Direccion:</td>
        <td class="input-campo" colspan="3">
            <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>
            <asp:Label ID="lblDireccionError" Visible="false" ForeColor="red" runat="server">La dirección es inválida.</asp:Label>
            <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txtDireccion" ErrorMessage="Ingrese una direccion">*</asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td class="label-campo"></td>
        <td class="boton-campo">
            <asp:Button ID="btnAgregarSucursal" runat="server" Text="Guardar" OnClick="btnAgregarSucursal_Click" Height="45px" />
        </td>
    </tr>
    <tr>
        <td class="mensaje-exito">
            <asp:Label ID="lblMensaje" Visible="true" runat="server"></asp:Label>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ShowMessageBox="True" ShowSummary="False" />
        </td>
    </tr>
</table>

        </div>
    </form>
</body>
</html>
