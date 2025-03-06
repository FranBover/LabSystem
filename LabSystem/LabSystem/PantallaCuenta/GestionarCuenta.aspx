<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionarCuenta.aspx.cs" Inherits="LabSystemPP3.PantallaCuenta.GestionarCuenta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <link href="cuenta.css" rel="stylesheet" type="text/css" />

    <div class="contenido-central">

        <div class="encabezado">
            <h1>Gestionar cuenta</h1>
            <asp:Label ID="Label4" runat="server" CssClass="lblEncabezado" Text="Usuario: ">
                <asp:Label ID="LblUsuario" runat="server" CssClass="lbldatos-1" Text="Label"></asp:Label></asp:Label>
        </div>
        <div class="datosUsuario">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <asp:CheckBox ID="CbUsu" runat="server" CssClass="lbldatos" Text="Desea actualizar su usuario?" OnCheckedChanged="CbUsu_CheckedChanged"
                        AutoPostBack="true" /><br />
                    <asp:TextBox ID="TbUsuario" runat="server" Enabled="false"></asp:TextBox>

                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Label ID="Label1" CssClass="lbldatos" runat="server" Text="Clave: "></asp:Label>
            <asp:TextBox ID="TbContraseña" runat="server" TextMode="Password"></asp:TextBox>
            <asp:Label ID="Label2" runat="server" CssClass="lbldatos" Text="Nueva clave: "></asp:Label>
            <asp:TextBox ID="TbNuevaCont" runat="server" TextMode="Password"></asp:TextBox>
            <asp:Label ID="Label3" runat="server" CssClass="lbldatos" Text="Re-ingrese nueva clave: "></asp:Label>
            <asp:TextBox ID="TbRepetirCont" runat="server" TextMode="Password"></asp:TextBox>
            <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Always" EnableViewState="true" runat="server">
            <ContentTemplate>
                <asp:Button ID="BtnModificar" runat="server" CssClass="btnActualizar" Text="Actualizar datos" OnClick="BtnModificar_Click" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
