<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Listado.aspx.cs" Inherits="PeriodicoDigital.CapaPresentacion.Views.Listado" Culture="es-ES" UICulture="es-ES" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Listado de Noticias</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Listado de Noticias</h2>

        <asp:GridView ID="gvNoticias" runat="server" AutoGenerateColumns="true">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:BoundField DataField="Autor.Nombre" HeaderText="Autor" />
                <asp:BoundField DataField="Categoria.Nombre" HeaderText="Categoría" />
                <asp:BoundField DataField="FechaPublicacion" HeaderText="Fecha" />
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
