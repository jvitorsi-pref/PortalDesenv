<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TutorialVideo.aspx.cs" Inherits="WebInterface.TutorialVideo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="Includes/JavaScripts/jquery.min.js"></script>
    <script>
        jQuery(function(){
            jQuery('.showSingle').click(function(){
               var target = $(this).attr('target');
                $('#div'+target).toggle('.hide');
            });
        });
    </script>

    <div class="row">
        <div class="col-100">
            <asp:Label ID="lblVideo" runat="server"></asp:Label>
        </div>
    </div>
</asp:Content>
