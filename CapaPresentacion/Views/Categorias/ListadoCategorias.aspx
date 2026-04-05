<%@ Page Title="Categorías" Language="C#" 
    MasterPageFile="~/CapaPresentacion/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="ListadoCategorias.aspx.cs" 
    Inherits="PeriodicoDigital.CapaPresentacion.Views.Categorias.ListadoCategorias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">Listado de Categorías</h2>

    <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva Categoría"
        OnClick="btnNuevo_Click" CssClass="btn btn-nuevo mb-3" />

    <asp:Label ID="lblMensaje" runat="server" Visible="false" CssClass="alert d-block mb-3"></asp:Label>

    <asp:GridView ID="gvCategorias" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="CategoriaId"
        OnRowCommand="gvCategorias_RowCommand"
        CssClass="tabla-inventario"
        HeaderStyle-CssClass="tabla-header"
        RowStyle-CssClass="tabla-row"
        AlternatingRowStyle-CssClass="tabla-row-alt">
        <Columns>
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
            <asp:TemplateField HeaderText="Acciones">
                <ItemTemplate>
                    <asp:Button CommandName="Editar" Text="✏️ Editar"
                        runat="server" CssClass="btn btn-primary btn-sm"
                        CommandArgument='<%# Container.DataItemIndex %>' />
                    <asp:Button CommandName="Eliminar" Text="🗑️ Eliminar"
                        runat="server" CssClass="btn btn-danger btn-sm"
                        CommandArgument='<%# Container.DataItemIndex %>'
                        OnClientClick="return confirm('¿Desea eliminar este registro?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>