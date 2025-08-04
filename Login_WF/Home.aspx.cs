using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Login_WF
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] != null)
            {
                lblwelcome.Text = "Welcome," + Session["Username"].ToString();
            }
            else
                lblwelcome.Text = "Welcome Guest";
        }
    }
}