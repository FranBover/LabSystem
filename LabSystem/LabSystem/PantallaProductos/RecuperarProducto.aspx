<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarProducto.aspx.cs" Inherits="LabSystemPP3.PantallaProductos.RecuperarProducto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link rel="stylesheet" href="ProductoEstilos.css" />


    <!--sqldatasoruces-->

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <!--sqldatasoruce: mostrar, modificar y eliminar productos-->
    <asp:SqlDataSource ID="SqlProductos" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProductosEliminadosALL"
        InsertCommandType="StoredProcedure" InsertCommand="InsertProducto"
        DeleteCommandType="StoredProcedure" DeleteCommand="EliminarRecuperarProductos"
        UpdateCommandType="StoredProcedure" UpdateCommand="updateProductos">
        <DeleteParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="id" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="visible" Type="Int32"></asp:Parameter>
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idProv" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idTipo" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idEstado" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="codigo" Type="String"></asp:Parameter>
            <asp:Parameter Name="descripcion" Type="String"></asp:Parameter>
            <asp:Parameter Name="fechaIngreso" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="fechaVto" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="precioCompra" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="lote" Type="String"></asp:Parameter>
            <asp:Parameter Name="cantidad" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="cantidadMin" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="precioVentaPub" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="precioVentaPriv" Type="Decimal"></asp:Parameter>
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>

        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="id" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idProv" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="codigo" Type="String"></asp:Parameter>
            <asp:Parameter Name="descripcion" Type="String"></asp:Parameter>
            <asp:Parameter Name="precioCompra" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="lote" Type="String"></asp:Parameter>
            <asp:Parameter Name="cantidad" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="cantidadMin" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="preVentPub" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="preVentPriv" Type="Decimal"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>

    <!--sqldatasoruce: busca el producto por nombre o codigo-->
    <asp:SqlDataSource ID="SqlBuscarproductoNom" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProductosEliminados">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nom" Type="String"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlBuscarproductoCod" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProductosCodEliminados">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="cod" Type="String"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlBuscarProv" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProveedor"
        UpdateCommandType="StoredProcedure" UpdateCommand="UpdatePorcentajePrecioCompra">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idProv" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="sumOResta" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="precio" Type="Int32"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>

    <!--sqldatasoruce: mostrar el tipo de productos y los proveedores (ventana de modificar producto) y de insert en la ventana modal -->
    <asp:SqlDataSource ID="SqlTipoProductos" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectTipoProducto">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlmodificarProductoProveedor" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProveedorConProducto">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlInsertarProductoProveedor" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectProveedorALL">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>





    <div class="contenido-central">

        <div id="encabezado">
            <h1>Productos eliminados </h1>
        </div>
        <!-- Barra de búsqueda -->
        <div class="search-bar">
            <asp:TextBox CssClass="Inp" ID="txtBuscar" runat="server" onkeypress="Buscar(event)" placeholder="Ingrese Descripción de Producto"></asp:TextBox>
            <asp:Button CssClass="search-button" ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
        </div>

        <div>
            <asp:RadioButton ID="RbBuscDesc" runat="server" Text="Descripción" ForeColor="Black" Checked="true" GroupName="Busqueda" />
            <asp:RadioButton ID="RbBuscCod" runat="server" Text="Codigo" ForeColor="Black" GroupName="Busqueda" />
        </div>

        <div class="grid-container">
            <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="Grilla" CssClass="lista" runat="server" OnRowCommand="Grilla_RowCommand" AutoGenerateColumns="False"
                        DataKeyNames="ID_PRODUCTO,ID_PROV,IdEstado,ID_TIPO,PRECIO_COMPRA,PrecioVentaPub,PrecioVentaPriv"
                        AllowPaging="true" PageSize="5" OnPageIndexChanging="Grilla_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="ID_PRODUCTO" HeaderText="ID_PRODUCTO" ReadOnly="True" InsertVisible="False" SortExpression="ID_PRODUCTO" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="ID_PROV" HeaderText="ID_PROV" ReadOnly="True" InsertVisible="False" SortExpression="ID_PROV" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="COD_PROD" HeaderText="Codigo" SortExpression="COD_PROD"></asp:BoundField>
                            <asp:BoundField DataField="LOTE" HeaderText="Lote" InsertVisible="False" SortExpression="LOTE" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripción" SortExpression="DESCRIPCION"></asp:BoundField>
                            <asp:BoundField DataField="DESC" HeaderText="Producto" SortExpression="DESC"></asp:BoundField>
                            <asp:BoundField DataField="NOMBRE_PROV" HeaderText="Proveedor" SortExpression="NOMBRE_PROV" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="FECHA_INGRESO" DataFormatString="{0:dd-MM-yyyy}" InsertVisible="False" HeaderText="Ingreso" SortExpression="FECHA_INGRESO"></asp:BoundField>
                            <asp:BoundField DataField="FECHA_VTO" DataFormatString="{0:dd-MM-yyyy}" HeaderText="Vencimiento" SortExpression="FECHA_VTO"></asp:BoundField>
                            <asp:BoundField DataField="DescEstado" HeaderText="Estado" Visible="false" SortExpression="DescEstado"></asp:BoundField>
                            <asp:BoundField DataField="PRECIO_COMPRA" HeaderText="Precio de Compra" SortExpression="PRECIO_COMPRA"></asp:BoundField>
                            <asp:BoundField DataField="PrecioVentaPub" HeaderText="Precio Clientes Publicos" SortExpression="PrecioVentaPub"></asp:BoundField>
                            <asp:BoundField DataField="PrecioVentaPriv" HeaderText="Precio Clientes Privados" SortExpression="PrecioVentaPriv"></asp:BoundField>
                            <asp:BoundField DataField="CANTIDAD" HeaderText="Cantidad" SortExpression="CANTIDAD"></asp:BoundField>
                            <asp:BoundField DataField="CANTIDAD_MIN" HeaderText="Cantidad minima" InsertVisible="False" SortExpression="CANTIDAD_MIN" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="IdEstado" HeaderText="IdEstado" SortExpression="IdEstado" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="ID_TIPO" HeaderText="ID_TIPO" SortExpression="ID_TIPO" Visible="false"></asp:BoundField>


                            <asp:TemplateField HeaderText="Recuperar">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgRecuperar" runat="server" ImageUrl="~/iconos/descargar.png"
                                        CommandName="Recuperar" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' ToolTip="Recuperar" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <SelectedRowStyle BackColor="#8ed3e8"></SelectedRowStyle>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </div>

    <script src="ProductoJS.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
