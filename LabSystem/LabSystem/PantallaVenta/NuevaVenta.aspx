<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevaVenta.aspx.cs" Inherits="LabSystemPP3.Venta.NuevaVenta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="ventas2.css" rel="stylesheet" type="text/css" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div>
        <asp:SqlDataSource ID="SqlProductos" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            SelectCommandType="StoredProcedure" SelectCommand="SelectDetallePedido">
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="ID" Type="Int32"></asp:Parameter>
            </SelectParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlMediodPago" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>" SelectCommand="SELECT ID_PAGO, DESC_MP FROM MEDIODEPAGO"></asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlFactura" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            InsertCommandType="StoredProcedure" InsertCommand="InsertFactura">
            <InsertParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="id_venta" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="ID_CLIENTE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="url_ubicacion" Type="String"></asp:Parameter>
                <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
            </InsertParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlPedidoServicio" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            InsertCommandType="StoredProcedure" InsertCommand="InsertPedidoServicio"
            SelectCommandType="StoredProcedure" SelectCommand="SelectEquipParaMantPreven"
            OnInserted="SqlPedidoServicio_Inserted">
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
                <asp:Parameter Direction="Output" Name="IDPedido" Type="Int32"></asp:Parameter>
            </InsertParameters>
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idPedidoVent" Type="Int32"></asp:Parameter>
            </SelectParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlDetallePedidoServicio" runat="server"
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

        <asp:SqlDataSource ID="SqlVenta" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>"
            ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            InsertCommandType="StoredProcedure"
            InsertCommand="InsertVenta">
            <InsertParameters>
                <asp:Parameter Name="ID_CLIENTE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="ID_PEDIDO" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="FECHA_VENTA" Type="DateTime"></asp:Parameter>
                <asp:Parameter Name="Fecha_Pago" Type="DateTime"></asp:Parameter>
                <asp:Parameter Name="fechaConfirmPago" Type="DateTime"></asp:Parameter>
                <asp:Parameter Name="ID_Pago" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="id_estado_ven" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="total" Type="Decimal"></asp:Parameter>
                <asp:Parameter Name="ID_VENTA" Type="Int32" Direction="Output"></asp:Parameter>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idemp" Type="Int32"></asp:Parameter>
            </InsertParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlEmpleado" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            SelectCommandType="StoredProcedure" SelectCommand="SelectEmpleadoVenta">
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            </SelectParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlPedidosDelCliente" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>"
            ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            UpdateCommandType="StoredProcedure" UpdateCommand="UpdateEstadoPed">
            <UpdateParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idPed" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idEstado" Type="Int32"></asp:Parameter>
            </UpdateParameters>
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="SqlInsertarMedioPago" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>"
            ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
            InsertCommandType="StoredProcedure" InsertCommand="insertFormaDePago">
            <InsertParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idVenta" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="medioPago" Type="Int32"></asp:Parameter>
            </InsertParameters>
        </asp:SqlDataSource>

    </div>
    <div class="encabezado">
        <h1>Registrar venta</h1>
    </div>
    <div class="datos-venta">
        <div>
            <h3>Detalles de la venta</h3>
            <asp:Label ID="lblIdPed" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblIdCli" runat="server" Visible="false"></asp:Label>

            <asp:Label ID="Label5" runat="server" Text="Fecha" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblFecha" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Cliente " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblNom" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label3" runat="server" Text="Razón social " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblRs" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Ambito " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblAmbito" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label6" runat="server" Text="Total pedido " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblTotalPedido" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label8" runat="server" Text="Descripcion" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblDesc" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
        </div>
        <br />

        <div id="empleadoVenta">
            <h3>Empleado de venta</h3>
            <asp:DropDownList ID="ddlEmpleado" runat="server" DataTextField="empleado" CssClass="dp" DataValueField="ID_EMPLEADO_SERVICIO" DataSourceID="SqlEmpleado"></asp:DropDownList>
        </div>

        <div class="grid-container">
            <h3>Productos</h3>
            <asp:UpdatePanel ID="UpdatePanel5" UpdateMode="Conditional" EnableViewState="true" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="GrillaProductos" CssClass="lista" runat="server" DataSourceID="SqlProductos" AutoGenerateColumns="False"
                        AllowPaging="true" PageSize="5" OnPageIndexChanging="GrillaProductos_PageIndexChanging" DataKeyNames="ID_DETALLE_PEDIDO,IdProd,ID_TIPO">
                        <Columns>
                            <asp:BoundField DataField="ID_DETALLE_PEDIDO" HeaderText="ID_DETALLE_PEDIDO" ReadOnly="True" InsertVisible="False" SortExpression="ID_DETALLE_PEDIDO" Visible="False"></asp:BoundField>
                            <asp:BoundField DataField="ID_TIPO" HeaderText="ID_TIPO" SortExpression="ID_TIPO" Visible="False"></asp:BoundField>
                            <asp:BoundField DataField="IdProd" HeaderText="IdProd" SortExpression="IdProd" Visible="False"></asp:BoundField>
                            <asp:BoundField DataField="ID_STOCK" HeaderText="ID_STOCK" ReadOnly="True" InsertVisible="False" SortExpression="ID_STOCK" Visible="False"></asp:BoundField>
                            <asp:BoundField DataField="DESCRIPCION" HeaderText="Nombre" SortExpression="DESCRIPCION"></asp:BoundField>
                            <asp:BoundField DataField="precio" HeaderText="Precio" SortExpression="precio"></asp:BoundField>
                            <asp:BoundField DataField="CANTIDAD" HeaderText="Cantidad" SortExpression="CANTIDAD"></asp:BoundField>
                            <asp:BoundField DataField="SubTotal" HeaderText="Subtotal" SortExpression="SubTotal"></asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>

        <div id="mediosPago">
            <h3>Medios de pago</h3>
            <div>
                <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Always" EnableViewState="true">
                    <ContentTemplate>
                        <asp:DropDownList ID="DropDownList1" CssClass="dp" runat="server" DataTextField="DESC_MP" DataValueField="ID_PAGO" DataSourceID="SqlMediodPago"></asp:DropDownList>
                        <asp:Button ID="BtnAgregarMedioPago" CssClass="btnAgregarFacturas" runat="server" Text="Agregar medio de pago" OnClick="BtnAgregarMedioPago_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
            <div class="grid-container">
                <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" EnableViewState="true" runat="server">
                    <ContentTemplate>

                        <asp:GridView ID="GrillaMedioPago" CssClass="lista" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="3" OnRowCommand="GrillaMedioPago_RowCommand" OnRowDeleting="GrillaMedioPago_RowDeleting" DataKeyNames="ID_PAGO,DESC_MP"
                            OnPageIndexChanging="GrillaMedioPago_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="ID_PAGO" HeaderText="ID_PAGO" ReadOnly="True" InsertVisible="False" SortExpression="ID_PAGO" Visible="False"></asp:BoundField>
                                <asp:BoundField DataField="DESC_MP" HeaderText="Medio de pago" SortExpression="medio de pago"></asp:BoundField>

                                <asp:TemplateField HeaderText="Eliminar">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="~/iconos/borrarPV.png"
                                            CommandName="Delete" ToolTip="Eliminar"
                                            CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
        <br />
        <br />
        <br />
        <br />
        <div>
            <h3>Agregar facturas</h3>
            <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Always" EnableViewState="true" runat="server">
                <ContentTemplate>
                    <asp:FileUpload ID="FileUpload1" CssClass="file-upload" runat="server" />
                    <asp:Button ID="btnSubirFacturas" CssClass="btnAgregarFacturas" runat="server" Text="Agregar facturas" OnClick="btnSubirFacturas_Click" />
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubirFacturas" />
                </Triggers>
            </asp:UpdatePanel>
        </div>

        <div class="grid-container-1">
            <h3>Facturas</h3>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:GridView ID="GrillaFacturas" runat="server" CssClass="lista" AutoGenerateColumns="False" AllowPaging="true" DataKeyNames="Url,NombreFactura"
                        OnRowCommand="GrillaFacturas_RowCommand" PageSize="3"
                        OnRowDeleting="GrillaFacturas_RowDeleting" OnPageIndexChanging="GrillaFacturas_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="Url" HeaderText="Url" ReadOnly="True" SortExpression="Url"></asp:BoundField>
                            <asp:BoundField DataField="NombreFactura" HeaderText="Nombre" ReadOnly="True" SortExpression="Nombre"></asp:BoundField>
                            <asp:TemplateField HeaderText="Ver">
                                <ItemTemplate>
                                    <asp:ImageButton ID="verFactura" runat="server" ImageUrl="~/iconos/Ver.png"
                                        ToolTip="Ver factura" CommandName="Select" CommandArgument='<%# Eval("Ver") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Eliminar">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="~/iconos/borrarPV.png"
                                        CommandName="Delete" ToolTip="Eliminar"
                                        CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Label ID="lblFacturaRepetida" runat="server" Text=""></asp:Label>
        </div>

        <div class="contenido-inferior">
            <div class="datos-registro">
                <h3>Fecha de pago</h3>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>

                        <asp:CheckBox ID="CbFecha" CssClass="lbldatos" runat="server" Text="Agregar fecha" AutoPostBack="true" Checked="false" OnCheckedChanged="CbFecha_CheckedChanged" />
                        <asp:TextBox ID="TbFecha" CssClass="textbox-fecha" runat="server" TextMode="Date" Visible="false"></asp:TextBox>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>


            <div class="section">
                <asp:UpdatePanel ID="updpLblResOpe" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="lblResultadoOperacion" runat="server" Text=""></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
        </div>

        <div>
            <!--Separe este div donde va todo lo relacionado al precio de intalacion, viatico y venta-->
            <!-- instalacion de aca -->
            <asp:UpdatePanel ID="udpCBInstalacion" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div style="display: flex;">
                        <asp:CheckBox ID="CBinstalacion" runat="server" AutoPostBack="true" OnCheckedChanged="CBinstalacion_CheckedChanged" />
                        <asp:Label ID="Label7" CssClass="datosCli" runat="server" Text="Instalacion"></asp:Label>


                    </div>
                    <asp:TextBox ID="TbInstalacion" runat="server" Text="0" Enabled="false" onkeypress="return isNumberKey(event)"></asp:TextBox>

                    <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="Coloque 0 si no se sumaran la instalacion" Text="*" ControlToValidate="TbInstalacion"
                        MinimumValue="0" MaximumValue="2147483647" Type="Integer"></asp:RangeValidator>
                    <br />

                    <asp:Button ID="btnSumarInstalacion" runat="server" Enabled="false" Text="Sumar al precio" OnClick="btnInstalacion_Click" />
                    <br />
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- a aca -->

            <!-- viatico de aca -->
            <asp:UpdatePanel ID="udpCBViatico" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div style="display: flex;">
                        <asp:CheckBox ID="CBviatico" runat="server" AutoPostBack="true" Enabled="false" OnCheckedChanged="CBviatico_CheckedChanged" />
                        <asp:Label ID="Label11" CssClass="datosCli" runat="server" Text="Viatico"></asp:Label>


                    </div>
                    <asp:TextBox ID="TbViatico" runat="server" Text="0" Enabled="false" onkeypress="return isNumberKey(event)"></asp:TextBox>

                    <asp:RangeValidator ID="RangeValidator2" runat="server" ErrorMessage="Coloque 0 si no se sumaran los viaticos" Text="*" ControlToValidate="TbViatico"
                        MinimumValue="0" MaximumValue="2147483647" Type="Integer"></asp:RangeValidator>
                    <br />

                    <asp:Button ID="btnSumar" runat="server" Enabled="false" Text="Sumar al precio" OnClick="btnSumar_Click" />
                    <br />
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- a aca -->

            <!--iva de aca-->
            <asp:UpdatePanel ID="UdpIva" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <div>
                        <asp:CheckBox ID="cbIva" AutoPostBack="true" runat="server" OnCheckedChanged="cbIva_CheckedChanged" />
                        <asp:Label ID="Label10" runat="server" Text="Iva"></asp:Label>


                    </div>
                    <asp:TextBox ID="TbIva" TextMode="Number" Text="0" Enabled="false" runat="server"></asp:TextBox>
                    <br />
                    <asp:Button ID="btnIva" runat="server" Enabled="false" Text="Agregar iva" OnClick="btnIva_Click" />
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- a aca-->

            <asp:UpdatePanel ID="udpPrecioViatico" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:Label ID="Label13" CssClass="datosCli" runat="server" Text="Total Viatico: $ "></asp:Label>
                    <asp:Label ID="LblViatico" CssClass="datosCli" runat="server" Text="0"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>

            <asp:UpdatePanel ID="udpPrecioInstalacion" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:Label ID="Label9" CssClass="datosCli" runat="server" Text="Total Instalacion: $ "></asp:Label>
                    <asp:Label ID="LblInstalacion" CssClass="datosCli" runat="server" Text="0"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>

            <asp:UpdatePanel ID="UpdPrecioIva" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:Label ID="Label21" CssClass="datosCli" runat="server" Text="Iva: $ "></asp:Label>
                    <asp:Label ID="lblIva" CssClass="datosCli" runat="server" Text="0"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>

            <div>
                <asp:Label ID="Label4" runat="server" Text="Total pedido: $" CssClass="datosCli"></asp:Label>
                <asp:Label ID="lblMostrarTotalPedido" runat="server" Text="" CssClass="datosCli"></asp:Label>
            </div>

            <asp:UpdatePanel ID="udpLblTotal" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <asp:Label ID="Label14" CssClass="datosCli" runat="server" Text="Total: $ "></asp:Label>
                    <asp:Label ID="lblTotal" CssClass="datosCli" runat="server" Text="0"></asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="boton-agregar">
                <!--el boton de agregar tambien esta aca, lo podes sacar si queres-->
                <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Always" EnableViewState="true" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnVenta" runat="server" Text="Registrar venta" OnClick="btnVenta_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
            <!--Separe este div donde va todo lo relacionado al precio de intalacion, viatico y venta-->
        </div>
    </div>
    <script src="VentasJS.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
