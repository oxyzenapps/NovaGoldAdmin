using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControl_header_contact : System.Web.UI.UserControl
{

    public event EventHandler addnew;
    public event EventHandler editactivity;
    public event EventHandler editrecord;
    public event EventHandler deleterecord;
    public event EventHandler reloadframe;



    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (addnew != null)
        {
            addnew(sender, e);
        }
    }
    protected void lnkEdit_Click(object sender, EventArgs e)
    {
        if (editrecord != null)
        {
            editrecord(sender, e);
        }

    }
      
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        if (deleterecord != null)
        {
            deleterecord(sender, e);
        }
    }
    protected void LinkButton2_Click1(object sender, EventArgs e)
    {
          if (editactivity != null)
        {
            editactivity(sender, e);
        }
    }


    protected void LinkButton3_Click(object sender, EventArgs e)
    {
        if (reloadframe != null)
        {
            reloadframe(sender, e);
        }
    }
}