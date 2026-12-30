namespace com.insanitydesign.MarkdownViewerPlusPlus.Forms
{
    partial class OptionsPanelHTML
    {
        /// <summary>
        ///
        /// </summary>
        private System.Windows.Forms.GroupBox grpStyles;

        /// <summary>
        ///
        /// </summary>
        protected override void InitializeComponent()
        {
            this.tblLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpStyles = new System.Windows.Forms.GroupBox();
            this.tblStyles = new System.Windows.Forms.TableLayoutPanel();
            this.lblCssStyles = new System.Windows.Forms.Label();
            this.txtCssStyles = new System.Windows.Forms.TextBox();
            this.grpHTMLExport = new System.Windows.Forms.GroupBox();
            this.chkOpenHTMLExport = new System.Windows.Forms.CheckBox();
            this.tblLayout.SuspendLayout();
            this.grpStyles.SuspendLayout();
            this.tblStyles.SuspendLayout();
            this.grpHTMLExport.SuspendLayout();
            this.SuspendLayout();
            //
            // tblLayout
            //
            // Fill layout instead of two Dock=Top group boxes with fixed
            // heights: the Styles row takes all leftover height, the Export
            // row sizes to its content. At high DPI (font scaling) the rows
            // grow with the scaled fonts, so the Custom CSS box can no
            // longer overlap the Styles label above or the Export group
            // below, and resizing the dialog grows the CSS box.
            this.tblLayout.ColumnCount = 1;
            this.tblLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLayout.Controls.Add(this.grpStyles, 0, 0);
            this.tblLayout.Controls.Add(this.grpHTMLExport, 0, 1);
            this.tblLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblLayout.Location = new System.Drawing.Point(0, 0);
            this.tblLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tblLayout.Name = "tblLayout";
            this.tblLayout.RowCount = 2;
            this.tblLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblLayout.Size = new System.Drawing.Size(391, 306);
            this.tblLayout.TabIndex = 0;
            //
            // grpStyles
            //
            this.grpStyles.Controls.Add(this.tblStyles);
            this.grpStyles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStyles.Location = new System.Drawing.Point(0, 0);
            this.grpStyles.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.grpStyles.Name = "grpStyles";
            this.grpStyles.Size = new System.Drawing.Size(391, 250);
            this.grpStyles.TabIndex = 0;
            this.grpStyles.TabStop = false;
            this.grpStyles.Text = "Styles";
            //
            // tblStyles
            //
            this.tblStyles.ColumnCount = 1;
            this.tblStyles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblStyles.Controls.Add(this.lblCssStyles, 0, 0);
            this.tblStyles.Controls.Add(this.txtCssStyles, 0, 1);
            this.tblStyles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblStyles.Location = new System.Drawing.Point(3, 16);
            this.tblStyles.Margin = new System.Windows.Forms.Padding(0);
            this.tblStyles.Name = "tblStyles";
            this.tblStyles.RowCount = 2;
            this.tblStyles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblStyles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblStyles.Size = new System.Drawing.Size(385, 231);
            this.tblStyles.TabIndex = 0;
            //
            // lblCssStyles
            //
            this.lblCssStyles.AutoSize = true;
            this.lblCssStyles.Location = new System.Drawing.Point(7, 3);
            this.lblCssStyles.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            this.lblCssStyles.Name = "lblCssStyles";
            this.lblCssStyles.Size = new System.Drawing.Size(66, 13);
            this.lblCssStyles.TabIndex = 1;
            this.lblCssStyles.Text = "Custom CSS";
            //
            // txtCssStyles
            //
            this.txtCssStyles.AcceptsReturn = true;
            this.txtCssStyles.AcceptsTab = true;
            this.txtCssStyles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCssStyles.Location = new System.Drawing.Point(10, 22);
            this.txtCssStyles.Margin = new System.Windows.Forms.Padding(10, 3, 10, 10);
            this.txtCssStyles.Multiline = true;
            this.txtCssStyles.Name = "txtCssStyles";
            this.txtCssStyles.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCssStyles.Size = new System.Drawing.Size(365, 199);
            this.txtCssStyles.TabIndex = 0;
            //
            // grpHTMLExport
            //
            this.grpHTMLExport.Controls.Add(this.chkOpenHTMLExport);
            this.grpHTMLExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHTMLExport.Location = new System.Drawing.Point(0, 256);
            this.grpHTMLExport.Margin = new System.Windows.Forms.Padding(0);
            this.grpHTMLExport.Name = "grpHTMLExport";
            this.grpHTMLExport.Size = new System.Drawing.Size(391, 50);
            this.grpHTMLExport.TabIndex = 1;
            this.grpHTMLExport.TabStop = false;
            this.grpHTMLExport.Text = "Export";
            //
            // chkOpenHTMLExport
            //
            this.chkOpenHTMLExport.AutoSize = true;
            this.chkOpenHTMLExport.Location = new System.Drawing.Point(10, 20);
            this.chkOpenHTMLExport.Name = "chkOpenHTMLExport";
            this.chkOpenHTMLExport.Size = new System.Drawing.Size(141, 17);
            this.chkOpenHTMLExport.TabIndex = 0;
            this.chkOpenHTMLExport.Text = "Open HTML after export";
            this.chkOpenHTMLExport.UseVisualStyleBackColor = true;
            //
            // OptionsPanelHTML
            //
            // Match the General/PDF panels: font autoscaling was missing
            // here, so at high DPI the fonts grew but the fixed layout
            // heights did not.
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tblLayout);
            this.Name = "OptionsPanelHTML";
            this.Size = new System.Drawing.Size(391, 306);
            this.tblLayout.ResumeLayout(false);
            this.grpStyles.ResumeLayout(false);
            this.tblStyles.ResumeLayout(false);
            this.tblStyles.PerformLayout();
            this.grpHTMLExport.ResumeLayout(false);
            this.grpHTMLExport.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tblLayout;
        private System.Windows.Forms.TableLayoutPanel tblStyles;
        private System.Windows.Forms.Label lblCssStyles;
        private System.Windows.Forms.TextBox txtCssStyles;
        private System.Windows.Forms.GroupBox grpHTMLExport;
        private System.Windows.Forms.CheckBox chkOpenHTMLExport;
    }
}
