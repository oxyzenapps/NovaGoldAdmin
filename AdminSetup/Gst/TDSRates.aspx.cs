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
    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ode_database"].ToString());
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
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
                BindCountryCode();
                Bind_TDSIS();
                select_TDSCollection_By();
                select_TDSCollection_From();
                Bind_CompanyTaxStatusID();
                Bind_CitizenshipTypeID();
                Bind_Currency_Country();

                ddlcollectedbyentitytypeid.Visible = false;
                RequiredFieldValidator43.Enabled = false;
                txtcollectedbyentitytypeid.Visible = true;
                RequiredFieldValidator63.Enabled = true;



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
        select_TDSCollection_By();
        select_TDSCollection_From(); 
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock(' TDS Rates ', 'Button2');", true);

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
            Label lbl_srno = (Label)gvwRecord.Rows[i].FindControl("lbl_srno");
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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock(' TDS Rates ', 'Button2');", true);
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
        try
        {
            SqlDataAdapter adp = new SqlDataAdapter(" exec ODE.dbo.[get_TDSRates] " + lbl_srno + "", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ViewState["id"] = lbl_srno;


                ddlcountrycode.SelectedValue = dt.Rows[0]["CountryCode"].ToString();
                ddltdsid.SelectedValue = dt.Rows[0]["TDSID"].ToString();
                ddltdscollectionby.SelectedValue = dt.Rows[0]["TDSCollectionBy"].ToString();
                select_TDSCollection_By();
                ddlcollectedbyentitytypeid.SelectedValue = dt.Rows[0]["CollectedbyEntityTypeID"].ToString();
                txtcollectedbyentitytypeid.Text = dt.Rows[0]["CollectedbyEntityTypeID"].ToString();
                ddltdscollectedfrom.SelectedValue = dt.Rows[0]["TDSCollectedFrom"].ToString();
                select_TDSCollection_From();
                ddlcitizenshiptypeid.SelectedValue = dt.Rows[0]["CitizenshipTypeID"].ToString();
                ddlcompanytaxstatusid.SelectedValue = dt.Rows[0]["CompanyTaxStatusID"].ToString();
                ddlcollectedfromentitytypeid.SelectedValue = dt.Rows[0]["CollectedFromEntityTypeID"].ToString();
                txtcollectedfromentitytypeid.Text = dt.Rows[0]["CollectedbyEntityTypeID"].ToString();
                txttdspercentage.Text = dt.Rows[0]["TDSPercentage"].ToString();
                txtroundoff.Text = dt.Rows[0]["RoundOff"].ToString();
                ddlcurrency.SelectedValue = dt.Rows[0]["Currency"].ToString();
                txtthresholdvalue.Text = dt.Rows[0]["ThresholdValue"].ToString();
                ddlthresholdon.SelectedValue = dt.Rows[0]["Thresholdon"].ToString();
                ddlthresholdperiod.SelectedValue = dt.Rows[0]["Thresholdperiod"].ToString();
                txtfromdate.Text = dt.Rows[0]["FromDate"].ToString();
                txttodate.Text = dt.Rows[0]["ToDate"].ToString();


            }
            
            UpdatePanel2.Update();
        }
        catch
        {

        }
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
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataAdapter sda = new SqlDataAdapter(@"exec ODE.dbo.[show_TDSRates]", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            gvwRecord.DataSource = dt;
            gvwRecord.DataBind();
            dt.Clear();
            sda.Dispose();
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

        }
        catch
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
        string by,from;
        try
        {

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (ddltdscollectionby.SelectedValue == "Individual")
            {
                by = txtcollectedbyentitytypeid.Text;
                string[] id1 = by.Split(':');
                by = id1[1].Trim();
            }
            else
            {
               by = ddlcollectedbyentitytypeid.SelectedValue;
            }
            if(ddltdscollectedfrom.SelectedValue=="Individual")
            {
                from = txtcollectedfromentitytypeid.Text;
                string[] id2 = from.Split(':');
                from = id2[1].Trim();
            }
            else
            {
                from = ddlcollectedfromentitytypeid.SelectedValue;
            }




            SqlCommand cmd = new SqlCommand("exec ODE.dbo.[insert_TDSRates] '" + ddlcountrycode.SelectedValue + "','" + ddltdsid.SelectedValue + "','" + ddltdscollectionby.SelectedValue + "','" + by + "','" + ddltdscollectedfrom.SelectedValue + "','" + ddlcitizenshiptypeid.SelectedValue + "','" + ddlcompanytaxstatusid.SelectedValue + "','" + from+ "','" + txttdspercentage.Text + "','" + txtroundoff.Text + "','" + ddlcurrency.SelectedValue + "','" + txtthresholdvalue.Text + "','" + ddlthresholdon.SelectedValue + "','" + ddlthresholdperiod.SelectedValue + "','" + txtfromdate.Text + "','" + txttodate.Text + "'", con);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Insert Successfully");
            }
            else
            {
                MessageBox("Can't Insert Same Information");
            }

            cmd.Dispose();
            bindgrid();
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        catch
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
        string by, from;
        try
        {

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (ddltdscollectionby.SelectedValue == "Individual")
            {
                by = txtcollectedbyentitytypeid.Text;
                string[] id1 = by.Split(':');
                by = id1[1].Trim();
            }
            else
            {
                by = ddlcollectedbyentitytypeid.SelectedValue;
            }
            if (ddltdscollectedfrom.SelectedValue == "Individual")
            {
                from = txtcollectedfromentitytypeid.Text;
                string[] id2 = from.Split(':');
                from = id2[1].Trim();
            }
            else
            {
                from = ddlcollectedfromentitytypeid.SelectedValue;
            }

            SqlCommand cmd = new SqlCommand("exec ODE.dbo.[update_TDSRates] '" + ViewState["id"] + "','" + ddlcountrycode.SelectedValue + "','" + ddltdsid.SelectedValue + "','" + ddltdscollectionby.SelectedValue + "','" + by + "','" + ddltdscollectedfrom.SelectedValue + "','" + ddlcitizenshiptypeid.SelectedValue + "','" + ddlcompanytaxstatusid.SelectedValue + "','" + from + "','" + txttdspercentage.Text + "','" + txtroundoff.Text + "','" + ddlcurrency.SelectedValue + "','" + txtthresholdvalue.Text + "','" + ddlthresholdon.SelectedValue + "','" + ddlthresholdperiod.SelectedValue + "','" + txtfromdate.Text + "','" + txttodate.Text + "'", con);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
            }
            else
            {
                MessageBox("Cannot update same Information");
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            bindgrid();
        }
        catch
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
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            //  SqlCommand cmd = new SqlCommand("update FI_PLR set is_active=0 where rowid='" + ViewState["id"] + "' ", con);
            SqlCommand cmd = new SqlCommand("delete from  ODE.dbo.TDSRates  where TDSRatesID='" + id + "' ", con);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Delete successfully");
            }
            else
            {
                MessageBox("Cannot delete Information ");


            }

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        catch
        {


        }

    }
    public void clear()
    {

        ddlcountrycode.ClearSelection();
        ddltdsid.ClearSelection();
        ddltdscollectionby.ClearSelection();
        txtcollectedbyentitytypeid.Text = "";
        ddlcollectedbyentitytypeid.ClearSelection();
        ddltdscollectedfrom.ClearSelection();
        ddlcitizenshiptypeid.ClearSelection();
        ddlcompanytaxstatusid.ClearSelection();
        ddlcollectedfromentitytypeid.ClearSelection();
        txtcollectedfromentitytypeid.Text = "";
        txttdspercentage.Text = "";
        txtroundoff.Text = "";
        ddlcurrency.ClearSelection();
        txtthresholdvalue.Text = "";
        ddlthresholdon.Text = "";
        ddlthresholdperiod.Text = "";
        txtfromdate.Text = "";
        txttodate.Text = "";



    }

    public void BindCountryCode()
    {
        try
        {
            SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_CountryCode] ", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ddlcountrycode.DataSource = dt;
                ddlcountrycode.DataTextField = "idd_prefix";
                ddlcountrycode.DataValueField = "country_id";
                ddlcountrycode.DataBind();

            }

        }

        catch
        {


        }
    }
    public void Bind_TDSIS()
    {
        try
        {
            SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_TDSID] ", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ddltdsid.DataSource = dt;
                ddltdsid.DataTextField = "TDSDescription";
                ddltdsid.DataValueField = "TDSID";
                ddltdsid.DataBind();

            }

        }

        catch
        {


        }
    }
    protected void ddlcollectionby_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlcollectedbyentitytypeid.ClearSelection();
        txtcollectedbyentitytypeid.Text = "";
        select_TDSCollection_By();
    }

    public void select_TDSCollection_By()
    {
        if (ddltdscollectionby.SelectedValue == "Individual")
        {
            ddlcollectedbyentitytypeid.Visible = false;
            txtcollectedbyentitytypeid.Visible = true;
            RequiredFieldValidator63.Enabled = true;
            RequiredFieldValidator43.Enabled = false;

            //Bind_Individual_Contact_By();
        }
        if (ddltdscollectionby.SelectedValue == "Firm Company")
        {
            txtcollectedbyentitytypeid.Visible = false;
            ddlcollectedbyentitytypeid.Visible = true;
            RequiredFieldValidator63.Enabled = false;
            RequiredFieldValidator43.Enabled = true;
            
            Bind_Company_Contact_By();
        }
    }


    protected void ddltdscollectedfrom_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlcollectedfromentitytypeid.ClearSelection();
        txtcollectedfromentitytypeid.Text = "";
        select_TDSCollection_From();
    }

    public void select_TDSCollection_From()
    {
        if (ddltdscollectedfrom.SelectedValue == "Individual")
        {
            ddlcollectedfromentitytypeid.Visible = false;
            txtcollectedfromentitytypeid.Visible = true;
            RequiredFieldValidator58.Enabled = false;
            RequiredFieldValidator64.Enabled = true;
            //Bind_Individual_Contact_From();
        }
        if (ddltdscollectedfrom.SelectedValue == "Firm Company")
        {
            txtcollectedfromentitytypeid.Visible = false;
            ddlcollectedfromentitytypeid.Visible = true;
            RequiredFieldValidator58.Enabled = true;
            RequiredFieldValidator64.Enabled = false;
            Bind_Company_Contact_From();
        }
    }

    public void Bind_Individual_Contact_By()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Individual_contact] ", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ddlcollectedbyentitytypeid.DataSource = dt;
                ddlcollectedbyentitytypeid.DataTextField = "full_name";
                ddlcollectedbyentitytypeid.DataValueField = "applicant_id";
                ddlcollectedbyentitytypeid.DataBind();

            }
    }
    public void Bind_Company_Contact_By()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Company_contact] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcollectedbyentitytypeid.DataSource = dt;
            ddlcollectedbyentitytypeid.DataTextField = "name";
            ddlcollectedbyentitytypeid.DataValueField = "Company_ID";
            ddlcollectedbyentitytypeid.DataBind();

        }
    }

    public void Bind_Individual_Contact_From()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Individual_contact] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcollectedfromentitytypeid.DataSource = dt;
            ddlcollectedfromentitytypeid.DataTextField = "full_name";
            ddlcollectedfromentitytypeid.DataValueField = "applicant_id";
            ddlcollectedfromentitytypeid.DataBind();

        }
    }
    public void Bind_Company_Contact_From()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Company_contact] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcollectedfromentitytypeid.DataSource = dt;
            ddlcollectedfromentitytypeid.DataTextField = "name";
            ddlcollectedfromentitytypeid.DataValueField = "Company_ID";
            ddlcollectedfromentitytypeid.DataBind();

        }
    }




    public void Bind_CompanyTaxStatusID()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_CompanyTaxStatusID] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcompanytaxstatusid.DataSource = dt;
            ddlcompanytaxstatusid.DataTextField = "TaxStatusDescription";
            ddlcompanytaxstatusid.DataValueField = "TaxStatusID";
            ddlcompanytaxstatusid.DataBind();

        }
    }

    public void Bind_CitizenshipTypeID()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Citizenship_typeid] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcitizenshiptypeid.DataSource = dt;
            ddlcitizenshiptypeid.DataTextField = "Citizenship_desc";
            ddlcitizenshiptypeid.DataValueField = "Citizenship_typeid";
            ddlcitizenshiptypeid.DataBind();

        }
    }

    public void Bind_Currency_Country()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Currency_Country] ", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcurrency.DataSource = dt;
            ddlcurrency.DataTextField = "name";
            ddlcurrency.DataValueField = "currency";
            ddlcurrency.DataBind();

        }
    }
}
