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
                Bind_Rate_HarmonicCode();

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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock(' GST Assessable Values ', 'Button2');", true);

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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock(' GST Assessable Values ', 'Button2');", true);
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
            SqlDataAdapter adp = new SqlDataAdapter(" exec ODE.dbo.[get_GSTAssessableValues] " + lbl_srno + "", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                ddlharmoniccode.SelectedValue = dt.Rows[0]["HarmonicCode"].ToString();
                ddlcountrycode.SelectedValue = dt.Rows[0]["CountryCode"].ToString();
                bindgstrates();
                ddlgstratecode.SelectedValue = dt.Rows[0]["GSTRateShortCode"].ToString();
                txtaccessablevalue.Text = dt.Rows[0]["AssessableValue"].ToString();
                ddlinputsetofallowed.SelectedValue = dt.Rows[0]["InputSetoffAllowed"].ToString();
                ddlinputcreditofexceedoutput.SelectedValue = dt.Rows[0]["InputCredittoExceedOutput"].ToString();
                txtfromdate.Text = dt.Rows[0]["FromDate"].ToString();
                txttodate.Text = dt.Rows[0]["ToDate"].ToString();



                ViewState["id"] = lbl_srno;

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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec ODE.dbo.[show_GSTAssessableValues]", con);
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
        try
        {

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand("exec ODE.dbo.insert_GSTAssessableValues '" + ddlharmoniccode.SelectedValue + "','" + ddlcountrycode.SelectedValue + "','" + ddlgstratecode.SelectedValue + "','" + txtaccessablevalue.Text + "','" + ddlinputsetofallowed.SelectedValue + "','" + ddlinputcreditofexceedoutput.SelectedValue + "','" + txtfromdate.Text + "','" + txttodate.Text + "'", con);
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
        try
        {

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand("exec ODE.dbo.[update_GSTAssessableValues] '" + ViewState["id"] + "','" + ddlharmoniccode.SelectedValue + "','" + ddlcountrycode.SelectedValue + "','" + ddlgstratecode.SelectedValue + "','" + txtaccessablevalue.Text + "','" + ddlinputsetofallowed.SelectedValue + "','" + ddlinputcreditofexceedoutput.SelectedValue + "','" + txtfromdate.Text + "','" + txttodate.Text + "'", con);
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
            SqlCommand cmd = new SqlCommand("delete from  ODE.dbo.GSTAssessableValues  where GSTAssessableValuesID='" + id + "' ", con);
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
        ddlharmoniccode.ClearSelection();
        ddlcountrycode.ClearSelection();
        bindgstrates();
        txtaccessablevalue.Text = "";
        ddlinputsetofallowed.ClearSelection();
        ddlinputcreditofexceedoutput.ClearSelection();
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
    public void Bind_Rate_HarmonicCode()
    {

            SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.[bind_Rate_HarmonicCode] ", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);
                ddlharmoniccode.DataSource = dt;
                ddlharmoniccode.DataTextField = "HarmonicCode_text";
                ddlharmoniccode.DataValueField = "HarmonicCode";
                ddlharmoniccode.DataBind();

    }


    protected void ddlcountrycode_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindgstrates();
    }

    public void bindgstrates()
    {
        try
        {
            SqlDataAdapter adp = new SqlDataAdapter(" exec ode.dbo.bindgstrates @CountryCode='" + ddlcountrycode.SelectedItem.Value + "'", con);
            DataTable dt = new DataTable();
            adp.Fill(dt);

            ddlgstratecode.DataSource = dt;
            ddlgstratecode.DataTextField = "GSTRateShortCode";
            ddlgstratecode.DataValueField = "GSTRateShortCode";
            ddlgstratecode.DataBind();



        }

        catch
        {


        }
    }
}
