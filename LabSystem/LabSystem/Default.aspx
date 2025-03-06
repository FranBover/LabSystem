<%@ Page Title="Home Page" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LabSystemPP3._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   
        <asp:SqlDataSource ID="SqlVerificarVencimiento" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        UpdateCommandType="StoredProcedure" UpdateCommand="VencimientoDeProductos">
        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>
    <img src="images/labsystem.png" alt="Alternate Text" />
   
</asp:Content>



