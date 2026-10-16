using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Curb.Models;

namespace Curb
{
    public partial class MySpaces : Page
    {
        protected System.Web.UI.WebControls.Repeater rptSpaces;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadSpaces();
        }

        private void LoadSpaces()
        {
            var list = MockData.GetListedSpaces().ToList();
            var sessionList = Session["MySpaces"] as List<ListedSpace>;
            if (sessionList != null) list.AddRange(sessionList);

            rptSpaces.DataSource = list;
            rptSpaces.DataBind();
        }

        protected void RptSpaces_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            // nothing special required for now
        }
    }
}
