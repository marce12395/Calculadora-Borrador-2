<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MAM_Calculadora.aspx.cs" Inherits="Calculadora_Borrador_2.MAM_Calculadora" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Calculadora</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <h1>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Calculadora</h1>
             
             <asp:Panel ID="Panel1" runat="server" BackColor="#00FFCC" Font-Names="Arial Black" Height="373px" style="margin-left: 201px; margin-bottom: 0px" Width="358px" Direction="LeftToRight" HorizontalAlign="Center">
                 <br />
<asp:TextBox ID="txtrespuesta" runat="server" Height="27px" ReadOnly="True" style="margin-left: 7px; margin-top: 0px;" Width="230px" OnTextChanged="txtrespuesta_TextChanged"></asp:TextBox>
<br />
                 <asp:Button ID="bsuma" runat="server" Height="45px" OnClick="bsuma_Click" Text="+" Width="45px" />
                 <asp:Button ID="bresta" runat="server" Height="45px" OnClick="bresta_Click" Text="-" Width="45px" />
                 <asp:Button ID="bmulti" runat="server" Height="45px" OnClick="bmulti_Click" Text="*" Width="45px" />
                 <asp:Button ID="bdivision" runat="server" Height="45px" OnClick="bdivision_Click" style="margin-top: 8px" Text="/" Width="45px" />
                 <asp:Button ID="raiz" runat="server" Text="√" OnClick="Raiz_Click" Height="45px" Width="45px" />
                 <br />
                 <asp:Button ID="num7" runat="server" Height="45px" OnClick="num7_Click" style="margin-top: 13px" Text="7" Width="45px" />
                 <asp:Button ID="num8" runat="server" Height="45px" OnClick="num8_Click" style="margin-top: 15px" Text="8" Width="45px" />
                 <asp:Button ID="num9" runat="server" Height="45px" OnClick="num9_Click" Text="9" Width="45px" />
                 <asp:Button ID="fibonnaci" runat="server" Text="φ" OnClick="Fibonnaci_Click" Height="45px" Width="45px" />
                 <asp:Button ID="blimpiar" runat="server" Height="45px" OnClick="blimpiar_Click" style="margin-top: 8px" Text="CE" Width="45px" />
                 <br />
                 <asp:Button ID="num4" runat="server" Height="45px" OnClick="num4_Click" style="margin-top: 13px" Text="4" Width="45px" />
                 <asp:Button ID="num5" runat="server" Height="45px" OnClick="num5_Click" style="margin-top: 15px" Text="5" Width="45px" />
                 <asp:Button ID="num6" runat="server" Height="45px" OnClick="num6_Click" Text="6" Width="45px" />
                 <asp:Button ID="factorial" runat="server" Text="!" OnClick="Factorial_Click" Height="45px" Width="45px" />
                 <asp:Button ID="borrar" runat="server" Height="45px" OnClick="borrar_Click" Text="⬅️" Width="45px" />
                 <br />
                 <asp:Button ID="num1" runat="server" Height="45px" OnClick="num1_Click" style="margin-top: 13px" Text="1" Width="45px" />
                 <asp:Button ID="num2" runat="server" Height="45px" OnClick="num2_Click" style="margin-top: 15px" Text="2" Width="45px" />
                 <asp:Button ID="num3" runat="server" Height="45px" OnClick="num3_Click" Text="3" Width="45px" />
                 <asp:Button ID="Potencia2" runat="server" Height="45px" OnClick="Potencia2_Click1" Text="^2" Width="45px" />
                 <asp:Button ID="btnPotencia3" runat="server" Text="^3" OnClick="Potencia3_Click1" Height="45px" Width="45px" />
                 <br />
                 <asp:Button ID="decimal" runat="server" Height="45px" OnClick="decimal_Click" Text="." Width="45px" />
                 <asp:Button ID="num0" runat="server" Height="45px" OnClick="num0_Click" style="margin-top: 15px" Text="0" Width="45px" />
                 <asp:Button ID="igual" runat="server" Height="45px" OnClick="igual_Click" Text="=" Width="144px" />
             </asp:Panel>
        </div>
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
