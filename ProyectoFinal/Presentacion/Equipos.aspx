<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ProyectoFinal.Presentacion.Equipos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Equipos</title>
    <link href="../css/estilos.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <nav class="barra"><span class="marca">Soporte Técnico</span><asp:Label ID="lblBienvenida" runat="server" CssClass="saludo" /><a href="Usuarios.aspx">Usuarios</a><a href="Equipos.aspx">Equipos</a><a href="Tecnicos.aspx">Técnicos</a><a href="Reparaciones.aspx">Reparaciones</a><a href="Asignaciones.aspx">Asignaciones</a><a href="DetallesReparacion.aspx">Detalles</a><asp:Button ID="btnSalir" runat="server" Text="Cerrar sesión" CssClass="btn-salir" OnClick="btnSalir_Click" /></nav>

    <div class="contenedor">
        <h2>Equipos</h2>
        <asp:HiddenField ID="hfID" runat="server" />

        <asp:TextBox ID="txtTipo" runat="server" placeholder="Tipo de equipo" />
        <asp:TextBox ID="txtModelo" runat="server" placeholder="Modelo" />
        <asp:DropDownList ID="ddlUsuario" runat="server" />

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
        <asp:Label ID="lblMensaje" runat="server" />

        <asp:GridView ID="gvEquipos" runat="server" AutoGenerateColumns="false"
            DataKeyNames="EquipoID" OnRowCommand="gvEquipos_RowCommand">
            <Columns>
                <asp:BoundField DataField="EquipoID" HeaderText="ID" />
                <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
                <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                <asp:BoundField DataField="Nombre" HeaderText="Dueño" />
                <asp:ButtonField CommandName="Editar" Text="Editar" />
                <asp:ButtonField CommandName="Borrar" Text="Borrar" />
            </Columns>
        </asp:GridView>
    </div>
</form>
</body>
</html>