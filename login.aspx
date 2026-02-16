<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login_page" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Nova Gold</title>
    <style type="text/css">
body {
	background: #E2E4E8 url(images/login_backup.jpg);
	background-repeat: no-repeat;
	background-position:center top;
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
	font-family:Arial;
	font-size:12px;
}

.textbox_text
{
    outline: 0;
    font-size: 14px;
    color: #848688;
    margin: 0;
    display: block;
    border-radius: 2px;
    }

        .button_login{    cursor: pointer;
             border: 1px solid #e6c568;
    background-color: #e6c568; color: #fff; text-shadow: 0 -1px 0 rgba(0,0,0,0.3); padding: 4px 25px;}
        
        .style1
        {
            width: 10%;
            height: 602px;
        }
        .style2
        {
            width: 80%;
            height: 602px;
        }
        .style3
        {
            width: 100%;
        }
        .style6
        {
            height: 260px;
        }
        .style7
        {
            height: 42px;
        }
        
        .style8
        {
            width: 10%;
            height: 40px;
        }
        .style9
        {
            width: 80%;
            height: 40px;
        }
                /*--showPass*/
        .relative{position:relative}
        .showpass_adminpannel{
                width: 29px;
    height: 27px;
    position: absolute;
    left: 238px;
    top: 8px;
    opacity: 0;
    outline: none;
   
        }
    </style>
<script language="javascript" type="text/javascript">
    // <!CDATA[



    // ]]>
</script>

           <script type="text/javascript">

                function showpass(check_box) {
                    var spass = document.getElementById("txt_password");
                    if (check_box.checked)
                        spass.setAttribute("type", "text");
                    else
                        spass.setAttribute("type", "password");
                }
           </script>
</head>
<body>
    <form id="form1" runat="server" autocomplete="off">
        <table width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td class="style8">
                    </td>
                <td class="style9"><asp:ScriptManager id="ScriptManager1" runat="server"></asp:ScriptManager>
                    &nbsp;</td>
                <td width="22%" class="style8">
                    </td>
            </tr>
          
            <tr>
                <td class="style1">
                    </td>
                <td class="style2" 
                    style="background-position: center center; background-image: url('Images/IMG_rental/Logo_NovaGold.png'); background-repeat: no-repeat" 
                    valign="top">
                    <table class="style3">
                        <tr>
                            <td style="width: 50%">
                                &nbsp;</td>
                            <td valign="top" style="width: 50%">
                                <table cellpadding="0" cellspacing="0" class="style3">
                                    <tr>
                                        <td class="style6">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style7">
                                            <span id="Span1" class="validator1">
                                <asp:TextBox ID="txt_username" runat="server" AutoCompleteType="Disabled" 
                                                Autocomplete="off" placeholder="Username or Email" 
                                                CssClass="validate[required] textbox_text" ValidationGroup="A" 
                                                Height="26px" Width="232px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td class="style7 relative" >
                                            <asp:TextBox ID="txt_password" runat="server" placeholder="Password" 
                                                TextMode="Password" CssClass="textbox_text" ValidationGroup="A" 
                                                Height="26px" Width="232px"></asp:TextBox>
                                                <div class="icon password"></div>
                                                <input type="checkbox"  id="pass" class="showpass_adminpannel" onclick="showpass(this);" />
                                                    </td>
                                    </tr>
                                    <tr>
                                        <td class="style7" align="left">
                                            <asp:Button ID="BtnLogin" runat="server" class="green"  Text="Login" OnClick="BtnLogin_Click" ValidationGroup="A" CssClass="button_login" />
                                             <div class="alert red" id="div1" runat="server" visible="false" style="font-size: 12px;
       color: red;"><span>Invalid email or password</span></div></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="22%" class="style1">
                    </td>
            </tr>
          
            <tr>
                <td style="background-color: #e6c568; width:1000px;text-align: center;" align="center" 
                    colspan="3">
                    <table cellpadding="0" cellspacing="0" class="style3" style="height:25px">
                        <tr>
                            <td style="color:#fff; font-size:13px">
                                Designed and Hosted By <a href="http://www.inventive.in/" target="_blank" style="text-decoration:none; color:#fff">Inventive IT Services</a> . All Rights
                                Reserved</td>
                           
                        </tr>
                    </table>
                </td>
            </tr>
          
        </table>
        
      
    </form>
</body>
</html>
