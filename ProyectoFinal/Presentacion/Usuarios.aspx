<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ProyectoFinal.Presentacion.Usuarios" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Usuarios</title>
    <link href="../css/estilos.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <nav class="barra"><span class="marca">Soporte Técnico</span><asp:Label ID="lblBienvenida" runat="server" CssClass="saludo" /><a href="Usuarios.aspx">Usuarios</a><a href="Equipos.aspx">Equipos</a><a href="Tecnicos.aspx">Técnicos</a><a href="Reparaciones.aspx">Reparaciones</a><a href="Asignaciones.aspx">Asignaciones</a><a href="DetallesReparacion.aspx">Detalles</a><asp:Button ID="btnSalir" runat="server" Text="Cerrar sesión" CssClass="btn-salir" OnClick="btnSalir_Click" /></nav>

    <div class="contenedor">
        <h2>Usuarios</h2>
        <asp:HiddenField ID="hfID" runat="server" />

        <asp:TextBox ID="txtNombre" runat="server" placeholder="Nombre" />
        <asp:TextBox ID="txtCorreo" runat="server" placeholder="Correo" />
        <asp:TextBox ID="txtTelefono" runat="server" placeholder="Teléfono" />
        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" placeholder="Contraseña" />

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
        <asp:Label ID="lblMensaje" runat="server" />

        <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false"
            DataKeyNames="UsuarioID" OnRowCommand="gvUsuarios_RowCommand">
            <Columns>
                <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo" />
                <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                <asp:ButtonField CommandName="Editar" Text="Editar" />
                <asp:ButtonField CommandName="Borrar" Text="Borrar" />
            </Columns>
        </asp:GridView>
    </div>
</form>
</body>
</html>