<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default2.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="Default2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Nova Gold</title>
    <%--<link rel="icon" href="../Images/IMG_rental/odeloginlogo.png" type="image/gif" sizes="16x16">--%>
    <link href="../css/bootstrap.min.css" rel="stylesheet">
    <link href="../CSS/krishanmurari.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/tiny-scrollbar.js"></script>
    <script type="text/javascript" src="../js4/html5-trunk.js"></script>
    <link href="../icomoon/style.css" rel="stylesheet" />
    <!-- NVD graphs css -->
    <link href="../css/nvd-charts.css" rel="stylesheet" />
    <!-- Bootstrap css -->
    <link href="../css/main-new.css" rel="stylesheet" />
    <style type="text/css">
        .overflow {overflow-y:scroll;overflow-x:hidden;height:410px; }
.overflowlink {overflow-y:scroll;overflow-x:hidden;height:105px; }
.style-2::-webkit-scrollbar-track
{
	-webkit-box-shadow: inset 0 0 6px rgba(0,0,0,0.3);
	border-radius: 4px;
	background-color: #fefefe;
}

.style-2::-webkit-scrollbar
{
	width: 6px;
	background-color: #fefefe;
}

.style-2::-webkit-scrollbar-thumb
{
	border-radius: 4px;
	-webkit-box-shadow: inset 0 0 6px rgba(0,0,0,.3);
	    background-color: #e6c568;
}

        </style>
</head>
<body style="background-repeat: repeat;" valign="top" class="overflow style-2">
    <form id="form1" runat="server" style="">
     <header>
    <table width="100%" border="0" cellpadding="0" cellspacing="0">
        <tr>
            <td rowspan="2" style="width: 25%; padding-top: 5px; padding-bottom: 5px; padding-left: 0px">
               <img src="../Images/IMG_rental/odeloginlogo.png" />
            </td>
            <td align="right" style="vertical-align: top; width: 837px;">
            </td>
            <td align="right" width="15%" style="padding-right: 7px;">
                <ul class="nav navbar-nav">
                    <li class="dropdown"><a href="#" class="dropdown-toggle" data-toggle="dropdown">
                        <asp:Image ID="Imageuser1" Style="height: 80px; width: 100px" runat="server" /></a>
                        <ul class="dropdown-menu">
                            <li>
                                <table cellpadding="0" cellspacing="0" class="imp-messages">
                                    <tr>
                                        <td style="width: 20%">
                                            <%--  <img src="../Images/drop_img.png" />--%>
                                            <asp:Image ID="ImageUser" Style="height: 58px; width: 58px" runat="server" />
                                        </td>
                                        <td style="width: 80%; padding-left: 15px">
                                            <table cellpadding="0" cellspacing="0" class="imp-messages">
                                                <tr>
                                                    <td style="font-size: 17px;">
                                                        <asp:Label ID="lblWelcome" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblemail" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblmobile" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                            <tr>
                                                <td colspan="2" style="height: 5px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="background-color: #EFEFEF; border-top: solid 1px #ccc; padding: 5px">
                                                    <input type="button" id="btnsign" class="btn_submit" value="Sign Out" onclick="javascript:logout();"
                                                        style="float: right" />
                                                </td>
                                            </tr>
                                </table>
                            </li>
                        </ul>
                    </li>
                </ul>
            </td>
        </tr>
    </table>
    </header>
    <div class="container-fluid">
        <div class="left-sidebar hidden-tablet hidden-phone">
            <asp:HiddenField ID="HiddenField1" runat="server" />
            <div class="content">
            <div class="menu-first-child">Quick Links
            
            </div>
            <div id="accordion1" class="accordion no-margin " >
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                </div>
                
            </div>
        </div>
        <div class="dashboard-wrapper">
        
            <div class="main-container">
              
           
                <iframe class="overflow style-2" frameborder="0" name="someFrame" scrolling="yes" style="width: 100%; height:1000px"
                    src="BasicMaster/Default.aspx"  ></iframe></div>
            </div>
        </div>
        <%-- <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; font-size: 12px; color: white; font-family: Arial; background-image: url(Images/footer.jpg); height: 28px;">
                        <tr>
                            <td style="width: 50%; padding-left: 10px;">Copyright 2012 All Rights Reserved
                            </td>
                            <td style="width: 50%; padding-right: 10px;" align="right">Powered by <a href="http://www.inventive.in/" target="_blank" style="color:White; text-decoration:none">Inventive Infosoft</a>
                            </td>
                        </tr>
                    </table>--%>
    </div>
    <div class="footer_bg">
        Designed and Hosted By <a href="http://www.inventive.in/" target="_blank" style="text-decoration: none;
            color: #fff">Inventive IT Services</a> . All Rights Reserved</div>
    </form>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="../js4/jquery.min.js"></script>
    <script type="text/javascript" src="../js4/bootstrap.js"></script>
    <script type="text/javascript" src="../js4/moment.js"></script>
    <script type="text/javascript">
        function logout() {
            $.post("Default2.aspx?action=logout", {}, function (data) {
                location.href = "../login.aspx";
            });
        }
    </script>
</body>
</html>
