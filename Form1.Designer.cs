using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsFormsApplication8
{
    partial class Form1 : Form
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.AutoScaleMode = AutoScaleMode.Font;
        }
    }
}