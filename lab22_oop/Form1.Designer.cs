using System.Drawing.Printing;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace lab22_oop
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        menuStrip1 = new MenuStrip();
        mnuFile = new ToolStripMenuItem();
        mnuNew = new ToolStripMenuItem();
        mnuOpen = new ToolStripMenuItem();
        mnuSave = new ToolStripMenuItem();
        mnuSaveAs = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        mnuExit = new ToolStripMenuItem();
        mnuEdit = new ToolStripMenuItem();
        mnuCut = new ToolStripMenuItem();
        mnuCopy = new ToolStripMenuItem();
        mnuPaste = new ToolStripMenuItem();
        mnuDelete = new ToolStripMenuItem();
        toolStripSeparator2 = new ToolStripSeparator();
        mnuSelectAll = new ToolStripMenuItem();
        toolStripSeparator3 = new ToolStripSeparator();
        mnuFind = new ToolStripMenuItem();
        mnuFormat = new ToolStripMenuItem();
        mnuFont = new ToolStripMenuItem();
        mnuColor = new ToolStripMenuItem();
        toolStripSeparator8 = new ToolStripSeparator();
        mnuAlignLeft = new ToolStripMenuItem();
        mnuAlignCenter = new ToolStripMenuItem();
        mnuAlignRight = new ToolStripMenuItem();
        toolStripSeparator9 = new ToolStripSeparator();
        mnuInsertImage = new ToolStripMenuItem();
        mnuWindow = new ToolStripMenuItem();
        mnuCascade = new ToolStripMenuItem();
        mnuTileHorizontal = new ToolStripMenuItem();
        mnuTileVertical = new ToolStripMenuItem();
        mnuArrangeIcons = new ToolStripMenuItem();
        mnuLanguage = new ToolStripMenuItem();
        mnuLangUk = new ToolStripMenuItem();
        mnuLangEn = new ToolStripMenuItem();
        mnuLangDe = new ToolStripMenuItem();
        mnuHelp = new ToolStripMenuItem();
        mnuAbout = new ToolStripMenuItem();
        toolStrip1 = new ToolStrip();
        tbNew = new ToolStripButton();
        tbOpen = new ToolStripButton();
        tbSave = new ToolStripButton();
        toolStripSeparator4 = new ToolStripSeparator();
        tbCut = new ToolStripButton();
        tbCopy = new ToolStripButton();
        tbPaste = new ToolStripButton();
        toolStripSeparator6 = new ToolStripSeparator();
        tbAlignLeft = new ToolStripButton();
        tbAlignCenter = new ToolStripButton();
        tbAlignRight = new ToolStripButton();
        toolStripSeparator7 = new ToolStripSeparator();
        tbInsertImage = new ToolStripButton();
        tbHighlight = new ToolStripButton();
        toolStrip2 = new ToolStrip();
        tb2Open = new ToolStripButton();
        tb2Save = new ToolStripButton();
        toolStripSeparator10 = new ToolStripSeparator();
        tb2Bold = new ToolStripButton();
        tb2Italic = new ToolStripButton();
        tb2Underline = new ToolStripButton();
        toolStripSeparator11 = new ToolStripSeparator();
        cmbFontFamily = new ToolStripComboBox();
        cmbFontSize = new ToolStripComboBox();
        openFileDialog1 = new OpenFileDialog();
        saveFileDialog1 = new SaveFileDialog();
        fontDialog1 = new FontDialog();
        colorDialog1 = new ColorDialog();
        openFileDialogImage = new OpenFileDialog();
        pnlSearch = new Panel();
        btnFindClose = new Button();
        btnFindNext = new Button();
        chkMatchCase = new CheckBox();
        chkWholeWord = new CheckBox();
        txtSearch = new TextBox();
        lblSearch = new Label();
        menuStrip1.SuspendLayout();
        toolStrip1.SuspendLayout();
        toolStrip2.SuspendLayout();
        pnlSearch.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.ImageScalingSize = new Size(20, 20);
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuEdit, mnuFormat, mnuWindow, mnuLanguage, mnuHelp });
        resources.ApplyResources(menuStrip1, "menuStrip1");
        menuStrip1.MdiWindowListItem = mnuWindow;
        menuStrip1.Name = "menuStrip1";
        // 
        // mnuFile
        // 
        mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuSave, mnuSaveAs, toolStripSeparator1, mnuExit });
        mnuFile.Name = "mnuFile";
        resources.ApplyResources(mnuFile, "mnuFile");
        // 
        // mnuNew
        // 
        mnuNew.Name = "mnuNew";
        resources.ApplyResources(mnuNew, "mnuNew");
        mnuNew.Click += mnuNew_Click;
        // 
        // mnuOpen
        // 
        mnuOpen.Name = "mnuOpen";
        resources.ApplyResources(mnuOpen, "mnuOpen");
        mnuOpen.Click += mnuOpen_Click;
        // 
        // mnuSave
        // 
        mnuSave.Name = "mnuSave";
        resources.ApplyResources(mnuSave, "mnuSave");
        mnuSave.Click += mnuSave_Click;
        // 
        // mnuSaveAs
        // 
        mnuSaveAs.Name = "mnuSaveAs";
        resources.ApplyResources(mnuSaveAs, "mnuSaveAs");
        mnuSaveAs.Click += mnuSaveAs_Click;
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        resources.ApplyResources(toolStripSeparator1, "toolStripSeparator1");
        // 
        // mnuExit
        // 
        mnuExit.Name = "mnuExit";
        resources.ApplyResources(mnuExit, "mnuExit");
        mnuExit.Click += mnuExit_Click;
        // 
        // mnuEdit
        // 
        mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuCut, mnuCopy, mnuPaste, mnuDelete, toolStripSeparator2, mnuSelectAll, toolStripSeparator3, mnuFind });
        mnuEdit.Name = "mnuEdit";
        resources.ApplyResources(mnuEdit, "mnuEdit");
        // 
        // mnuCut
        // 
        mnuCut.Name = "mnuCut";
        resources.ApplyResources(mnuCut, "mnuCut");
        mnuCut.Click += mnuCut_Click;
        // 
        // mnuCopy
        // 
        mnuCopy.Name = "mnuCopy";
        resources.ApplyResources(mnuCopy, "mnuCopy");
        mnuCopy.Click += mnuCopy_Click;
        // 
        // mnuPaste
        // 
        mnuPaste.Name = "mnuPaste";
        resources.ApplyResources(mnuPaste, "mnuPaste");
        mnuPaste.Click += mnuPaste_Click;
        // 
        // mnuDelete
        // 
        mnuDelete.Name = "mnuDelete";
        resources.ApplyResources(mnuDelete, "mnuDelete");
        mnuDelete.Click += mnuDelete_Click;
        // 
        // toolStripSeparator2
        // 
        toolStripSeparator2.Name = "toolStripSeparator2";
        resources.ApplyResources(toolStripSeparator2, "toolStripSeparator2");
        // 
        // mnuSelectAll
        // 
        mnuSelectAll.Name = "mnuSelectAll";
        resources.ApplyResources(mnuSelectAll, "mnuSelectAll");
        mnuSelectAll.Click += mnuSelectAll_Click;
        // 
        // toolStripSeparator3
        // 
        toolStripSeparator3.Name = "toolStripSeparator3";
        resources.ApplyResources(toolStripSeparator3, "toolStripSeparator3");
        // 
        // mnuFind
        // 
        mnuFind.Name = "mnuFind";
        resources.ApplyResources(mnuFind, "mnuFind");
        mnuFind.Click += mnuFind_Click;
        // 
        // mnuFormat
        // 
        mnuFormat.DropDownItems.AddRange(new ToolStripItem[] { mnuFont, mnuColor, toolStripSeparator8, mnuAlignLeft, mnuAlignCenter, mnuAlignRight, toolStripSeparator9, mnuInsertImage });
        mnuFormat.Name = "mnuFormat";
        resources.ApplyResources(mnuFormat, "mnuFormat");
        // 
        // mnuFont
        // 
        mnuFont.Name = "mnuFont";
        resources.ApplyResources(mnuFont, "mnuFont");
        mnuFont.Click += mnuFont_Click;
        // 
        // mnuColor
        // 
        mnuColor.Name = "mnuColor";
        resources.ApplyResources(mnuColor, "mnuColor");
        mnuColor.Click += mnuColor_Click;
        // 
        // toolStripSeparator8
        // 
        toolStripSeparator8.Name = "toolStripSeparator8";
        resources.ApplyResources(toolStripSeparator8, "toolStripSeparator8");
        // 
        // mnuAlignLeft
        // 
        mnuAlignLeft.Name = "mnuAlignLeft";
        resources.ApplyResources(mnuAlignLeft, "mnuAlignLeft");
        mnuAlignLeft.Click += mnuAlignLeft_Click;
        // 
        // mnuAlignCenter
        // 
        mnuAlignCenter.Name = "mnuAlignCenter";
        resources.ApplyResources(mnuAlignCenter, "mnuAlignCenter");
        mnuAlignCenter.Click += mnuAlignCenter_Click;
        // 
        // mnuAlignRight
        // 
        mnuAlignRight.Name = "mnuAlignRight";
        resources.ApplyResources(mnuAlignRight, "mnuAlignRight");
        mnuAlignRight.Click += mnuAlignRight_Click;
        // 
        // toolStripSeparator9
        // 
        toolStripSeparator9.Name = "toolStripSeparator9";
        resources.ApplyResources(toolStripSeparator9, "toolStripSeparator9");
        // 
        // mnuInsertImage
        // 
        mnuInsertImage.Name = "mnuInsertImage";
        resources.ApplyResources(mnuInsertImage, "mnuInsertImage");
        mnuInsertImage.Click += mnuInsertImage_Click;
        // 
        // mnuWindow
        // 
        mnuWindow.DropDownItems.AddRange(new ToolStripItem[] { mnuCascade, mnuTileHorizontal, mnuTileVertical, mnuArrangeIcons });
        mnuWindow.Name = "mnuWindow";
        resources.ApplyResources(mnuWindow, "mnuWindow");
        // 
        // mnuCascade
        // 
        mnuCascade.Name = "mnuCascade";
        resources.ApplyResources(mnuCascade, "mnuCascade");
        mnuCascade.Click += mnuCascade_Click;
        // 
        // mnuTileHorizontal
        // 
        mnuTileHorizontal.Name = "mnuTileHorizontal";
        resources.ApplyResources(mnuTileHorizontal, "mnuTileHorizontal");
        mnuTileHorizontal.Click += mnuTileHorizontal_Click;
        // 
        // mnuTileVertical
        // 
        mnuTileVertical.Name = "mnuTileVertical";
        resources.ApplyResources(mnuTileVertical, "mnuTileVertical");
        mnuTileVertical.Click += mnuTileVertical_Click;
        // 
        // mnuArrangeIcons
        // 
        mnuArrangeIcons.Name = "mnuArrangeIcons";
        resources.ApplyResources(mnuArrangeIcons, "mnuArrangeIcons");
        mnuArrangeIcons.Click += mnuArrangeIcons_Click;
        // 
        // mnuLanguage
        // 
        mnuLanguage.DropDownItems.AddRange(new ToolStripItem[] { mnuLangUk, mnuLangEn, mnuLangDe });
        mnuLanguage.Name = "mnuLanguage";
        resources.ApplyResources(mnuLanguage, "mnuLanguage");
        // 
        // mnuLangUk
        // 
        mnuLangUk.Checked = true;
        mnuLangUk.CheckState = CheckState.Checked;
        mnuLangUk.Name = "mnuLangUk";
        resources.ApplyResources(mnuLangUk, "mnuLangUk");
        mnuLangUk.Click += mnuLangUk_Click;
        // 
        // mnuLangEn
        // 
        mnuLangEn.Name = "mnuLangEn";
        resources.ApplyResources(mnuLangEn, "mnuLangEn");
        mnuLangEn.Click += mnuLangEn_Click;
        // 
        // mnuLangDe
        // 
        mnuLangDe.Name = "mnuLangDe";
        resources.ApplyResources(mnuLangDe, "mnuLangDe");
        mnuLangDe.Click += mnuLangDe_Click;
        // 
        // mnuHelp
        // 
        mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuAbout });
        mnuHelp.Name = "mnuHelp";
        resources.ApplyResources(mnuHelp, "mnuHelp");
        // 
        // mnuAbout
        // 
        mnuAbout.Name = "mnuAbout";
        resources.ApplyResources(mnuAbout, "mnuAbout");
        mnuAbout.Click += mnuAbout_Click;
        // 
        // toolStrip1
        // 
        toolStrip1.ImageScalingSize = new Size(20, 20);
        toolStrip1.Items.AddRange(new ToolStripItem[] { tbNew, tbOpen, tbSave, toolStripSeparator4, tbCut, tbCopy, tbPaste, toolStripSeparator6, tbAlignLeft, tbAlignCenter, tbAlignRight, toolStripSeparator7, tbInsertImage, tbHighlight });
        resources.ApplyResources(toolStrip1, "toolStrip1");
        toolStrip1.Name = "toolStrip1";
        // 
        // tbNew
        // 
        tbNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbNew.Name = "tbNew";
        resources.ApplyResources(tbNew, "tbNew");
        tbNew.Click += mnuNew_Click;
        // 
        // tbOpen
        // 
        tbOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbOpen.Name = "tbOpen";
        resources.ApplyResources(tbOpen, "tbOpen");
        tbOpen.Click += mnuOpen_Click;
        // 
        // tbSave
        // 
        tbSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbSave.Name = "tbSave";
        resources.ApplyResources(tbSave, "tbSave");
        tbSave.Click += mnuSave_Click;
        // 
        // toolStripSeparator4
        // 
        toolStripSeparator4.Name = "toolStripSeparator4";
        resources.ApplyResources(toolStripSeparator4, "toolStripSeparator4");
        // 
        // tbCut
        // 
        tbCut.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbCut.Name = "tbCut";
        resources.ApplyResources(tbCut, "tbCut");
        tbCut.Click += mnuCut_Click;
        // 
        // tbCopy
        // 
        tbCopy.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbCopy.Name = "tbCopy";
        resources.ApplyResources(tbCopy, "tbCopy");
        tbCopy.Click += mnuCopy_Click;
        // 
        // tbPaste
        // 
        tbPaste.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbPaste.Name = "tbPaste";
        resources.ApplyResources(tbPaste, "tbPaste");
        tbPaste.Click += mnuPaste_Click;
        // 
        // toolStripSeparator6
        // 
        toolStripSeparator6.Name = "toolStripSeparator6";
        resources.ApplyResources(toolStripSeparator6, "toolStripSeparator6");
        // 
        // tbAlignLeft
        // 
        tbAlignLeft.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbAlignLeft.Name = "tbAlignLeft";
        resources.ApplyResources(tbAlignLeft, "tbAlignLeft");
        tbAlignLeft.Click += mnuAlignLeft_Click;
        // 
        // tbAlignCenter
        // 
        tbAlignCenter.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbAlignCenter.Name = "tbAlignCenter";
        resources.ApplyResources(tbAlignCenter, "tbAlignCenter");
        tbAlignCenter.Click += mnuAlignCenter_Click;
        // 
        // tbAlignRight
        // 
        tbAlignRight.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbAlignRight.Name = "tbAlignRight";
        resources.ApplyResources(tbAlignRight, "tbAlignRight");
        tbAlignRight.Click += mnuAlignRight_Click;
        // 
        // toolStripSeparator7
        // 
        toolStripSeparator7.Name = "toolStripSeparator7";
        resources.ApplyResources(toolStripSeparator7, "toolStripSeparator7");
        // 
        // tbInsertImage
        // 
        tbInsertImage.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbInsertImage.Name = "tbInsertImage";
        resources.ApplyResources(tbInsertImage, "tbInsertImage");
        tbInsertImage.Click += mnuInsertImage_Click;
        // 
        // tbHighlight
        // 
        tbHighlight.CheckOnClick = true;
        tbHighlight.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tbHighlight.Name = "tbHighlight";
        resources.ApplyResources(tbHighlight, "tbHighlight");
        tbHighlight.Click += tbHighlight_Click;
        // 
        // toolStrip2
        // 
        toolStrip2.ImageScalingSize = new Size(20, 20);
        toolStrip2.Items.AddRange(new ToolStripItem[] { tb2Open, tb2Save, toolStripSeparator10, tb2Bold, tb2Italic, tb2Underline, toolStripSeparator11, cmbFontFamily, cmbFontSize });
        resources.ApplyResources(toolStrip2, "toolStrip2");
        toolStrip2.Name = "toolStrip2";
        // 
        // tb2Open
        // 
        tb2Open.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tb2Open.Name = "tb2Open";
        resources.ApplyResources(tb2Open, "tb2Open");
        tb2Open.Click += mnuOpen_Click;
        // 
        // tb2Save
        // 
        tb2Save.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tb2Save.Name = "tb2Save";
        resources.ApplyResources(tb2Save, "tb2Save");
        tb2Save.Click += mnuSave_Click;
        // 
        // toolStripSeparator10
        // 
        toolStripSeparator10.Name = "toolStripSeparator10";
        resources.ApplyResources(toolStripSeparator10, "toolStripSeparator10");
        // 
        // tb2Bold
        // 
        tb2Bold.CheckOnClick = true;
        tb2Bold.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tb2Bold.Name = "tb2Bold";
        resources.ApplyResources(tb2Bold, "tb2Bold");
        tb2Bold.Click += tb2Bold_Click;
        // 
        // tb2Italic
        // 
        tb2Italic.CheckOnClick = true;
        tb2Italic.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tb2Italic.Name = "tb2Italic";
        resources.ApplyResources(tb2Italic, "tb2Italic");
        tb2Italic.Click += tb2Italic_Click;
        // 
        // tb2Underline
        // 
        tb2Underline.CheckOnClick = true;
        tb2Underline.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tb2Underline.Name = "tb2Underline";
        resources.ApplyResources(tb2Underline, "tb2Underline");
        tb2Underline.Click += tb2Underline_Click;
        // 
        // toolStripSeparator11
        // 
        toolStripSeparator11.Name = "toolStripSeparator11";
        resources.ApplyResources(toolStripSeparator11, "toolStripSeparator11");
        // 
        // cmbFontFamily
        // 
        cmbFontFamily.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFontFamily.Name = "cmbFontFamily";
        resources.ApplyResources(cmbFontFamily, "cmbFontFamily");
        cmbFontFamily.SelectedIndexChanged += cmbFontFamily_SelectedIndexChanged;
        // 
        // cmbFontSize
        // 
        cmbFontSize.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFontSize.Name = "cmbFontSize";
        resources.ApplyResources(cmbFontSize, "cmbFontSize");
        cmbFontSize.SelectedIndexChanged += cmbFontSize_SelectedIndexChanged;
        // 
        // openFileDialog1
        // 
        resources.ApplyResources(openFileDialog1, "openFileDialog1");
        // 
        // saveFileDialog1
        // 
        resources.ApplyResources(saveFileDialog1, "saveFileDialog1");
        // 
        // openFileDialogImage
        // 
        resources.ApplyResources(openFileDialogImage, "openFileDialogImage");
        // 
        // pnlSearch
        // 
        pnlSearch.Controls.Add(btnFindClose);
        pnlSearch.Controls.Add(btnFindNext);
        pnlSearch.Controls.Add(chkMatchCase);
        pnlSearch.Controls.Add(chkWholeWord);
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(lblSearch);
        resources.ApplyResources(pnlSearch, "pnlSearch");
        pnlSearch.Name = "pnlSearch";
        // 
        // btnFindClose
        // 
        resources.ApplyResources(btnFindClose, "btnFindClose");
        btnFindClose.Name = "btnFindClose";
        btnFindClose.UseVisualStyleBackColor = true;
        btnFindClose.Click += btnFindClose_Click;
        // 
        // btnFindNext
        // 
        resources.ApplyResources(btnFindNext, "btnFindNext");
        btnFindNext.Name = "btnFindNext";
        btnFindNext.UseVisualStyleBackColor = true;
        btnFindNext.Click += btnFindNext_Click;
        // 
        // chkMatchCase
        // 
        resources.ApplyResources(chkMatchCase, "chkMatchCase");
        chkMatchCase.Name = "chkMatchCase";
        chkMatchCase.UseVisualStyleBackColor = true;
        // 
        // chkWholeWord
        // 
        resources.ApplyResources(chkWholeWord, "chkWholeWord");
        chkWholeWord.Name = "chkWholeWord";
        chkWholeWord.UseVisualStyleBackColor = true;
        // 
        // txtSearch
        // 
        resources.ApplyResources(txtSearch, "txtSearch");
        txtSearch.Name = "txtSearch";
        // 
        // lblSearch
        // 
        resources.ApplyResources(lblSearch, "lblSearch");
        lblSearch.Name = "lblSearch";
        // 
        // Form1
        // 
        resources.ApplyResources(this, "$this");
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSearch);
        Controls.Add(toolStrip2);
        Controls.Add(toolStrip1);
        Controls.Add(menuStrip1);
        IsMdiContainer = true;
        MainMenuStrip = menuStrip1;
        Name = "Form1";
        Load += Form1_Load;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        toolStrip2.ResumeLayout(false);
        toolStrip2.PerformLayout();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuNew;
        private System.Windows.Forms.ToolStripMenuItem mnuOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuSave;
        private System.Windows.Forms.ToolStripMenuItem mnuSaveAs;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuCut;
        private System.Windows.Forms.ToolStripMenuItem mnuCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuPaste;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuFind;
        private System.Windows.Forms.ToolStripMenuItem mnuFormat;
        private System.Windows.Forms.ToolStripMenuItem mnuFont;
        private System.Windows.Forms.ToolStripMenuItem mnuColor;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripMenuItem mnuAlignLeft;
        private System.Windows.Forms.ToolStripMenuItem mnuAlignCenter;
        private System.Windows.Forms.ToolStripMenuItem mnuAlignRight;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripMenuItem mnuInsertImage;
        private System.Windows.Forms.ToolStripMenuItem mnuWindow;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem mnuTileVertical;
        private System.Windows.Forms.ToolStripMenuItem mnuArrangeIcons;
        private System.Windows.Forms.ToolStripMenuItem mnuLanguage;
        private System.Windows.Forms.ToolStripMenuItem mnuLangUk;
        private System.Windows.Forms.ToolStripMenuItem mnuLangEn;
        private System.Windows.Forms.ToolStripMenuItem mnuLangDe;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tbNew;
        private System.Windows.Forms.ToolStripButton tbOpen;
        private System.Windows.Forms.ToolStripButton tbSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tbCut;
        private System.Windows.Forms.ToolStripButton tbCopy;
        private System.Windows.Forms.ToolStripButton tbPaste;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton tbAlignLeft;
        private System.Windows.Forms.ToolStripButton tbAlignCenter;
        private System.Windows.Forms.ToolStripButton tbAlignRight;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton tbInsertImage;
        private System.Windows.Forms.ToolStripButton tbHighlight;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton tb2Open;
        private System.Windows.Forms.ToolStripButton tb2Save;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripButton tb2Bold;
        private System.Windows.Forms.ToolStripButton tb2Italic;
        private System.Windows.Forms.ToolStripButton tb2Underline;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripComboBox cmbFontFamily;
        private System.Windows.Forms.ToolStripComboBox cmbFontSize;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialogImage;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Button btnFindClose;
        private System.Windows.Forms.Button btnFindNext;
        private System.Windows.Forms.CheckBox chkMatchCase;
        private System.Windows.Forms.CheckBox chkWholeWord;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
    }
}