<%@ Control Language="C#" AutoEventWireup="true" CodeFile="header.ascx.cs" Inherits="UserControl_header" %>

<table cellpadding="0" cellspacing="0" style="width: 100%">
                                                        <tr>
                                                            <td id="Td3" style="font-size: 11px; width: 1049px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif">
                                                            <table cellpadding="0" cellspacing="0" class="Groups">
                                                                    <tr>
                                                                        <td id="Td1" class="SearchBarActivator" style="padding-right: 1px; padding-left: 1px;
                                                                            font-size: 11px; padding-bottom: 0px; color: rgb(0,0,0); padding-top: 1px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap">
                                                                            <a id="A1" href="javascript:" onclick="$find('ctl00_PageContentPlaceHolder_view1Extender')._toggleSearchBar();return false;"
                                                                                title="Show Advanced Search"><span style="background-position: 50% 50%; display: block;
                                                                                    background-image: url(http://demo.codeontime.com/Northwind/App_Themes/_Shared/QuickFind.gif);
                                                                                    width: 16px; cursor: pointer; height: 16px"></span></a>
                                                                        </td>
                                                                        <td id="Td2" class="QuickFind" style="padding-right: 1px; padding-left: 1px; font-size: 11px;
                                                                            padding-bottom: 0px; color: rgb(0,0,0); padding-top: 0px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="Type to search the records and press Enter">
                                                                            <div class="QuickFind" style="border-right: silver 1px solid; padding-right: 1px;
                                                                                border-top: silver 1px solid; margin-top: 0px; padding-left: 5px; padding-bottom: 2px;
                                                                                border-left: silver 1px solid; padding-top: 1px; border-bottom: silver 1px solid;
                                                                                height: 18px; background-color: white">
                                                                                <table cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                                            white-space: nowrap">
                                                                                            <input id="Text1" class="Empty" style="border-top-width: 0px; padding-right: 4px;
                                                                                                padding-left: 0px; border-left-width: 0px; font-size: 11px; border-bottom-width: 0px;
                                                                                                padding-bottom: 0px; margin: 0px; width: 96px; color: rgb(105,105,105); padding-top: 0px;
                                                                                                font-style: italic; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                                                height: 18px; border-right-width: 0px" tabindex="197" type="text" value="Quick Find" /></td>
                                                                                        <td class="Button" style="font-size: 11px; color: rgb(0,0,0); padding-top: 1px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                                            white-space: nowrap">
                                                                                            <a href="" onclick="$find('ctl00_PageContentPlaceHolder_view1Extender').quickFind();return false;">
                                                                                                <span style="background-position: -13px 0px; display: block; font-size: 1px; background-image: url('http://demo.codeontime.com/Northwind/App_Themes/_Shared/Search.gif');
                                                                                                    width: 13px; cursor: pointer; ">&nbsp;</span></a></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </div>
                                                                        </td>
                                                                        <td class="Divider" style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap">
                                                                            <div style="border-right: rgb(201,208,218) 1px solid; background-position: 50% 50%;
                                                                                background-image: none; width: 1px; height: 21px">
                                                                            </div>
                                                                        </td>
                                                                        <td class="buttonclass" onclick="if(this._skip)this._skip=null;else $find('ctl00_PageContentPlaceHolder_view1Extender').executeAction('ActionBar',0,null,0)"
                                                                            onmouseout="$hideHover(this)" onmouseover='$showHover(this,"ctl00_PageContentPlaceHolder_view1Extender$0$ActionGroup$0","ActionGroup")'
                                                                            style="padding-right: 9px; padding-left: 4px; font-size: 11px; padding-bottom: 3px;
                                                                            color: rgb(0,0,0); padding-top: 3px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="Create a new Suppliers record.">
                                                                            <span class="Outer" style="padding-right: 0px; background-position: 100% 50%; display: block;
                                                                                background-image: n one; margin: -1px 0px 0px"><span class="FlatGroupIcon NewIcon"
                                                                                    style="background-position: 3px 50%; margin-top: -2px! important; display: inline-block;
                                                                                    padding-left: 20px; background-image: url(http://demo.codeontime.com/Northwind/App_Themes/_Shared/New.gif);
                                                                                    padding-top: 1px; background-repeat: no-repeat;">&nbsp;</span><a href="javascript:"  
                                                                                        
                                                                                        style="color: rgb(51,51,51)" tabindex="198" onclick="openDialogAndBlock('Add Customer', 'Button2')"></a>
                                                                                        <asp:LinkButton ID="LinkButton1"
                                                                                    runat="server" OnClick="LinkButton1_Click" Style="color: rgb(51,51,51)" TabIndex="198">Add New</asp:LinkButton>
                                                                                        </span></td>
                                                                        <td class="Divider" style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap; width: 2px;">
                                                                            <div style="border-right: rgb(201,208,218) 1px solid; background-position: 50% 50%;
                                                                                background-image: none; width: 1px; height: 21px">
                                                                            </div>
                                                                        </td>
                                                                        <td class="buttonclass" onclick="if(this._skip)this._skip=null;else $find('ctl00_PageContentPlaceHolder_view1Extender').executeAction('ActionBar',0,null,1)"
                                                                            onmouseout="$hideHover(this)" onmouseover='$showHover(this,"ctl00_PageContentPlaceHolder_view1Extender$1$ActionGroup$0","ActionGroup")'
                                                                            style="padding-right: 9px; padding-left: 4px; font-size: 11px; padding-bottom: 3px;
                                                                            color: rgb(0,0,0); padding-top: 3px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="">
                                                                            <span class="Outer" style="padding-right: 0px; background-position: 100% 50%; display: block;
                                                                                background-image: none; margin: -1px 0px 0px">
                                                                                <span class="FlatGroupIcon EditIcon"
                                                                                    style="background-position: 3px 50%; margin-top: -2px! important;
                                                                                    padding-left: 20px; background-image: url(http://demo.codeontime.com/Northwind/App_Themes/_Shared/Edit.gif);
                                                                                    padding-top: 1px; background-repeat: no-repeat;">&nbsp;</span> <asp:LinkButton ID="lnkEdit"
                                                                                    runat="server"  Style="color: rgb(51,51,51)" TabIndex="198" OnClick="lnkEdit_Click">Edit</asp:LinkButton></span></td>
                                                                                        
                                                                        <td class="Divider" onclick="if(this._skip)this._skip=null;else $find('ctl00_PageContentPlaceHolder_view1Extender').executeAction('ActionBar',0,null,1)"
                                                                            onmouseout="$hideHover(this)" onmouseover='$showHover(this,"ctl00_PageContentPlaceHolder_view1Extender$1$ActionGroup$0","ActionGroup")'
                                                                            style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="">
                                                                            <div style="border-right: rgb(201,208,218) 1px solid; background-position: 50% 50%;
                                                                                background-image: none; width: 1px; height: 21px">
                                                                            </div>
                                                                        </td>
                                                                        <td class="buttonclass" onclick="if(this._skip)this._skip=null;else $find('ctl00_PageContentPlaceHolder_view1Extender').executeAction('ActionBar',1,null,1)"
                                                                            onmouseout="$hideHover(this)" onmouseover='$showHover(this,"ctl00_PageContentPlaceHolder_view1Extender$1$ActionGroup$1","ActionGroup")'
                                                                            style="padding-right: 9px; padding-left: 4px; font-size: 11px; padding-bottom: 3px;
                                                                            color: rgb(0,0,0); padding-top: 3px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="">
                                                                            <span class="Outer" style="padding-right: 0px; background-position: 100% 50%; display: block;
                                                                                background-image: none; margin: -1px 0px 0px"><span class="FlatGroupIcon DeleteIcon"
                                                                                    style="background-position: 3px 50%; margin-top: -2px! important; display: inline-block;
                                                                                    padding-left: 20px; background-image: url(http://demo.codeontime.com/Northwind/App_Themes/_Shared/Delete.gif);
                                                                                    padding-top: 1px; background-repeat: no-repeat;" id="SPAN1">&nbsp;</span><asp:LinkButton ID="lnkDelete" runat="server" style="color: rgb(51,51,51)" tabindex="200" OnClick="lnkDelete_Click" OnClientClick="return confirm('Do you want to delete selected record ?');">Delete</asp:LinkButton></span>
                                                                                        
                                                                                        </td>
                                                                        <td class="Divider" style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap">
                                                                            <div style="border-right: rgb(201,208,218) 1px solid; background-position: 50% 50%;
                                                                                background-image: none; width: 1px; height: 21px">
                                                                            </div>
                                                                        </td>
                                                                        <td class="buttonclass" onclick="if(this._skip)this._skip=null;else $find('ctl00_PageContentPlaceHolder_view1Extender').executeAction('ActionBar',1,null,1)"
                                                                            onmouseout="$hideHover(this)" onmouseover='$showHover(this,"ctl00_PageContentPlaceHolder_view1Extender$1$ActionGroup$1","ActionGroup")'
                                                                            style="padding-right: 9px; padding-left: 4px; font-size: 11px; padding-bottom: 3px;
                                                                            color: rgb(0,0,0); padding-top: 3px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap" title="">
                                                                            <span class="Outer" style="padding-right: 0px; background-position: 100% 50%; display: block;
                                                                                background-image: none; margin: -1px 0px 0px; color: rgb(51,51,51);"><span class="FlatGroupIcon DeleteIcon"
                                                                                    style="background-position: 3px 50%; margin-top: -2px! important; display: inline-block;
                                                                                    padding-left: 20px; background-image: url(http://demo.codeontime.com/Northwind/App_Themes/_Shared/Delete.gif);
                                                                                    padding-top: 1px; background-repeat: no-repeat;">&nbsp;</span><a href="javascript:"  style="color: rgb(51,51,51)"  onclick="tableToExcel('testTable', 'W3C Example Table')"><span
                                                                                        style="color: #4682b4"></span>Export</a></span></td>
                                                                        <td class="Divider" style="font-size: 11px; color: rgb(0,0,0); font-family: 'lucida grande', tahoma, verdana, arial, sans-serif;
                                                                            white-space: nowrap">
                                                                            <div style="border-right: rgb(201,208,218) 1px solid; background-position: 50% 50%;
                                                                                background-image: none; width: 1px; height: 21px">
                                                                            </div>
                                                                        </td>
                                                                      
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                              <td class="ViewSelectorControl" style="padding-right: 0px; padding-left: 0px; font-size: 11px;
                                                                padding-bottom: 1px; color: rgb(0,0,0); padding-top: 1px; font-family: 'lucida grande', tahoma, verdana, arial, sans-serif">
                                                            </td>
                                                            </tr>

                                                            </table>