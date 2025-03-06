<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VerServicioPendiente.aspx.cs" Inherits="LabSystemPP3.PantallaPedidoServicio.VerServicioPendiente" %>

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
            SelectCommandType="StoredProcedure" SelectCommand="SelectPedidoServicioID"
            UpdateCommandType="StoredProcedure" UpdateCommand="UpdatePedidoServicio">
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="IDPedido" Type="Int32"></asp:Parameter>
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idPedido" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="calle" Type="String"></asp:Parameter>
                <asp:Parameter Name="altura" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="titulo" Type="String"></asp:Parameter>
                <asp:Parameter Name="desc" Type="String"></asp:Parameter>
                <asp:Parameter Name="fechaSer" Type="DateTime"></asp:Parameter>
            </UpdateParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlPedidodetalle" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>"
            ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            SelectCommandType="StoredProcedure" SelectCommand="SelectDetallePedidoServicio"
            DeleteCommandType="StoredProcedure" DeleteCommand="DeleteDetallePedidoServicio"
            InsertCommandType="StoredProcedure" InsertCommand="InsertDetallePedidoServicio"
            UpdateCommandType="StoredProcedure" UpdateCommand="UpdateDetallePedidoServicio">
            <InsertParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="IdPed" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="cantidad" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idProd" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
                <asp:Parameter Name="codigo" Type="String"></asp:Parameter>
            </InsertParameters>
            <DeleteParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idDetalle" Type="Int32"></asp:Parameter>
            </DeleteParameters>
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="ID" Type="Int32"></asp:Parameter>
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idPedido" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idDetalle" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="Cantidad" Type="Int32"></asp:Parameter>
            </UpdateParameters>
        </asp:SqlDataSource>

        <div id="conteiner">
            <div class="encabezado">
                <h1><asp:Label CssClass="datosCli" ID="tipoTitulo" runat="server" Text=""></asp:Label>
                    <asp:Label CssClass="datosCli" ID="lblTitulo" runat="server" Text=""></asp:Label></h1>
            </div>
            
            <div class="datosCliente" style="display: flex; flex-direction: column">
                <h4>Datos del pedido</h4>
                <asp:Label CssClass="datosCli" ID="lblTipoServ" runat="server" Text="" Visible="false"></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblIdservicio" runat="server" Text="" Visible="false"></asp:Label>
                <asp:Label CssClass="datosCli1" ID="mostrarID" runat="server" Text="Id de pedido: "></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblIDPedido" runat="server" Text="" Visible="false"></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblDesc" runat="server" Text="Descripcion: "></asp:Label>
                <br />
                <asp:Label CssClass="datosCli1" ID="tipoPedido" runat="server" Text="Tipo: Servicio "></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblFecha" runat="server" Text="Fecha del pedido: "></asp:Label>


            </div>

            <br />
            
            <div class="datosCliente" style="display: flex; flex-direction: column">
                <h4>Datos del cliente</h4>
                <asp:Label CssClass="datosCli" ID="lblIdCli" runat="server" Text="" Visible="false"></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblNomCli" runat="server" Text="Nombre: "></asp:Label>
                <asp:Label CssClass="datosCli" ID="lblRs" runat="server" Text="Razon social: "></asp:Label>

                <asp:Label CssClass="datosCli" ID="lblCalle" runat="server" Text="Calle: "></asp:Label>

                <asp:Label CssClass="datosCli" ID="lblAltura" runat="server" Text="Altura: "></asp:Label>

            </div>
            <br />
            <br />
            <h3>
            </h3>
            <div class="grid-container">
                <asp:Label CssClass="datosCli" ID="lblProductosDCliente" runat="server" Text=" Productos del cliente"></asp:Label>

                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="GrillaProductos" CssClass="lista" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="3" OnPageIndexChanging="GrillaProductos_PageIndexChanging"
                            DataSourceID="SqlProductosCliente" DataKeyNames="ID_PRODUCTO,COD_PROD,DESCRIPCION,cantidad">
                            <Columns>
                                <asp:BoundField DataField="ID_PRODUCTO" HeaderText="ID_PRODUCTO" ReadOnly="True" InsertVisible="False"
                                    SortExpression="ID_PRODUCTO" Visible="false"></asp:BoundField>
                                <asp:BoundField DataField="COD_PROD" HeaderText="Codigo" SortExpression="COD_PROD"></asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripcion" SortExpression="DESCRIPCION"></asp:BoundField>
                                <asp:BoundField DataField="cantidad" HeaderText="Cantidad" SortExpression="cantidad"></asp:BoundField>
                            </Columns>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
            <br />
            <div class="grid-container">
            <h4>Productos para servicio</h4>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>

                        <asp:GridView ID="GrillaSeleccionados" CssClass="lista" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="2" DataKeyNames="IdProd" OnPageIndexChanging="GrillaSeleccionados_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="ID_DETALLE_PEDIDO" HeaderText="ID_DETALLE_PEDIDO" ReadOnly="True" InsertVisible="False"
                                    SortExpression="ID_DETALLE_PEDIDO" Visible="false"></asp:BoundField>
                                <asp:BoundField DataField="IdProd" HeaderText="ID_PRODUCTO" ReadOnly="True" InsertVisible="False"
                                    Visible="false" SortExpression="ID_PRODUCTO"></asp:BoundField>
                                <asp:BoundField DataField="codigo" HeaderText="Codigo" SortExpression="COD_PROD"></asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Nombre" SortExpression="DESCRIPCION"></asp:BoundField>
                                <asp:BoundField DataField="CANTIDAD" HeaderText="Cantidad" SortExpression="cantidad"></asp:BoundField>

                            </Columns>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
            <br />

            <div id="panel2">
            <h4>Fecha del servicio</h4>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="TbFecha" runat="server" Enabled="false" TextMode="Date"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
