<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DeliveryDesignBOMLines.aspx.cs" MaintainScrollPositionOnPostback="true"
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
    <script src="../../jQuery/jquery-1.6.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../jQuery/jquery-ui.js"></script>
    <link rel="stylesheet" type="text/css" href="../../jQuery/jquery-ui.css" />
    


    
     <link href="../../js/datatable/jquery.dataTables.min.css" rel="stylesheet" type="text/css" />
    <link href="../../js/datatable/dataTables.jqueryui.min.css" rel="stylesheet" type="text/css" />
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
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
        .auto-style6 {
            width: 30%;
            }
        .auto-style7 {
            width: 27%;
            height: 22px;
        }
        .auto-style8 {
            width: 28%;
            height: 22px;
        }
        .auto-style9 {
            width: 30%;
            height: 22px;
        }
        .auto-style4 {
            width: 27%;
            height: 30px;
        }
        .auto-style10 {
            width: 27%;
            height: 26px;
        }
        .auto-style11 {
            width: 28%;
            height: 26px;
        }
        </style>
    
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
         <div class="heading-inner-page-new">
                                  Delivery Designs BOM Lines</div>
                                 <div class="widgetComponent">
        <div class="pages_orderdetails_aspx   Standard">
            <table id="PageBody" style="border-top-width: 0px; border-left-width: 0px; border-bottom-width: 0px;
                width: 100%; border-collapse: collapse; border-right-width: 0px; border-spacing: 0px">
                <tr>
                    <td id="PageHeaderContent" class="headercontent">&nbsp;</td>
                </tr>
                <tr>
                    <td id="PageContent mainpagecontent">
                        <div id="_lc0" class="RowContainer" data-flow="NewRow" style="clear: left; overflow: hidden">
                            <div id="ctl00_PageContentPlaceHolder_view1">
                                <div class="DataViewContainer view1 dataview-loaded">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <table cellpadding="0" cellspacing="0" class="DataView Suppliers_grid1 GridType"
                                                style="font-weight: normal; width: 100%; border-collapse: separate">
                                                <tr class="HeaderTextRow">
                                                    <td class="HeaderText" style="padding-right: 4px; padding-left: 4px; font-size: 11px;
                                                        padding-bottom: 4px; color: rgb(102,102,102); padding-top: 0px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                        max-width: 800px; width: 565px;">&nbsp;</td>
                                                </tr>
                                                <tr class="ActionRow">
                                                    <td class="ActionBar actionbar1" style="width: 565px">
                                                        <uc:Header ID="header1" runat="server">
                                                        </uc:Header>
                                                    </td>
                                                </tr>
                                                <tr class="ActionRow">
                                                    <td class="ActionBar gridandfooter" style="width: 565px">
                                                        <table id="testTable" border="2" frame="void" rules="groups" summary="Code page support in different versions of MS Windows."
                                                            width="100%">
                                                            <tr>
                                                                <td style="width: 554px">
                                                                    <asp:GridView ID="gvwRecord" runat="server" AutoGenerateColumns="False"  CssClass="gridview">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Select">
                                                                                <EditItemTemplate>
                                                                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                                                </EditItemTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="cbselectrow" runat="server" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Sr.no">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lbl_srno" runat="server" Text='<%# Bind("AutoID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Delivery Design">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="DeliveryDesignID" runat="server" Text='<%# Bind("DeliveryDesignID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                           <%--   <asp:TemplateField HeaderText="Delivery Design SKU">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="DeliveryDesignSKUID" runat="server" Text='<%# Bind("DeliveryDesignSKUID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>--%>
                                                                               <asp:TemplateField HeaderText="Line">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="LineID" runat="server" Text='<%# Bind("LineID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <%--  <asp:TemplateField HeaderText="Delivery Design">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="DeliveryDesignID" runat="server" Text='<%# Bind("DeliveryDesignID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>--%>
                                                                              <asp:TemplateField HeaderText="Parent Line">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="ParentLineID" runat="server" Text='<%# Bind("ParentLineID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="Line Type">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="LineType" runat="server" Text='<%# Bind("LineType") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Line Description">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="LineDescription" runat="server" Text='<%# Bind("LineDescription") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="Process">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="ProcessID" runat="server" Text='<%# Bind("ProcessID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                               <asp:TemplateField HeaderText="Item">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="ItemID" runat="server" Text='<%# Bind("ItemID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Item Variant">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="ItemVariantID" runat="server" Text='<%# Bind("ItemVariantID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                          <asp:TemplateField HeaderText="Pcs">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Pcs" runat="server" Text='<%# Bind("Pcs") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="Quantity">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Quantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Unit">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="UnitID" runat="server" Text='<%# Bind("UnitID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                           
                                                                           
                                                                         <%--    <asp:TemplateField HeaderText="Unit">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Unit" runat="server" Text='<%# Bind("Unit") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>--%>
                                                                           <%--  <asp:TemplateField HeaderText="Currency">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Currency" runat="server" Text='<%# Bind("Currency") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                             <asp:TemplateField HeaderText="Rate">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Rate" runat="server" Text='<%# Bind("Rate") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                             <asp:TemplateField HeaderText="Amount">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Amount" runat="server" Text='<%# Bind("Amount") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>--%>
                                                                            <asp:TemplateField HeaderText="Variable Quantity">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="VariableQuantity" runat="server" Text='<%# Bind("VariableQuantity") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                              <asp:TemplateField HeaderText="Variant Item">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Variant" runat="server" Text='<%# Bind("Variant") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                             <asp:TemplateField HeaderText="Variant Quantity">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="VariantQuantity" runat="server" Text='<%# Bind("VariantQuantity") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                          
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
        </div>
                                     <asp:Panel ID="Panel1" runat="server">
                                         <div id="divEditCustomerDlgContainer" style="left: 230px; width: 100%; top: 55px">
                                             <div id="divEditCustomer" style="display: non">
                                                 <asp:HiddenField ID="HiddenField1" runat="server" />
                                                 <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                     <ContentTemplate>
                                                         <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                             <tr>
                                                                 <td class="style3">
                                                                     Delivery Design</td>
                                                                 <td class="style4">
                                                                     Line</td>
                                                                
                                                                 <td class="style4">&nbsp;</td>
                                                                
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     <asp:DropDownList ID="ddlDeliveryDesignID" runat="server" AutoPostBack="true" CssClass="auto-style4" Width="190px" >
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                  <td class="style4">
                                                                      <asp:TextBox ID="txtLine" runat="server" placeholder="Line" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                 <td class="style4">
                                                                     &nbsp;</td>
                                                                
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator57" runat="server" ControlToValidate="ddlDeliveryDesignID" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="style4">&nbsp;</td>
                                                                 <td align="right" style="text-align: left; width: 30%;">&nbsp;</td>
                                                             </tr>
                                                             <tr>
                                                                 <td align="right" class="auto-style9" style="text-align: left; ">Parent Line</td>
                                                                 <td class="style3">Line Type</td>
                                                                 <td class="auto-style8">Process ID</td>
                                                                 
                                                                 
                                                             </tr>
                                                             <tr>
                                                                  <td align="right" style="text-align: left; " class="auto-style9">
                                                                     <asp:TextBox ID="txtParentLine" runat="server" placeholder="Parent Line" Width="180px"></asp:TextBox>
                                                                       
                                                                 </td>
                                                                 <td class="auto-style10">
                                                                     <asp:DropDownList ID="ddlLineType" runat="server" Width="190px">
                                                                         <asp:ListItem Selected="True">Select</asp:ListItem>
                                                                         <asp:ListItem>ITEM</asp:ListItem>
                                                                         <asp:ListItem>ASSEMBLY</asp:ListItem>
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                 <td class="auto-style8">
                                                                     <asp:DropDownList ID="ddlProcessID" runat="server" AutoPostBack="True" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                  
                                                               
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     </td>
                                                                 <td class="auto-style8">
                                                                     &nbsp;</td>
                                                                 <td class="auto-style8">
                                                                     &nbsp;</td>
                                                             </tr>
                                                             <tr> 
                                                                  <td class="auto-style8">Pcs</td> 
                                                                  <td class="auto-style8">Item</td>
                                                                 <td align="right" style="text-align: left; " class="auto-style9">Item Variant</td>
                                                                 
                                                             
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style11">
                                                                     <asp:TextBox ID="txtPcs" runat="server" accesstype="val" CssClass="tb_required" onfocus="search();" placeholder="Pcs" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                  <td class="auto-style11">
                                                                      <asp:DropDownList ID="ddlItemID" runat="server" AutoPostBack="True" CssClass="auto-style4" OnSelectedIndexChanged="ddlItemID_SelectedIndexChanged" Width="190px">
                                                                      </asp:DropDownList>
                                                                 </td>
                                                               
                                                                 <td align="right" style="text-align: left; " class="auto-style9">
                                                                     <asp:DropDownList ID="ddlItemVariantID" runat="server" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                  
                                                             </tr>
                                                             <tr>
                                                                 <td class="style4">
                                                                     
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator67" runat="server" ControlToValidate="ddlItemID" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                     
                                                                 </td>
                                                                 <td align="right" style="text-align: left; width: 30%;">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator66" runat="server" ControlToValidate="ddlItemVariantID" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="auto-style6" align="right" style="text-align: left">
                                                                     &nbsp;</td>
                                                                 
                                                                
                                                             <tr>
                                                                 <td class="style4">Line Description</td>
                                                                 <td class="style4">
                                                                       Quantity
                                                                      </td>
                                                                 <td class="style3">
                                                                     Unit</td>
                                                                 
                                                                 
                                                             </tr>
                                                             <tr>
                                                                  <td class="style4">
                                                                  <asp:TextBox ID="txtLineDescription" runat="server" accesstype="val" CssClass="tb_required" onfocus="search();" placeholder="Line Description" Width="180px"></asp:TextBox>

                                                                  </td>
                                                                   <td style="width: 35%; ">
                                                                   <asp:TextBox ID="txtQuantity" runat="server" accesstype="val" CssClass="tb_required" onfocus="search();" placeholder="Quantity" Width="180px"></asp:TextBox>
                                                                 </td>
                                                                 <td class="auto-style7">
                                                                     <asp:DropDownList ID="ddlUnitID" runat="server" AutoPostBack="True" CssClass="auto-style4" Width="190px">
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                
                                                               
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style7">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator69" runat="server" ControlToValidate="txtQuantity" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td class="style4">
                                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator71" runat="server" ControlToValidate="ddlUnitID" Display="Dynamic" ErrorMessage="Required" SetFocusOnError="True" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                                                 </td>
                                                                 <td style="width: 35%; ">
                                                                     &nbsp;</td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="style4">
                                                                     Variable Quantity</td>
                                                                 <td class="style4">
                                                                     Variant Item
                                                                    </td>
                                                                 <td class="style4"> Variant Quantity</td>
                                                                 
                                                             </tr>
                                                             <tr>
                                                                  <td class="style4">
                                                                     <asp:DropDownList ID="ddlVariable" runat="server" Width="180px">
                                                                         <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                         <asp:ListItem Value="0">No</asp:ListItem>
                                                                     </asp:DropDownList>
                                                                     </td>
                                                                 <td style="width: 35%; ">
                                                                   <asp:DropDownList ID="ddlvariant" runat="server" Width="180px">
                                                                         <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                         <asp:ListItem Value="0">No</asp:ListItem>
                                                                     </asp:DropDownList>
                                                                 </td>
                                                                 <td class="style4">  <asp:DropDownList ID="ddlVariantQuantity" runat="server" Width="180px">
                                                                         <asp:ListItem Value="1">Yes</asp:ListItem>
                                                                         <asp:ListItem Value="0">No</asp:ListItem>
                                                                     </asp:DropDownList>
                                                                
                                                             </tr>
                                                             <tr>
                                                                 <td class="style3">
                                                                     &nbsp;</td>
                                                                 <td class="style4">&nbsp;</td>
                                                                 <td style="text-align: left; width: 30%;">
                                                                     &nbsp;</td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="style4">
                                                                     &nbsp;</td>
                                                                 <td class="auto-style11"></td>
                                                                 <td style="text-align: left" class="auto-style12">
                                                                     </td>
                                                             </tr>
                                                             <tr>
                                                                 <td class="auto-style11">&nbsp;</td>
                                                                 <td class="style4">&nbsp;</td>
                                                                 <td align="right" style="width: 30%; text-align: left">
                                                                     <asp:Button ID="btn_save" runat="server" CssClass="btn_submit" OnClick="btn_save_Click" OnClientClick="ClientSideClick(this)" Text="Save" UseSubmitBehavior="false" ValidationGroup="contact" />
                                                                     <asp:Button ID="btn_edit_cnl" runat="server" CssClass="btn_submit" OnClick="btn_edit_cnl_Click" Text="Reset" />
                                                                 </td>
                                                             </tr>
                                                         </table>
                                                         <input id="Button2" style="display: none" type="button" value="button" />
                                                     </ContentTemplate>
                                                      <Triggers>
                            <asp:PostBackTrigger ControlID="btn_save" />
                        </Triggers>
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
                                     </div>
                                     <asp:UpdatePanel ID="upnlJsRunner" runat="server" UpdateMode="Always">
                                         <ContentTemplate>
                                             <asp:PlaceHolder ID="phrJsRunner" runat="server"></asp:PlaceHolder>
                                         </ContentTemplate>
                                     </asp:UpdatePanel>
        </div>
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
