<%@ Page Title="Noticias" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="ListadoNoticias.aspx.cs" Inherits="PeriodicoDigital.CapaPresentacion.Views.Noticias.ListadoNoticias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="contenedor-seccion">
        <h2 class="titulo-pagina">Listado de Noticias</h2>

        <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva Noticia"
            OnClick="btnNuevo_Click" CssClass="btn btn-nuevo mb-3" />

        <asp:Label ID="lblMensaje" runat="server" Visible="false" CssClass="alert d-block mb-3"></asp:Label>

        <asp:GridView ID="gvNoticias" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="NoticiaId"
            OnRowCommand="gvNoticias_RowCommand"
            CssClass="tabla-inventario"
            HeaderStyle-CssClass="tabla-header"
            RowStyle-CssClass="tabla-row"
            AlternatingRowStyle-CssClass="tabla-row-alt">
            <Columns>
                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                <asp:TemplateField HeaderText="Autor">
                    <ItemTemplate>
                        <%# Eval("Autor.Nombre") %> <%# Eval("Autor.Apellidos") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Categoría">
                    <ItemTemplate>
                        <%# Eval("Categoria.Nombre") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="FechaPublicacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
              <asp:TemplateField HeaderText="Acciones">
    <ItemTemplate>
        <asp:Button CommandName="Editar" Text="✏️ Editar"
            runat="server" CssClass="btn btn-primary btn-sm"
            CommandArgument='<%# Container.DataItemIndex %>' />
        <asp:Button CommandName="Eliminar" Text="🗑️ Eliminar"
            runat="server" CssClass="btn btn-danger btn-sm"
            CommandArgument='<%# Container.DataItemIndex %>'
            OnClientClick="return confirm('¿Desea eliminar esta noticia?');" />
    </ItemTemplate>
</asp:TemplateField>
                
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
