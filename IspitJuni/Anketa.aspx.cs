using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IspitJuni
{
    public partial class Anketa : System.Web.UI.Page
    {

        string institucija;

        string[] monServices = { "Osnovno obrazovanie", "Sredno obrazovanie", "Visoko obrazovanie" };
        string[] merServices = { "Elektricna energija", "Centralno greenje" };
        string[] mzServices = { "Vakcini", "Lekari", "Apteki", "Javno zdravje" };

        protected void Page_Load(object sender, EventArgs e)
        {
            institucija = Request.QueryString["institucija"];
            List<string> services = new List<string>();

            if (institucija == "mon")
            {
                Image1.ImageUrl = "~/Logos/mon.jpg";
                foreach(string monService in monServices)
                {
                    services.Add(monService);
                }
            }
            if (institucija == "mer")
            {
                Image1.ImageUrl = "~/Logos/mer.jpg";
                foreach (string merService in merServices)
                {
                    services.Add(merService);
                }
            }
            if (institucija == "mz")
            {
                Image1.ImageUrl = "~/Logos/mz.jpg";
                foreach (string mzService in mzServices)
                {
                    services.Add(mzService);
                }
            }
            if (!IsPostBack)
            {
                for(int i=0; i<services.Count; i++)
                {
                    lbServices.Items.Add(services[i]);
                    lbGrades.Items.Add($"Vnesi {i + 1}");
                }
            }
        }

        protected void lbServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbGrades.SelectedIndex = lbServices.SelectedIndex;
        }

        protected void lbGrades_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbServices.SelectedIndex = lbGrades.SelectedIndex;
        }

        protected void btnAddGrade_Click(object sender, EventArgs e)
        {
            if(lbGrades.SelectedIndex == -1)
            {
                return;
            }
            int grade;
            if(!int.TryParse(tbGrade.Text, out grade) || grade < 1 || grade > 5)
            {
                lblError.Text = "Invalid grade";
                lblError.Visible = true;
                return;
            }
            lbGrades.Items[lbGrades.SelectedIndex].Text = tbGrade.Text;
            lbGrades.ClearSelection();
            lbServices.ClearSelection();
            tbGrade.Text = "";
            lblError.Visible = false;
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (ListItem item in lbGrades.Items)
            {
                int grade;
                if (!int.TryParse(item.Text, out grade))
                {
                    lblError.Text = "You must enter all the grades";
                    lblError.Visible = true;
                    return;
                }
                sum += grade;
            }
            double avg = (double)sum / lbGrades.Items.Count;
            Session["avg"] = avg;
            Response.Redirect("Rezultati.aspx");
        }
    }
}