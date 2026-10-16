using System;
using System.Web.UI;
using Curb.Models;

namespace Curb.Controls
{
    // Web User Control: StatCard
    public partial class StatCard : UserControl
    {
        // server control fields
        protected global::System.Web.UI.WebControls.Label lblLabel;
        protected global::System.Web.UI.WebControls.Label lblValue;
        protected global::System.Web.UI.WebControls.Label lblCaption;
        public string LabelText { get; set; }
        public string ValueText { get; set; }
        public string CaptionText { get; set; }

        public override void DataBind()
        {
            lblLabel.Text = LabelText;
            lblValue.Text = ValueText;
            lblCaption.Text = CaptionText;
            base.DataBind();
        }
    }
}
