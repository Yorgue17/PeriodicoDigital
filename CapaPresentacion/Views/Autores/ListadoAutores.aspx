<%@ Page Title="Autores" Language="C#"  MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="ListadoAutores.aspx.cs" Inherits="PeriodicoDigital.CapaPresentacion.Views.Autores.ListadoAutores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">Listado de Autores</h2>

    <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo Autor"
        OnClick="btnNuevo_Click" CssClass="btn btn-nuevo mb-3" />

    <asp:Label ID="lblMensaje" runat="server" Visible="false" CssClass="alert d-block mb-3"></asp:Label>

    <asp:GridView ID="gvAutores" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="AutorId"
        OnRowCommand="gvAutores_RowCommand"
        CssClass="tabla-inventario"
        HeaderStyle-CssClass="tabla-header"
        RowStyle-CssClass="tabla-row"
        AlternatingRowStyle-CssClass="tabla-row-alt">
        <Columns>
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
            <asp:BoundField DataField="Correo" HeaderText="Correo" />
            <asp:BoundField DataField="Biografia" HeaderText="Biografía" />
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
