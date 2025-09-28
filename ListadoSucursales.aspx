<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoSucursales.aspx.cs" Inherits="TP5_ejercicio1.ListadoSucursales" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            margin-right: 0px;
        }
        .auto-style2 {
            width: 195px;
        }
        .auto-style3 {
            width: 259px;
        }
        .auto-style4 {
            width: 111px;
        }
        .auto-style5 {
            width: 144px;
        }
        .auto-style6 {
            width: 100%;
        }
        .auto-style7 {
            width: 208px;
        }
        .auto-style8 {
            width: 229px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style6">
                <tr>
                    <td class="auto-style7">
                        <asp:HyperLink ID="hpAgregarSuc" runat="server"
                            NavigateUrl="~/AgregarSucursal.aspx" >Agregar Sucursal</asp:HyperLink>
                    </td>
                    <td class="auto-style8">
                        <asp:HyperLink ID="hpListadoSuc" runat="server"
                            NavigateUrl="~/ListadoSucursales.aspx">Listado de Sucursales</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="hpEliminarSuc" runat="server"
                             NavigateUrl="~/EliminarSucursales.aspx">Eliminar Sucursal</asp:HyperLink>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style7">&nbsp;</td>
                    <td class="auto-style8">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <br />
            <table class="auto-style1">
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style2">Búsqueda ingrese Id sucursal:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtBusquedaId" runat="server" Width="200px"></asp:TextBox>
                    </td>
                    <td class="auto-style4">
                        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" Width="75px" OnClick="btnFiltrar_Click" />
                    </td>
                    <td class="auto-style5">
                        <asp:Button ID="btnMostrarTodos" runat="server" Text="Mostrar Todos" OnClick="btnMostrarTodos_Click" />
                    </td>
                    <td>
                        <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblBusquedaProvincia" runat="server" Text="Búsqueda por provincia:"></asp:Label>
                    </td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtBusquedaProvincia" runat="server" Width="198px"></asp:TextBox>
                    </td>
                    <td class="auto-style4">
                        &nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        Busqueda por nombre:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtBusquedaNombre" runat="server" Width="193px"></asp:TextBox>
                    </td>
                    <td class="auto-style4">
                        &nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblDesdeID" runat="server" Text="Buesqueda desde el Id Sucursal"></asp:Label>
                    </td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtDesdeIdSucursal" runat="server" Width="194px"></asp:TextBox>
                    </td>
                    <td class="auto-style4">
                        &nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblHastaID" runat="server" Text="Busqueda hasta el Id Sucursal"></asp:Label>
                    </td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtHastaIdSucursal" runat="server" Width="191px"></asp:TextBox>
                    </td>
                    <td class="auto-style4">
                        &nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        &nbsp;</td>
                    <td class="auto-style3">
                        &nbsp;</td>
                    <td class="auto-style4">
                        &nbsp;</td>
                    <td colspan="2">&nbsp;</td>
                </tr>
            </table>
            <br />
            <asp:GridView ID="gvSucursales" runat="server">
            </asp:GridView>
        </div>
    </form>
</body>
</html>