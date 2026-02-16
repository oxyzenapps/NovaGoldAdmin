using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControl_header : System.Web.UI.UserControl
{
    public event EventHandler addnew;
    public event EventHandler deleterecord;
    public event EventHandler editrecord;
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
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        if (deleterecord != null)
        {
            deleterecord(sender, e);
        }
    }
    protected void lnkEdit_Click(object sender, EventArgs e)
    {
        if (editrecord != null)
        {
            editrecord(sender, e);
        }
    }
}