using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Data.OleDb;
using System.Data.SqlClient;
using System;
using System.Data;

public partial class AdminSetup_Setting_contact_type : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ode_database"].ToString());
    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
    SqlConnection con_NovaGold = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        HtmlLink linkcss = new HtmlLink();
        //linkcss.Attributes.Add("href", "css/Table.css");
        linkcss.Attributes.Add("type", "text/css");
        linkcss.Attributes.Add("rel", "Stylesheet");
        Page.Header.Controls.Add(linkcss);
        header1.addnew += new EventHandler(header1_addnew);
        header1.editrecord += new EventHandler(header1_editrecord);
        header1.deleterecord += new EventHandler(header1_deleterecord);
        header1.reloadframe += new EventHandler(header1_reloadframe);

        if (Session["login"] != null)
        {
            if (!IsPostBack)
            {

                bindgrid();
                bindInterestPaymentFrequencyID();
                bindPrincipalPaymentFrequencyID();
                bindInterestPaymentID();
                bindPrincipalRepaymentID();
                bindCreditCompanyComboID();
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }
  
    public void searchjs()
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "s1h9l", "$(document).ready(function () { $('#gvwRecord tbody').before('<thead><tr></tr></thead><tfoot><tr></tr></tfoot>'); $('#gvwRecord thead tr,#gvwRecord tfoot tr').append($('#gvwRecord th')); $('#gvwRecord tbody tr:first').remove(); $('#gvwRecord tfoot th').each(function () { var title = $(this).text(); $(this).html('<input type=text placeholder=Search ' + title + ' />'); }); var table = $('#gvwRecord').DataTable({stateSave: false}); table.columns().every(function () { var that = this; $('input', this.footer()).on('keyup change', function () { if (that.search() !== this.value) { that .search(this.value) .draw(); } }); }); });", true);
    }

    protected void Page_LoadComplete(object sender, EventArgs e)
    {
        searchjs();
    }
    void header1_addnew(object sender, EventArgs e)
    {

        clear();
        ViewState["id"] = null;
        //HiddenField1.Value = null;
        UpdatePanel2.Update();
        btn_save.Text = "Save";
        bindgrid();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Credit Products', 'Button2');", true);

    }

    void header1_reloadframe(object sender, EventArgs e)
    {

        Response.Redirect(Page.Request.RawUrl);
    }


    void header1_editrecord(object sender, EventArgs e)
    {

        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));
        
            Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));
         
          
            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
            }

        }
        if (count == 1)
        {
            btn_save.Text = "Update";
            GetRecord(HiddenField1.Value);
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Credit Products', 'Button2');", true);
        }
        else if (count == 0)
        {
            MessageBox("Please select a row.");
        }
        else
        {
            MessageBox("Please select only one row.");
        }

    }

    public void GetRecord(string lbl_srno)
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.CreditProductsProcedure @ProductID='" + lbl_srno.ToString() + "',@flag='GET'", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            CreditCompanyComboID.SelectedValue = dt.Rows[0]["CreditCompanyComboID"].ToString();
            ProductDescription.Text = dt.Rows[0]["ProductDescription"].ToString();
            FCKeditor1.Value = dt.Rows[0]["ProductHTML"].ToString();
            InterestRateType.SelectedValue = dt.Rows[0]["InterestRateType"].ToString();
            FixedRatePA.Text = dt.Rows[0]["FixedRatePA"].ToString();
            FloatingBaseRatePA.Text = dt.Rows[0]["FloatingBaseRatePA"].ToString();
            CreditType.SelectedValue = dt.Rows[0]["CreditType"].ToString();
            PrincipalRepaymentID.SelectedValue = dt.Rows[0]["PrincipalRepaymentID"].ToString();
            InterestPaymentID.SelectedValue = dt.Rows[0]["InterestPaymentID"].ToString();
            PrincipalPaymentFrequencyID.SelectedValue = dt.Rows[0]["PrincipalPaymentFrequencyID"].ToString();
            InterestPaymentFrequencyID.SelectedValue = dt.Rows[0]["InterestPaymentFrequencyID"].ToString();
            MaxCreditMonths.Text = dt.Rows[0]["MaxCreditMonths"].ToString();
            DisplaySortOrder.Text = dt.Rows[0]["DisplaySortOrder"].ToString();

            ViewState["id"] = lbl_srno.ToString();
        }
        UpdatePanel2.Update();
    }

    void header1_deleterecord(object sender, EventArgs e)
    {

        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));
            Label lbl_srno = (Label)gvwRecord.Rows[i].FindControl("lbl_srno");
            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
                deleterecord(HiddenField1.Value);
            }

        }
        bindgrid();
        if (count == 0)
        {
            MessageBox("Please select a row.");
        }
    }

    public void ClearInputs(ControlCollection ctrls)
    {
        foreach (Control ctrl in ctrls)
        {
            if (ctrl is TextBox)
                ((TextBox)ctrl).Text = string.Empty;
            ClearInputs(ctrl.Controls);


            if (ctrl is CheckBox)
                ((CheckBox)ctrl).Text = string.Empty;
            ClearInputs(ctrl.Controls);

            //if (ctrl is Label)
            //    ((Label)ctrl).Text = string.Empty;
            //ClearInputs(ctrl.Controls);

            if (ctrl is DropDownList)
                ((DropDownList)ctrl).ClearSelection();
            //  ClearInputs(ctrl.Controls);
        }


    }
    public void bindgrid()
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
               con_NovaGold.Open();
            }
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.CreditProductsProcedure @flag='SHOW'", con_NovaGold);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            gvwRecord.DataSource = dt;
            gvwRecord.DataBind();
            dt.Clear();
            sda.Dispose();
            if (con_NovaGold.State == ConnectionState.Open)
            {
               con_NovaGold.Close();
            }

        }
        catch(Exception ex)
        {

        }
    }
    protected void gvwRecord_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
        {

            e.Row.Attributes.Add("style", "cursor:pointer;");
            //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridView1, "Select$" + e.Row.RowIndex);
            //ScriptManager.RegisterStartupScript(Page, GetType(), "disp_confirm", "<script>a()</script>", false);
            e.Row.ToolTip = "Click to select this row.";
            // when mouse is over the row, save original color to new attribute, and change it to highlight color
            //  e.Row.Attributes.Add("onClick", String.Format("javascript:__doPostBack('gvwRecord','Select${0}')", e.Row.RowIndex));
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#f3ffe9'");

            // when mouse leaves the row, change the bg color to its original value  
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");
        }
    }
    public void addnewcontact()
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            
            string str = "exec NovaGold.dbo.[CreditProductsProcedure]  @CreditCompanyComboID='" + CreditCompanyComboID.SelectedValue + "',@ProductDescription='" + ProductDescription.Text+ "',@ProductHTML=N'" + FCKeditor1.Value.Replace("'", "`") + "',@InterestRateType='" + InterestRateType.SelectedValue + "',@FixedRatePA='" + FixedRatePA.Text + "',@FloatingBaseRatePA='" + FloatingBaseRatePA.Text+ "',@CreditType='"+ CreditType.SelectedValue + "',@PrincipalRepaymentID='"+ PrincipalRepaymentID.SelectedValue + "',@InterestPaymentID='"+ InterestPaymentID.SelectedValue + "',@PrincipalPaymentFrequencyID='"+ PrincipalPaymentFrequencyID.SelectedValue + "',@InterestPaymentFrequencyID='"+ InterestPaymentFrequencyID.SelectedValue + "',@MaxCreditMonths='"+ MaxCreditMonths.Text + "',@DisplaySortOrder='"+ DisplaySortOrder.Text + "',@flag='INSERT'";

            SqlCommand cmd = new SqlCommand(str, con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Insert successfully");
            }
            else
            {
                MessageBox("Cannot Insert same Information  ");
            }

            cmd.Dispose();
            bindgrid();
            if (con_NovaGold.State == ConnectionState.Open)
            {
                con_NovaGold.Close();
            }
        }
        catch(Exception ex)
        
        {
            MessageBox("There is network problem ");
        }
    }
    public void MessageBox(string msg)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "str", "<script language='javascript'>" + Environment.NewLine + "window.alert('" + msg + "')</script>", false);
    }
    protected void btn_save_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["id"] == null)
            {
                addnewcontact();
                clear();
            }
            else
            {
                EditRecord();
                clear();
            }
        }
        catch
        {
        }
    }

    //fun to edit value
    public void EditRecord()
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
               con_NovaGold.Open();
            }
            string str = "exec NovaGold.dbo.[CreditProductsProcedure]  @ProductID='" + ViewState["id"] + "', @CreditCompanyComboID='" + CreditCompanyComboID.SelectedValue + "',@ProductDescription='" + ProductDescription.Text + "',@ProductHTML=N'" + FCKeditor1.Value.Replace("'", "`") + "',@InterestRateType='" + InterestRateType.SelectedValue + "',@FixedRatePA='" + FixedRatePA.Text + "',@FloatingBaseRatePA='" + FloatingBaseRatePA.Text + "',@CreditType='" + CreditType.SelectedValue + "',@PrincipalRepaymentID='" + PrincipalRepaymentID.SelectedValue + "',@InterestPaymentID='" + InterestPaymentID.SelectedValue + "',@PrincipalPaymentFrequencyID='" + PrincipalPaymentFrequencyID.SelectedValue + "',@InterestPaymentFrequencyID='" + InterestPaymentFrequencyID.SelectedValue + "',@MaxCreditMonths='" + MaxCreditMonths.Text + "',@DisplaySortOrder='" + DisplaySortOrder.Text + "',@flag='UPDATE'";
            SqlCommand cmd = new SqlCommand(str, con_NovaGold);

            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
            }
            else
            {
                MessageBox("Cannot update same Information");
            }
            if (con_NovaGold.State == ConnectionState.Open)
            {
                con_NovaGold.Close();
            }
            bindgrid();
        }
        catch(Exception ex)
        {


        }
    }

    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {
        clear();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
    }

    public void deleterecord(string id)
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            //  SqlCommand cmd = new SqlCommand("update FI_PLR set is_active=0 where rowid='" + ViewState["id"] + "' ", con);
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.CreditProductsProcedure @ProductID='" + id + "',@flag='DELETE' ", con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Delete successfully");
            }
            else
            {
                MessageBox("Cannot delete Information ");


            }

            if (con_NovaGold.State == ConnectionState.Open)
            {
               con_NovaGold.Close();
            }
        }
        catch
        {


        }

    }
    public void bindCreditCompanyComboID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindCreditCompanyDetails", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            CreditCompanyComboID.DataSource = dt;
            CreditCompanyComboID.DataTextField = "CompanyComboName";
            CreditCompanyComboID.DataValueField = "CompanyComboID";
            CreditCompanyComboID.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindPrincipalRepaymentID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindPrincipalRepaymentID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            PrincipalRepaymentID.DataSource = dt;
            PrincipalRepaymentID.DataTextField = "PrincipalRepayment";
            PrincipalRepaymentID.DataValueField = "PrincipalRepaymentID";
            PrincipalRepaymentID.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindInterestPaymentID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindInterestPaymentID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            InterestPaymentID.DataSource = dt;
            InterestPaymentID.DataTextField = "InterestPayment";
            InterestPaymentID.DataValueField = "InterestPaymentID";
            InterestPaymentID.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindPrincipalPaymentFrequencyID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindFrequencyID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            PrincipalPaymentFrequencyID.DataSource = dt;
            PrincipalPaymentFrequencyID.DataTextField = "Frequency";
            PrincipalPaymentFrequencyID.DataValueField = "FrequencyID";
            PrincipalPaymentFrequencyID.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindInterestPaymentFrequencyID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindFrequencyID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            InterestPaymentFrequencyID.DataSource = dt;
            InterestPaymentFrequencyID.DataTextField = "Frequency";
            InterestPaymentFrequencyID.DataValueField = "FrequencyID";
            InterestPaymentFrequencyID.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void clear()
    {
        CreditCompanyComboID.ClearSelection();
        ProductDescription.Text = "";
        InterestRateType.ClearSelection();
        FixedRatePA.Text = "";
        FloatingBaseRatePA.Text = "";
        CreditType.ClearSelection();
        PrincipalRepaymentID.ClearSelection();
        InterestPaymentID.ClearSelection();
        PrincipalPaymentFrequencyID.ClearSelection();
        InterestPaymentFrequencyID.ClearSelection();
        MaxCreditMonths.Text = "";
        DisplaySortOrder.Text = "";
        FCKeditor1.Value = "";
    }
   
}
