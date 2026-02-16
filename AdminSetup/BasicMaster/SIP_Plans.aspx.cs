using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;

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
                BindInvestmentByID();
                BindCompanyComboID();
                BindInvestmentFrequency();
                BindItemID();
                BindCompoundingFrequency();
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }
    public void BindItemID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlitemid.DataSource = dt;
            ddlitemid.DataTextField = "ItemShortDescription";
            ddlitemid.DataValueField = "ItemID";
            ddlitemid.DataBind();

        }
        else
        {
            ddlitemid.DataSource = null;
            ddlitemid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void binditemVariantid()
    {


        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemVariant '" + ddlitemid.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
      ddlitemvariantid.DataSource = dt;
            ddlitemvariantid.DataTextField = "ItemVariantDescription";
            ddlitemvariantid.DataValueField = "ItemVariantID";
            ddlitemvariantid.DataBind();

        }
        else
        {
            ddlitemvariantid.DataSource = null;
            ddlitemvariantid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void BindCompanyComboID()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec BindCompanyComboID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddlcompanycomboid.DataSource = dt;
            ddlcompanycomboid.DataTextField = "ShortDisplayName";
            ddlcompanycomboid.DataValueField = "CompanyComboID";
            ddlcompanycomboid.DataBind();

        }
        else
        {
            ddlcompanycomboid.DataSource = null;
            ddlcompanycomboid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void BindInvestmentFrequency()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindInvestmentFrequency", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
        ddlinvestmentfrequencyid.DataSource = dt;
            ddlinvestmentfrequencyid.DataTextField = "Frequency";
            ddlinvestmentfrequencyid.DataValueField = "FrequencyID";
            ddlinvestmentfrequencyid.DataBind();

        }
        else
        {
            ddlinvestmentfrequencyid.DataSource = null;
            ddlinvestmentfrequencyid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void BindInvestmentByID()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindInvestmentByID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddlinvestmentbyid.DataSource = dt;
            ddlinvestmentbyid.DataTextField = "InvestmentBy";
            ddlinvestmentbyid.DataValueField = "InvestmentByID";
            ddlinvestmentbyid.DataBind();

        }
        else
        {
            ddlinvestmentbyid.DataSource = null;
            ddlinvestmentbyid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void BindCompoundingFrequency()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindInvestmentFrequency", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcompoundingfrequency.DataSource = dt;
            ddlcompoundingfrequency.DataTextField = "Frequency";
            ddlcompoundingfrequency.DataValueField = "FrequencyID";
            ddlcompoundingfrequency.DataBind();

        }
        else
        {
            ddlcompoundingfrequency.DataSource = null;
            ddlcompoundingfrequency.DataBind();
        }
        dt.Clear();
        sda.Dispose();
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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Company Settings', 'Button2');", true);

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
            //Label lblitemvariantid = (Label)(gvwRecord.Rows[i].FindControl("lblitemvariantid"));
            //Label lblitemclassdeliverydesign = (Label)(gvwRecord.Rows[i].FindControl("lblitemclassdeliverydesign"));
            //Label lblcurrency = (Label)(gvwRecord.Rows[i].FindControl("lblcurrency"));
            //Label lblcharges = (Label)(gvwRecord.Rows[i].FindControl("lblcharges"));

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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Company Settings', 'Button2');", true);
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
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetSIPPlan'" + lbl_srno.ToString() + "'",con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
          txtinvestmentmaturityvalue.Text = dt.Rows[0]["InvestmentMaturityValue"].ToString();
            txtannualinterest.Text = dt.Rows[0]["AnnualInterest"].ToString();
            txtplanname.Text = dt.Rows[0]["PlanName"].ToString();
            txtplanduration.Text = dt.Rows[0]["PlanDuration"].ToString();
          txtplanhtml.Text = dt.Rows[0]["PlanHtml"].ToString();
            ddlinterestpayable.SelectedValue= dt.Rows[0]["InterestPayble"].ToString();
            ddlplantype.SelectedValue = dt.Rows[0]["PlanType"].ToString();
           ddlitemvariantid.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
            ddlcompanycomboid.SelectedValue = dt.Rows[0]["SIPCompanyComboID"].ToString();
         ddlactive.SelectedValue = dt.Rows[0]["Active"].ToString();
           ddlautorenewal.SelectedValue = dt.Rows[0]["AutoRenewal"].ToString();
           ddlautovault.SelectedValue = dt.Rows[0]["AutoVaultTransfer"].ToString();
            ddlcompoundingfrequency.SelectedValue = dt.Rows[0]["CompoundFrequencyID"].ToString();
            ddlinvestmentbyid.SelectedValue = dt.Rows[0]["InvestmentByID"].ToString();
           ddlinvestmentfrequencyid.SelectedValue = dt.Rows[0]["InvestmentFrequencyID"].ToString();
           ddlitemid.SelectedValue = dt.Rows[0]["ItemID"].ToString();
            ddlitemvariantid.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.ShowSIPPlan", con_NovaGold);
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
            string str = "exec NovaGold.dbo.[InsertSIP_Plan] '" + ddlcompanycomboid.SelectedValue + "','" + txtplanname.Text + "','" + txtplanhtml.Text + "','" + ddlitemid.SelectedValue + "','" + ddlitemvariantid.SelectedValue + "','" + ddlplantype.SelectedValue + "','" + txtplanduration.Text + "','" + ddlinvestmentfrequencyid.SelectedValue + "','" + ddlinvestmentbyid.SelectedValue + "','" + ddlinterestpayable.SelectedValue + "','" + txtannualinterest.Text + "','" + ddlcompoundingfrequency.SelectedValue + "','" + txtinvestmentmaturityvalue.Text + "','" + ddlautorenewal.SelectedValue + "','" + ddlautovault.SelectedValue + "','" + ddlactive.SelectedValue + "'";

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
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.UpdateSIP_Plan '" + ViewState["id"] + "','" + ddlcompanycomboid.SelectedValue + "','" + txtplanname.Text + "','" + txtplanhtml.Text+ "','"+ddlitemid.SelectedValue+"','" + ddlitemvariantid.SelectedValue + "','" + ddlplantype.SelectedValue + "','" + txtplanduration.Text+ "','" +ddlinvestmentfrequencyid.SelectedValue + "','" + ddlinvestmentbyid.SelectedValue + "','" +ddlinterestpayable.SelectedValue + "','" + txtannualinterest.Text + "','" + ddlcompoundingfrequency.SelectedValue + "','" + txtinvestmentmaturityvalue.Text + "','" + ddlautorenewal.SelectedValue + "','" +ddlautovault.SelectedValue + "','"+ddlactive.SelectedValue+"'", con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
            }
            else
            {
                MessageBox("Cannot update same Information  ");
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
            SqlCommand cmd = new SqlCommand("delete from NovaGold.dbo.SIP_Plan  where SIPPlanID='" + id + "' ", con_NovaGold);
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
        catch(Exception ex)
        {


        }

    }
    public void clear()
    {

       
        ddlcompanycomboid.ClearSelection();
     ddlinterestpayable.ClearSelection();
    ddlplantype.ClearSelection();
        ddlitemvariantid.ClearSelection();
       ddlinvestmentfrequencyid.ClearSelection();
       ddlautovault.ClearSelection();
        ddlautorenewal.ClearSelection();
        ddlcompoundingfrequency.ClearSelection();
        ddlinvestmentbyid.ClearSelection();
        txtplanname.Text = "";
        txtplanhtml.Text = "";
        txtplanduration.Text = "";
       txtinvestmentmaturityvalue.Text = "";
        txtannualinterest.Text = "";
        ddlactive.ClearSelection();
    }







    protected void ddlitemid_SelectedIndexChanged(object sender, EventArgs e)
    {
        binditemVariantid();
    }
}
