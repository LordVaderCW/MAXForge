
namespace MAXForge.Controls
{
    partial class MAXForgeButton
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Releases resources owned by the component.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            this.BackColor =
                MAXForgePalette.ButtonBackground;

            this.ForeColor =
                MAXForgePalette.TextPrimary;

            this.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.FlatAppearance.BorderSize = 0;

            this.FlatAppearance.MouseOverBackColor =
                MAXForgePalette.ButtonHover;

            this.FlatAppearance.MouseDownBackColor =
                MAXForgePalette.ButtonPressed;

            this.UseVisualStyleBackColor = false;

            this.Size = new System.Drawing.Size(100, 24);

            this.Text = "Button";
        }

        #endregion
    }
}
