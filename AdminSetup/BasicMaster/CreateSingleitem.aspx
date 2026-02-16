
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CreateSingleitem.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="AdminSetup_Setting_contact_type" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="uc" TagName="Header" Src="~/UserControl/header_contact.ascx" %>
<%@ Register TagPrefix="uc" TagName="Footer" Src="~/UserControl/footer.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <%--    <link href="../../AdminSetup/js/jquery.alerts.css" rel="stylesheet" type="text/css" />--%><%--    <script type="text/javascript" src="../../AdminSetup/js/alertbox.js"></script>--%>
    <link href="../../AdminSetup/css_new/main_style.css" rel="stylesheet" type="text/css" />
    <%--    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>--%>
    <script src="../../jQuery/jquery-1.6.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../jQuery/jquery-ui.js"></script>
    <link rel="stylesheet" type="text/css" href="../../jQuery/jquery-ui.css" />
    


    
     <link href="../../js/datatable/jquery.dataTables.min.css" rel="stylesheet" type="text/css" />
    <link href="../../js/datatable/dataTables.jqueryui.min.css" rel="stylesheet" type="text/css" />
    <%--    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>--%>
    <script src="../../js/datatable/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="../../js/datatable/dataTables.jqueryui.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../jQuery/jquery-ui.js"></script>
    <link rel="stylesheet" type="text/css" href="../../jQuery/jquery-ui.css" />
    

    <script language="javascript" type="text/javascript">
        function SelectSingleRadiobutton(rdbtnid) {
            var rdBtn = document.getElementById(rdbtnid);
            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && rdBtnList[i].id != rdBtn.id) {
                    rdBtnList[i].checked = false;
                }
            }
        }
    </script>

    <script type="text/javascript">
        function ClientSideClick(myButton) {
            // Client side validation
            if (typeof (Page_ClientValidate) == 'function') {
                if (Page_ClientValidate() == false)
                { return false; }
            }

            //make sure the button is not of type "submit" but "button"
            if (myButton.getAttribute('type') == 'button') {
                // disable the button
                myButton.disabled = true;
                myButton.className = "btn-inactive";
                myButton.value = "processing...";
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        function IsNumeric(evt) {
            var iKeyCode = (evt.which) ? evt.which : evt.keyCode
            if (iKeyCode != 46 && iKeyCode > 31 && (iKeyCode < 48 || iKeyCode > 57))
                return false;

            return true;
        }    
    </script>
    <style type="text/css">
        .ui-dialog-titlebar
        {
            color: #444;
            font-weight: bold;
            border-bottom: 1px solid #e1e1e1;
            padding: 0 24px 6px 24px;
        }
        body
        {
            margin-left: 0px;
            margin-top: 0px;
            margin-right: 0px;
            margin-bottom: 0px;
        }
        .topmargin
        {
            margin: 18px 15px 18px 15px;
            border: 1px solid #000;
            float: left;
            width: 98%;
        }
        
        
        .heading-inner-page
        {
            font-size: 16px;
            color: #fff;
            padding: 10px 0px 10px 15px;
            font-weight: 500;
            background-color: #FEFEFE; /* border: 1px solid #DEDEDE; */ /* margin: 5px 5px 0px 5px; */
            background: rgba(92,92,92,1);
            background: -moz-linear-gradient(top, rgba(92,92,92,1) 0%, rgba(19,19,19,1) 100%);
            background: -webkit-gradient(left top, left bottom, color-stop(0%, rgba(92,92,92,1)), color-stop(100%, rgba(19,19,19,1)));
            background: -webkit-linear-gradient(top, rgba(92,92,92,1) 0%, rgba(19,19,19,1) 100%);
            background: -o-linear-gradient(top, rgba(92,92,92,1) 0%, rgba(19,19,19,1) 100%);
            background: -ms-linear-gradient(top, rgba(92,92,92,1) 0%, rgba(19,19,19,1) 100%);
            background: linear-gradient(to bottom, rgba(92,92,92,1) 0%, rgba(19,19,19,1) 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#5c5c5c', endColorstr='#131313', GradientType=0 ); /* border: 1px solid #1C5D96; */ /* -webkit-border-radius: 3px 3px 0 0; */
            -moz-border-radius: 3px 3px 0 0; /* border-radius: 3px 3px 0 0; */
            letter-spacing: 0.3px;
        }
        
        
        .inner-page-menu-left
        {
            width: 15%;
            padding: 0px;
            background-color: #E5E5E5; /* border-left: 1px solid #DFDFDF; */
            float: left;
            min-height: 550px;
        }
        
        .inner-page-text
        {
            font-size: 15px; /* color: #717171; */ /* padding: 5px 5px 5px 5px; */
            font-weight: 500; /* border: 1px solid #DEDEDE; */ /* margin: 0 5px 0 5px; */
            line-height: 22px;
            width: 100%;
            float: left;
            padding: 7px 5px 0 10px;
        }
        
        .inner-page-text h2
        {
            color: #FB7116;
            font-size: 17px;
            margin: 0;
            padding: 0 0 2px 0;
            border-bottom: solid 2px #ddd;
        }
        
        .inner-page-text-content
        {
            /* font-size: 15px; */ /* color: #717171; */ /* padding: 5px 5px 5px 5px; */
            font-weight: 500; /* border: 1px solid #DEDEDE; */ /* margin: 0 5px 0 5px; */
            line-height: 22px;
            float: left;
            padding: 6px;
            width: 100%;
        }
        
        .inner-page-text-content-div
        {
            float: left;
            width: 23%;
            margin-right: 43px;
            min-height: 70px;
            padding: 5px;
            margin-bottom: 10px;
        }
        
        .inner-page-text-content-div h3
        {
            color: #00AFEF;
            text-transform: uppercase;
            font-size: 14px;
            letter-spacing: 0px;
            margin: 0px;
            padding: 0;
            font-weight: bold;
        }
        
        .inner-page-text-content-div p
        {
            font-size: 12px;
            margin: 0px;
            padding: 0px;
            width: 275px;
        }
        
        
        .inner-page-text-content a
        {
            color: #000;
        }
        
        .inner-page-text-content-div:hover
        {
            -moz-box-shadow: 0 0 5px 5px #ccc;
            -webkit-box-shadow: 0 0 5px 5px#cc;
            box-shadow: 0 0 5px 5px #ccc;
        }
        
        
        
        #cssmenu, #cssmenu ul, #cssmenu li, #cssmenu a
        {
            margin: 0;
            padding: 0;
            border: 0;
            list-style: none;
            font-weight: normal;
            text-decoration: none;
            line-height: 1;
            font-size: 14px;
            position: relative;
        }
        #cssmenu
        {
            width: 100%; /* border-bottom: 4px solid #1B5A90; 
    -webkit-border-radius: 3px;
    -moz-border-radius: 3px;*/
        }
        #cssmenu a
        {
            line-height: 1.3;
        }
        
        #cssmenu > ul > li:first-child
        {
            /* border: 1px solid #1C5D96; */ /* -webkit-border-radius: 3px 3px 0 0; */ /* -moz-border-radius: 3px 3px 0 0; */ /* border-radius: 3px 3px 0 0; */
        }
        #cssmenu > ul > li:first-child > a
        {
            padding: 10px 0 10px 17px;
            background: url(images/pattern.png) top left repeat; /* border: none; */
            border-top: 1px solid #BFBFBF; /* font-family: 'open_sansregular'; */ /* text-align: center; */
            font-size: 14px;
            font-weight: 300; /* text-shadow: 0 -1px 1px #656565; */
            font-weight: bold;
        }
        #cssmenu > ul > li:first-child > a > span
        {
            padding: 0;
        }
        #cssmenu > ul > li:first-child:hover
        {
        }
        
        #cssmenu > ul > li
        {
        }
        #cssmenu > ul > li:hover
        {
            background-color: #D4D4D4;
            border-right: solid 5px #FB7116;
        }
        #cssmenu > ul > li > a
        {
            font-size: 14px;
            display: block;
            background: url(../images/pattern.png) top left repeat;
            color: #2D2D2D; /* border: 1px solid #D0D0D0; */
            border-top: none;
            text-shadow: 0 -1px 1px #ECECEC; /* border-left: none; */
            border-bottom: solid 1px #C6C6C6;
            font-weight: bold;
        }
        #cssmenu > ul > li > a > span
        {
            display: block;
            padding: 7px 10px;
            padding: 10px 0 10px 17px; /* -webkit-border-radius: 4px; */
            -moz-border-radius: 4px; /* border-radius: 4px; */
        }
        #cssmenu > ul > li > a:hover
        {
            text-decoration: none;
        }
        #cssmenu > ul > li.active
        {
            background-color: #D4D4D4;
            border-right: solid 5px #FB7116;
        }
        #cssmenu > ul > li.has-sub > a span
        {
            background: url(../images/icon_plus.png) 96% center no-repeat;
        }
        #cssmenu > ul > li.has-sub.active > a span
        {
            background: url(../images/icon_minus.png) 96% center no-repeat;
        }
        /* Sub menu */
        #cssmenu ul ul
        {
            display: none;
            background: #fff;
            border-right: 1px solid #D5D5D5;
            border-left: 1px solid #D5D5D5;
        }
        #cssmenu ul ul li
        {
            padding: 0;
            border-bottom: 1px solid #d4d4d4;
            border-top: none;
        }
        #cssmenu ul ul li:last-child
        {
            border-bottom: none;
        }
        #cssmenu ul ul a
        {
            padding: 7px 10px 7px 25px;
            display: block;
            color: #000;
            font-size: 13px;
            font-weight: normal;
        }
        #cssmenu ul ul a:before
        {
            content: "Â»";
            position: absolute;
            left: 10px;
            color: #000;
        }
        #cssmenu ul ul a:hover
        {
            color: #000;
        }
        
        .contenido
        {
            width: 98%;
            height: 110%;
        }
        .scroll
        {
            /* width: 400px; */
            height: 550px;
            overflow-y: scroll;
            overflow-x: hidden;
            resize: both; /* border: 1px solid lightgray; */ /* background: #C8E4FD; */
        }
        /*personalización del scroll*/
        /*-------------------------	*/
        .scroll::-webkit-scrollbar
        {
            width: 5px;
            height: 13px;
        }
        .scroll::-webkit-scrollbar-track
        {
            background: #FBFBFB;
            box-shadow: 3px 3px 10px rgba(0,0,0,.25) inset;
        }
        .scroll::-webkit-scrollbar-thumb
        {
            background: #999;
            border-radius: 2px;
            border: 1px solid rgba(0,0,0,0.3);
        }
        
        
        /*corner y resizer*/
        .scroll::-webkit-resizer
        {
            background: #F2F2F2 url(scrollbar/resizer.png)no-repeat 2px 4px;
            border-top: 1px solid #D9D9D9;
            border-left: 1px solid #D9D9D9;
        }
        .scroll::-webkit-scrollbar-corner
        {
            background: #F2F2F2;
            border-top: 1px solid #D9D9D9;
            border-left: 1px solid #D9D9D9;
        }
    </style>
    <style type="text/css">
        textarea
        {
            resize: none;
            margin: 0;
            padding: 0 4px;
            height: 150px;
            width: 300px;
            position: relative;
            color: #444;
            line-height: 20px;
            border: 1px solid #d2d2d2;
            background: #fff;
            background: -webkit-gradient(linear, 0 0, 0 100%, from(#3b84aa), color-stop(4%, #f2e47c)) 0 0px /*4px*/;
            background: -webkit-linear-gradient(top, #3b84aa 0%, #f2e47c 8%) 0 0px /*4px*/;
            background: -moz-linear-gradient(top, #3b84aa 0%, #f2e47c 8%) 0 0px /*4px*/;
            background: -ms-linear-gradient(top, #3b84aa 0%, #f2e47c 8%) 0 0px /*4px*/;
            background: -o-linear-gradient(top, #3b84aa 0%, #f2e47c 8%) 0 0px /*4px*/;
            background: linear-gradient(top, #3b84aa 0%, #f2e47c 8%) 0 0px /*4px*/;
            -webkit-background-size: 100% 20px;
            -moz-background-size: 100% 20px;
            -ms-background-size: 100% 20px;
            -o-background-size: 100% 20px;
            background-size: 100% 20px; /*box-shadow: 2px 2px 10px #3391fc;*/
        }
        .style3
        {
            width: 27%;
        }
        .style4
        {
            width: 28%;
        }
        .style5
        {
            width: 27%;
            height: 97px;
        }
        .style6
        {
            width: 28%;
            height: 97px;
        }
        .style7
        {
            width: 30%;
            height: 97px;
        }
        .auto-style7 {
            width: 27%;
            height: 22px;
        }
        .auto-style4 {
            width: 27%;
            height: 30px;
        }
        .auto-style8 {
            width: 28%;
            height: 22px;
        }
        .auto-style9 {
            width: 30%;
            height: 22px;
        }
        .auto-style10 {
            width: 35%;
            height: 22px;
        }
        </style>
    <%--    <script src="../js/Script.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(window).load(function () {
            $("#UpdatePanel1").find("#gvwRecord tbody").before("<thead><tr></tr></thead>");
            $("#UpdatePanel1").find("#gvwRecord thead tr").append($("#gvwRecord th"));
            $("#UpdatePanel1").find("#gvwRecord tbody tr:first").remove();
            $("#UpdatePanel1").find('#gvwRecord').dataTable();
        });
    </script>--%>
    
</head>
<body>
    <form id="form1" runat="server"  >
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

         <link href="../../js/jquery.autocomplete.css" rel="stylesheet" />
        <script src="../../js/jquery.autocomplete.js" type="text/javascript"></script>


        <%--        <script type="text/javascript">
            function search() {

                $("#<%=txtassociates.ClientID%>").autocomplete('Booking_NO_Associate.ashx');

    }
        </script>--%>

         <div class="heading-inner-page-new">
                          Create Single item</div>
                                 <div class="widgetComponent">
        <asp:Panel ID="Panel1" runat="server">
            <div id="divEditCustomerDlgContainer" style="left: 230px; width: 100%; top: 55px">
                <div id="divEditCustomer">
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <input id="Button2" style="display: none" type="button" value="button" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </asp:Panel>
        <div id="div1" style="left: 230px; width: 100%; top: 55px">
            <div id="div2" style="display: none">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="lblMSG" runat="server" Text=""></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
                          <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                  <tr>
                                                                 <td class="auto-style7">
                                                                    <asp:Button ID="btnback" runat="server" CssClass="btn_submit" OnClick="btnback_Click" Text="Back" UseSubmitBehavior="false" />

                                                                      </td>
                                                                 <td class="auto-style8">
                                                                      </td>
                                                                 <td align="right" style="text-align: left; " class="auto-style9">
                                                                      </td>
                                                             </tr>
                                                                  <tr>
                                                                 <td class="auto-style7">
                                                                     &nbsp;</td>
                                                                 <td class="auto-style8">
                                                                     &nbsp;</td>
                                                                 <td align="right" style="text-align: left; " class="auto-style9">
                                                                     &nbsp;</td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     &nbsp;Item</td>
                                                                 <td class="auto-style8">
                                                                     &nbsp;Item Variant</td>
                                                                 <td align="right" style="text-align: left; " class="auto-style9">
                                                                     &nbsp;Delivery Design Class</td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     <asp:DropDownList ID="ddlitemid" runat="server" AutoPostBack="True" CssClass="auto-style4" OnSelectedIndexChanged="ddlitemid_SelectedIndexChanged" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                 <td class="auto-style8">
                                                                     <asp:DropDownList ID="ddlitemvariantid" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                 <td align="right" style="text-align: left; " class="auto-style9">
                                                                     <asp:DropDownList ID="ddldeliverydesign" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator65" runat="server" ControlToValidate="ddlitemid" Display="Dynamic" ErrorMessage="Required" InitialValue="0" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="style4">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator66" runat="server" ControlToValidate="ddlitemvariantid" Display="Dynamic" ErrorMessage="Required" InitialValue="0" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td align="right" style="text-align: left; " class="auto-style6">
                                                                     &nbsp;</td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     Delivery Design Description</td>
                                                                 <td class="style4">Delivery Design SKU ID </td>
                                                                 <td class="style4">Vendor Contact </td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     <asp:TextBox ID="txtdesigndescription" runat="server" accesstype="val" CssClass="tb_required" placeholder="Delivery Design Description" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                 <td class="style4">
                                                                     <asp:TextBox ID="txtDeliveryDesignSKUID" runat="server" accesstype="val" placeholder="Delivery Design SKU ID" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                 <td class="style4">
                                                                     <asp:DropDownList ID="ddlVendorContactID" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlVendorContactID_SelectedIndexChanged1" Width="180px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator67" runat="server" ControlToValidate="txtdesigndescription" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="style4">
                                                                     &nbsp;</td>
                                                                 <td class="style4">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator68" runat="server" ControlToValidate="txtdesigndescription" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                             </tr>
                                                             <tr>
                                                                 
                                                                 <td class="auto-style6" align="right" style="text-align: left; ">
                                                                     Vendor Company</td>
                                                                  <td class="style4">Vendor Labour Charges Group</td>
                                                                 <td align="right" style="text-align: left; width: 30%;">Customer Labour Charges Group</td>
                                                                
                                                             
                                                             </tr>
                                                             <tr>
                                                                   <td align="right" style="text-align: left; width: 30%;">
                                                                       <asp:TextBox ID="txtVendorCompany" runat="server" accesstype="val" CssClass="tb_required" placeholder="Vendor Company" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                  <td class="style4">
                                                                     <asp:DropDownList ID="ddlvendorlabourchargesclass" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                 <td class="auto-style6" align="right" style="text-align: left">
                                                                     <asp:DropDownList ID="ddlcustomerlabourchargesclass" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                
                                                              
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     &nbsp;</td>
                                                                 <td class="auto-style6" align="right" style="text-align: left">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator70" runat="server" ControlToValidate="ddlvendorlabourchargesclass" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="style4">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator69" runat="server" ControlToValidate="ddlcustomerlabourchargesclass" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 
                                                             </tr>
                                                             <tr>
                                    <td class="auto-style8">Variant Description</td>
                                    <td class="auto-style8">Unit</td>
                                    <td class="auto-style7">Gross Weight</td>
                                </tr>
                                <tr>
                                    
                                    <td class="style4">
                                        <asp:TextBox ID="VariantDescription" runat="server" placeholder="Variant Description" Width="180px"></asp:TextBox>
                                    </td>
                                    <td class="auto-style6" align="right" style="text-align: left;">
                                        <asp:DropDownList ID="ddlunitid" runat="server" CssClass="auto-style4" Width="190px">
                                        </asp:DropDownList>

                                    </td>
                                      <td class="auto-style7">
                                        <asp:TextBox ID="txtquantity" runat="server" accesstype="val" CssClass="tb_required" placeholder="Gross Weight" Width="180px"></asp:TextBox>
                                    </td>
                                   
                                </tr>
                                <tr>
                                    <td class="auto-style7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator80" runat="server" ControlToValidate="ddlDeliveryDesign" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                    </td>
                                    <td class="style4">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator84" runat="server" ControlToValidate="VariantDescription" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                    </td>
                                     <td class="auto-style7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator83" runat="server" ControlToValidate="txtquantity" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                              
                                <tr>
                                    <td class="auto-style8">Height </td>
                             
                                    <td class="auto-style6" align="right" style="text-align: left">Width</td>
                                             <td class="auto-style6" align="right" style="text-align: left">
                                        H/W Unit</td>
                                </tr>
                                <tr>
                                    <td class="auto-style7">                                        
                                       <asp:TextBox ID="txtHeight" runat="server" placeholder="Height" Width="180px"></asp:TextBox>
                                    </td>
                                    <td class="style4">
                                    <asp:TextBox ID="txtWidth" runat="server" placeholder="Width" Width="180px"></asp:TextBox>                                    
                                    </td>
                                    <td class="style4">
                                 <asp:TextBox ID="txtHWUnit" runat="server" placeholder="H/W Unit" Width="180px"></asp:TextBox>
    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style7">                                        
                                        &nbsp;</td>
                                    <td class="style4">
                                        &nbsp;</td>
                                    <td class="style4">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                                                 <td align="right" style="text-align: left;" class="auto-style14">
                                                                      Delivery Design Size Category</td>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     Delivery Design Size</td>
                                                                   
                                                                       <td class="auto-style7">Currency</td>
                                </tr>
                                <tr>
                                                                 <td align="right" style="text-align: left;" class="auto-style14">
                                                                     <asp:DropDownList ID="ddlDeliveryDesignSizeCategory" runat="server" AutoPostBack="True" CssClass="auto-style4"  Width="190px" OnSelectedIndexChanged="ddlDeliveryDesignSizeCategory_SelectedIndexChanged">
                                                                     </asp:DropDownList>
                                                                       </td>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     <asp:DropDownList ID="ddlSizes" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                       </td>
                                                                 <td class="style3">
                                                                     <asp:DropDownList ID="ddlcurrency" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                </tr>
                                <tr>
                                    <td class="auto-style7">
                                    </td>
                                    <td class="style4">
                                    </td>
                                    <td class="auto-style8">&nbsp;</td>
                                </tr>
                                                             <tr>
                                                                   
                                                                 <td class="auto-style10">
                                                                     Tag Values</td>
                                                                 <td class="auto-style8">
                                                                     Image Name 1
                                                                 </td>
                                                                
                                                             
                                                                <td class="style4">
                                                                     Image Name 2
                                                                 </td>
                                                                
                                                             
                                                             </tr>
                                                             <tr>
                                                                      <td style="width: 35%;">
                                                                          <asp:DropDownList ID="ddltagvalue" runat="server" CssClass="tb_required" AutoPostBack="True"  Width="190px" OnSelectedIndexChanged="ddltagvalue_SelectedIndexChanged1">
                                                                              <asp:ListItem Selected="True">Select</asp:ListItem>
                                                                          </asp:DropDownList>
                                                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddltagvalue" Display="Dynamic" ErrorMessage="Required" InitialValue="0" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                       </td>
                                                                       <td class="style4">
                                                                     <asp:TextBox ID="txtimgname1" runat="server" accesstype="val" CssClass="tb_required" placeholder="Image Name 1" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                
                                                              
                                                                       <td class="style4">
                                                                     <asp:TextBox ID="txtimgname2" runat="server" accesstype="val" CssClass="tb_required" placeholder="Image Name 2" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                
                                                              
                                                             </tr>
                                                             <tr>
                                                                      <td style="width: 35%;">
                                                                          &nbsp;<asp:Button ID="Button1" runat="server"  OnClick="ResetTag" Text="Reset Tag Values" /> 
                                                                      </td>
                                                                      <td style="width: 35%;">
                                        <asp:Label ID="TagValuedataID" runat="server" Visible="false"></asp:Label>
                                                                      </td>
                                                                 <td class="style4">
                                                                     &nbsp;</td>
                                                                 
                                                             </tr>
                                                             <tr>
                                                                      <td style="width: 35%;">
                                        <asp:Label ID="TagValuedata" runat="server">
                                        </asp:Label>
                                                                      </td>
                                                                      <td style="width: 35%;">
                                                                          &nbsp;</td>
                                    <td class="auto-style8">Batch No</td>
                             
                                                             </tr>
                                                             <tr>
                                                                 <td align="right" class="auto-style6" style="text-align: left">
                                                                     &nbsp;</td>
                                                                      <td style="width: 35%;">
                                                                          &nbsp;</td>
                                    <td class="auto-style7">                                        
                                       <asp:TextBox ID="txtBatchNo" runat="server" placeholder="Batch No" Width="180px"></asp:TextBox>
                                    </td>
                                                                 
                                                             </tr>
                                                             <tr>
                                                                 <td align="right" class="auto-style6" style="text-align: left">
                                                                     &nbsp;</td>
                                                                      <td style="width: 35%;">
                                                                          &nbsp;</td>
                                                                 <td class="style4">
                                                                     &nbsp;</td>
                                                                 
                                                             </tr>
                                                              <tr>
                                                                 <td align="right" style="text-align: left; width: 30%;">Delivery Design Image&nbsp; 1</td>
                                                                 <td align="right" style="text-align: left; width: 30%;">Delivery Design Image&nbsp; 2</td>
                             
                                    <td class="auto-style6" align="right" style="text-align: left">Serial No</td>
                                                             </tr>
                                                                  <tr>
                                                                 <td align="right" style="text-align: left; width: 30%;">
                                                                     <asp:FileUpload ID="fup_DeliveryDesign1" runat="server" accept=".jpg,.png,.jpeg" />
                                                                 </td>
                                                                  <td align="right" style="text-align: left; width: 30%;">
                                                                     <asp:FileUpload ID="fup_DeliveryDesign2" runat="server" accept=".jpg,.png,.jpeg" />
                                                                 </td>
                                    <td class="style4">
                                    <asp:TextBox ID="txtSerialNo" runat="server" placeholder="Serial No" Width="180px"></asp:TextBox>                                    
                                    </td>
                                                                  </tr>
                                                                  <tr>
                                                                 <td class="auto-style10" align="right" style="text-align: left; ">
                                                                     <asp:RegularExpressionValidator ID="RegExValFileUploadFileType3" runat="server" ControlToValidate="fup_DeliveryDesign1" ErrorMessage="Only png/jpeg allowed" ValidationExpression="(.*?)\.(jpg|jpeg|png|PNG|JPG|JPEG|)$" ValidationGroup="contact"></asp:RegularExpressionValidator>
                                                                     &nbsp;
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator60" runat="server" ControlToValidate="fup_DeliveryDesign1" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                               <td class="auto-style10" align="right" style="text-align: left; ">
                                                                     <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="fup_DeliveryDesign2" ErrorMessage="Only png/jpeg allowed" ValidationExpression="(.*?)\.(jpg|jpeg|png|PNG|JPG|JPEG|)$" ValidationGroup="contact"></asp:RegularExpressionValidator>
                                                                     &nbsp;
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="fup_DeliveryDesign2" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                               <td class="auto-style10" align="right" style="text-align: left; ">
                                                                     &nbsp;</td>
                                                                  </tr>
                                                                
                                                             <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     <asp:Image ID="lblImage" runat="server" Height="60px" Width="100px" Visible="False" />
                                                                 </td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     <asp:Image ID="lblImage2" runat="server" Height="60px" Width="100px" Visible="False" />
                                                                 </td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                      &nbsp;</td>
                                                             </tr>
                                                                   <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     Vendor Inward Reference No</td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                      Description</td>
                                                                 <td align="right" style="text-align: left; " class="auto-style13">Inward Contact ID</td>
                                                             </tr>
                                                                   <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                       <asp:TextBox ID="txtVendorInwardReferenceNo" runat="server" placeholder="Vendor Inward Reference No" Width="180px"></asp:TextBox>
                                                                       </td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                       <asp:TextBox ID="txtDescription" runat="server" placeholder="Description" Width="180px"></asp:TextBox>
                                                                       </td>
                                                                 <td align="right" style="text-align: left; width: 30%;">
                                    <asp:TextBox ID="txtInwardContactID" runat="server" placeholder="Inward Contact ID" Width="180px"></asp:TextBox>                                    
                                                                     </td>
                                                             </tr>
                                                                   <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     &nbsp;</td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                      &nbsp;</td>
                                                                 <td align="right" style="text-align: left;" class="auto-style14">
                                                                      &nbsp;</td>
                                                             </tr>
                                                                   <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     &nbsp;</td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                      &nbsp;</td>
                                                                 <td align="right" style="text-align: left;" class="auto-style14">
                                                                      &nbsp;</td>
                                                             </tr>
                                                                   <tr>
                                                                 <td class="auto-style14" align="right" style="text-align: left; ">
                                                                     &nbsp;</td>
                                                                  <td class="auto-style14" align="right" style="text-align: left; ">
                                                                      &nbsp;</td>
                                                                 <td align="right" style="text-align: left;" class="auto-style14">
                                                                      &nbsp;</td>
                                                             </tr>
                               <tr>
                                   <td class="style3">&nbsp;</td>
                                   <td class="style4">&nbsp;</td>
                                   <td align="right" style="text-align: left; width: 30%;">
                                       <asp:Button ID="btn_save" runat="server" CssClass="btn_submit" OnClick="btn_save_Click" OnClientClick="ClientSideClick(this)" Text="Save" UseSubmitBehavior="false" ValidationGroup="contact" />
                                       <asp:Button ID="btn_edit_cnl" runat="server" CssClass="btn_submit" OnClick="btn_edit_cnl_Click" Text="Reset" />
                                   </td>
                               </tr>
                           </table>
        </div>
        <asp:UpdatePanel ID="upnlJsRunner" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <asp:PlaceHolder ID="phrJsRunner" runat="server"></asp:PlaceHolder>
            </ContentTemplate>
        </asp:UpdatePanel></div>
    </div>
    <script type="text/javascript">
		$(document).ready(function() {
			$("#divEditCustomer,#div2").dialog({
				autoOpen: false,
				modal: true,
				minHeight: 20,
				height: 'auto',
				width: 'auto',
				resizable: false,
				open: function(event, ui) {
					$(this).parent().appendTo("#divEditCustomerDlgContainer");
				},
			});
		});
        $(document).ready(function() {
			$("#div2").dialog({
				autoOpen: false,
				modal: true,
				minHeight: 20,
				height: 'auto',
				width: 'auto',
				resizable: false,
				open: function(event, ui) {
					$(this).parent().appendTo("#div1");
				},
			});
		});


		function closeDialog() {
			//Could cause an infinite loop because of "on close handling"
			$("#divEditCustomer").dialog('close');
//            $("divEditCustomerDlgContainer").hide();
		}
		
		function openDialog(title, linkID) {
		
			var pos = $("#" + linkID).position();
			var top = pos.top;
			var left = pos.left + $("#" + linkID).width() + 10;
			
			
			$("#divEditCustomer").dialog("option", "title", title);
			$("#divEditCustomer").dialog("option", "position", [left, top]);
			
			$("#divEditCustomer").dialog('open');

		}

function openDialog1(title, linkID) {
		
			var pos = $("#" + linkID).position();
			var top = pos.top;
			var left = pos.left + $("#" + linkID).width() + 10;
			
			
			$("#div2").dialog("option", "title", title);
			$("#div2").dialog("option", "position", [left, top]);
			
			$("#div2").dialog('open');
		}


function openDialogAndBlock1(title, linkID) {
			openDialog1(title, linkID);

			//block it to clean out the data
			$("#div2").block({
				message: '<img src="<%=ResolveUrl("~") %>content/images/async.gif" />',
				css: { border: '0px' },
				fadeIn: 0,
				//fadeOut: 0,
				overlayCSS: { backgroundColor: '#ffffff', opacity: 1 } 
			});
			unblockDialog1();
		}
		function openDialogAndBlock(title, linkID) {
			openDialog(title, linkID);

			//block it to clean out the data
			$("#divEditCustomer").block({
				message: '<img src="<%=ResolveUrl("~") %>content/images/async.gif" />',
				css: { border: '0px' },
				fadeIn: 0,
				//fadeOut: 0,
				overlayCSS: { backgroundColor: '#ffffff', opacity: 1 } 
			});
			unblockDialog();
		}
		function unblockDialog() {
			$("#divEditCustomer").unblock();
		}
function unblockDialog1() {
			$("#div2").unblock();
		}
		function onTest() {
			$("#divEditCustomer").block({
				message: '<h1>Processing</h1>',
				css: { border: '3px solid #a00' },
				overlayCSS: { backgroundColor: '#ffffff', opacity: 1 } 
			});
		}
    </script>
    </form>
</body>
</html>

