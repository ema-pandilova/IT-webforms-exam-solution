using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IspitJuni
{
    public partial class Najava : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnMon_Click(object sender, EventArgs e)
        {
            Session["name"] = tbName.Text;
            Session["email"] = tbEmail.Text;
            Response.Redirect("Anketa.aspx?institucija=mon");
        }

        protected void btnMer_Click(object sender, EventArgs e)
        {
            Session["name"] = tbName.Text;
            Session["email"] = tbEmail.Text;
            Response.Redirect("Anketa.aspx?institucija=mer");
        }

        protected void btnMz_Click(object sender, EventArgs e)
        {
            Session["name"] = tbName.Text;
            Session["email"] = tbEmail.Text;
            Response.Redirect("Anketa.aspx?institucija=mz");
        }
    }
}