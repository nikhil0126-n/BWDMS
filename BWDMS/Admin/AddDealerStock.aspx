<%@ Page Title="Add Dealer Stock" Language="C#" MasterPageFile="~/Master/DashboardMaster.master" AutoEventWireup="true" CodeBehind="AddDealerStock.aspx.cs" Inherits="BWDMS.Admin.AddDealerStock" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Add Dealer Stock</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid py-4">
  <div class="d-flex align-items-center justify-content-between mb-4">
    <div><h2 class="mb-1">Add Dealer Stock</h2><p class="text-muted mb-0">Enter boxes; packets and pattis are calculated automatically. Stock is added to the dealer's warehouse.</p></div>
    <a href="Dealers.aspx" class="btn btn-outline-secondary"><i class="bi bi-arrow-left"></i> Back to Dealers</a>
  </div>
  <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block"></asp:Label>
  <div class="card shadow-sm">
    <div class="card-body">
      <div class="table-responsive">
      <table class="table table-sm align-middle">
        <thead>
          <tr>
            <th>Product Variant</th>
            <th style="width:150px;">Conversion</th>
            <th style="width:140px;">Boxes to Add</th>
            <th style="width:200px;">Packets / Pattis</th>
          </tr>
        </thead>
        <tbody>
          <asp:Repeater ID="rptStock" runat="server">
            <ItemTemplate>
              <asp:HiddenField ID="hdnVariantId" runat="server" Value='<%# Eval("ProductVariantId") %>' />
              <tr>
                <td><%# Eval("Label") %></td>
                <td><%# Eval("Conversion") %></td>
                <td><asp:TextBox ID="txtBox" runat="server" CssClass="form-control form-control-sm" Text="0" /></td>
                <td><%# Eval("Preview") %></td>
              </tr>
            </ItemTemplate>
          </asp:Repeater>
        </tbody>
      </table>
      </div>
      <div class="mt-3">
        <asp:Button ID="btnSave" runat="server" Text="Add Stock" CssClass="btn btn-primary" OnClick="btnSave_Click" />
      </div>
    </div>
  </div>
</div>
</asp:Content>
