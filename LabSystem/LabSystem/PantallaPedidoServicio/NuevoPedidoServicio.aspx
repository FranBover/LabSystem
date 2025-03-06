<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevoPedidoServicio.aspx.cs" Inherits="LabSystemPP3.PantallaPedidoServivio.NuevoPedidoServicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="nuevoPedidoServicio.css" rel="stylesheet" type="text/css" />

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:SqlDataSource ID="SqlProductosCliente" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectEquiposCliente">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idCli" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlPedido" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>"
        ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        InsertCommandType="StoredProcedure"
        InsertCommand="InsertPedidoServicio"
        OnInserted="SqlPedido_Inserted">
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idCli" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idtipo" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="calle" Type="String"></asp:Parameter>
            <asp:Parameter Name="altura" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="titulo" Type="String"></asp:Parameter>
            <asp:Parameter Name="desc" Type="String"></asp:Parameter>
            <asp:Parameter Name="fechaPed" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="fechaSer" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="idVenta" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="IDPedido" Type="Int32" Direction="Output" />
        </InsertParameters>

    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlDetallePedido" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        InsertCommandType="StoredProcedure" InsertCommand="InsertDetallePedidoServicio">
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="IdPed" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="cantidad" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idProd" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
            <asp:Parameter Name="codigo" Type="String"></asp:Parameter>
        </InsertParameters>

    </asp:SqlDataSource>


    <div id="conteiner">
        <div class="encabezado">
            <h1>Nuevo Pedido</h1>
        </div>
        
        <div class="datosCliente" style="display: flex; flex-direction: column">
            <h4>Datos del pedido</h4>
            <asp:Label CssClass="datosCli" ID="lblTipoServ" runat="server" Text="" Visible="false"></asp:Label>
            <asp:Label CssClass="datosCli" ID="lblIdservicio" runat="server" Text="" Visible="false"></asp:Label>
            <asp:Label CssClass="datosCli" ID="Label5" runat="server" Text="Titulo: "></asp:Label>
            <asp:TextBox ID="tbTitulo" runat="server"></asp:TextBox>
            <asp:Label CssClass="datosCli" ID="lblIDPedido" runat="server" Text="" Visible="false"></asp:Label>
            <asp:Label CssClass="datosCli" ID="Label6" runat="server" Text="Descripcion: "></asp:Label>
            <asp:TextBox ID="tbDesc" runat="server" TextMode="MultiLine"></asp:TextBox>
            <asp:Label CssClass="datosCli1" ID="tipoPedido" runat="server" Text="Tipo: Servicio Coorrectivo"></asp:Label>
            <div>
                <asp:Label CssClass="datosCli" ID="Label1" runat="server" Text="Fecha del pedido: "></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblFecha" runat="server" Text=""></asp:Label>
            </div>



        </div>

        <br />
        
        <div class="datosCliente" style="display: flex; flex-direction: column">
            <h4>Datos del cliente</h4>
            <asp:Label CssClass="datosCli" ID="lblIdCli" runat="server" Text="" Visible="false"></asp:Label>
            <asp:Label CssClass="datosCli" ID="lblNomCli" runat="server" Text="Nombre: "></asp:Label>
            <asp:Label CssClass="datosCli" ID="lblRs" runat="server" Text="Razon social: "></asp:Label>

            <asp:Label CssClass="datosCli" ID="Label3" runat="server" Text="Calle: "></asp:Label>
            <asp:TextBox ID="tbCalle" runat="server"></asp:TextBox>

            <asp:Label CssClass="datosCli" ID="Label4" runat="server" Text="Altura: "></asp:Label>
            <asp:TextBox ID="tbAltura" TextMode="Number" runat="server"></asp:TextBox>

        </div>
        <br />
        
        <div class="grid-container">
            <h4>Productos del cliente</h4>
            <div class="grid-nuevo-servicio">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="GrillaProductos" CssClass="lista" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="5" DataKeyNames="ID_PRODUCTO,COD_PROD,DESCRIPCION,cantidad" OnPageIndexChanging="GrillaProductos_PageIndexChanging"
                            OnSelectedIndexChanged="GrillaProductos_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="ID_PRODUCTO" HeaderText="ID_PRODUCTO" ReadOnly="True" InsertVisible="False"
                                    Visible="false" SortExpression="ID_PRODUCTO"></asp:BoundField>
                                <asp:BoundField DataField="COD_PROD" HeaderText="Codigo" SortExpression="COD_PROD"></asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Nombre" SortExpression="DESCRIPCION"></asp:BoundField>
                                <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad"></asp:BoundField>
                                <asp:TemplateField HeaderText="Seleccionar">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgSelect" runat="server" ImageUrl="~/iconos/Seleccionar.png"
                                            ToolTip="Seleccionar" CommandName="Select" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <SelectedRowStyle BackColor="#8ed3e8"></SelectedRowStyle>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <asp:UpdatePanel ID="updAgregarEq" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:Label CssClass="datosCli" ID="Label8" runat="server" Text="Cantidad: "></asp:Label>
                    <asp:TextBox ID="numberCantidad" onkeypress="return isNumberKeyPress(event)" runat="server" TextMode="Number" Enabled="false" Text="1" min="1"></asp:TextBox>
                    <asp:Button ID="btnSelectEqui" runat="server" Text="Agregar" Enabled="false" OnClick="btnSelectEqui_Click" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>

        <br />
        
        <div class="grid-container">
            <h4>Productos para servicio</h4>
            <div style="overflow: auto; border-radius: 25px;">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>

                        <asp:GridView ID="GrillaSeleccionados" CssClass="lista" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="2" DataKeyNames="ID_PRODUCTO,COD_PROD,DESCRIPCION,Cantidad" OnRowDeleting="GrillaSeleccionados_RowDeleting"
                            OnPageIndexChanging="GrillaSeleccionados_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="ID_PRODUCTO" HeaderText="ID_PRODUCTO" ReadOnly="True" InsertVisible="False"
                                    Visible="false" SortExpression="ID_PRODUCTO"></asp:BoundField>
                                <asp:BoundField DataField="COD_PROD" HeaderText="Codigo" SortExpression="COD_PROD"></asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Nombre" SortExpression="DESCRIPCION"></asp:BoundField>
                                <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="cantidad"></asp:BoundField>

                                <asp:TemplateField HeaderText="Quitar">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgdelete" runat="server" ImageUrl="~/iconos/borrarPV.png"
                                            ToolTip="Quitar" CommandName="Delete" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <SelectedRowStyle BackColor="#8ed3e8"></SelectedRowStyle>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

        </div>

        <br />
        
        <div id="panel2">
            <h4>Fecha del servicio</h4>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <asp:TextBox ID="TbFecha" runat="server" TextMode="Date"></asp:TextBox>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
        <br />
        <div class="btnAgregar1">
        <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Always" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnAgregarP" runat="server" Text="Agregar pedido" OnClick="btnAgregarP_Click" />
            </ContentTemplate>
        </asp:UpdatePanel>
       </div>
    </div>
    <script src="PedidoServicioJS.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
