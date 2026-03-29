using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IspitJuni
{
    public partial class Rezultati : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string name = Session["name"].ToString() ?? "";
            string email = Session["email"].ToString() ?? "";
            string avg = Session["avg"].ToString() ?? "0";
            Results.Text = $"{name}, Ви благодариме за користење на нашиот систем. Вашиот просек на задоволство изнесува {avg}. За дополнителни информации ќе ве контактираме на {email}.";
        }
    }
}