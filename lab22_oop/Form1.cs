using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace lab22_oop
{
    public partial class Form1 : Form
    {
        private int openDocuments = 0;
        private string currentLang = "uk";

        private static readonly string[] CSharpKeywords = new[]
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch",
            "char", "checked", "class", "const", "continue", "decimal", "default",
            "delegate", "do", "double", "else", "enum", "event", "explicit",
            "extern", "false", "finally", "fixed", "float", "for", "foreach",
            "goto", "if", "implicit", "in", "int", "interface", "internal", "is",
            "lock", "long", "namespace", "new", "null", "object", "operator",
            "out", "override", "params", "private", "protected", "public",
            "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof",
            "stackalloc", "static", "string", "struct", "switch", "this", "throw",
            "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe",
            "ushort", "using", "virtual", "void", "volatile", "while", "var",
            "async", "await", "record", "init", "required", "yield"
        };

        private static readonly string[] CSharpTypes = new[]
        {
            "String", "Int32", "Int64", "Boolean", "Double", "Float", "Decimal",
            "Object", "Byte", "Char", "Console", "Math", "Array", "List",
            "Dictionary", "Exception", "Task", "Action", "Func", "IEnumerable",
            "IList", "IDisposable", "EventArgs", "EventHandler"
        };

        public Form1()
        {
            InitializeComponent();
            mnuSave.Enabled = false;
            tbSave.Enabled = false;
        }

        private void SetFormLanguage()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));

            resources.ApplyResources(this, "$this");
            resources.ApplyResources(mnuFile, "mnuFile");
            resources.ApplyResources(mnuNew, "mnuNew");
            resources.ApplyResources(mnuOpen, "mnuOpen");
            resources.ApplyResources(mnuSave, "mnuSave");
            resources.ApplyResources(mnuSaveAs, "mnuSaveAs");
            resources.ApplyResources(mnuExit, "mnuExit");
            resources.ApplyResources(mnuEdit, "mnuEdit");
            resources.ApplyResources(mnuCut, "mnuCut");
            resources.ApplyResources(mnuCopy, "mnuCopy");
            resources.ApplyResources(mnuPaste, "mnuPaste");
            resources.ApplyResources(mnuDelete, "mnuDelete");
            resources.ApplyResources(mnuSelectAll, "mnuSelectAll");
            resources.ApplyResources(mnuFind, "mnuFind");
            resources.ApplyResources(mnuFormat, "mnuFormat");
            resources.ApplyResources(mnuFont, "mnuFont");
            resources.ApplyResources(mnuColor, "mnuColor");
            resources.ApplyResources(mnuAlignLeft, "mnuAlignLeft");
            resources.ApplyResources(mnuAlignCenter, "mnuAlignCenter");
            resources.ApplyResources(mnuAlignRight, "mnuAlignRight");
            resources.ApplyResources(mnuInsertImage, "mnuInsertImage");
            resources.ApplyResources(mnuWindow, "mnuWindow");
            resources.ApplyResources(mnuCascade, "mnuCascade");
            resources.ApplyResources(mnuTileHorizontal, "mnuTileHorizontal");
            resources.ApplyResources(mnuTileVertical, "mnuTileVertical");
            resources.ApplyResources(mnuArrangeIcons, "mnuArrangeIcons");
            resources.ApplyResources(mnuLanguage, "mnuLanguage");
            resources.ApplyResources(mnuHelp, "mnuHelp");
            resources.ApplyResources(mnuAbout, "mnuAbout");

            resources.ApplyResources(tbNew, "tbNew");
            resources.ApplyResources(tbOpen, "tbOpen");
            resources.ApplyResources(tbSave, "tbSave");
            resources.ApplyResources(tbCut, "tbCut");
            resources.ApplyResources(tbCopy, "tbCopy");
            resources.ApplyResources(tbPaste, "tbPaste");
            resources.ApplyResources(tbAlignLeft, "tbAlignLeft");
            resources.ApplyResources(tbAlignCenter, "tbAlignCenter");
            resources.ApplyResources(tbAlignRight, "tbAlignRight");
            resources.ApplyResources(tbInsertImage, "tbInsertImage");
            resources.ApplyResources(tbHighlight, "tbHighlight");

            resources.ApplyResources(toolStrip2, "toolStrip2");
            resources.ApplyResources(tb2Open, "tb2Open");
            resources.ApplyResources(tb2Save, "tb2Save");
            resources.ApplyResources(tb2Bold, "tb2Bold");
            resources.ApplyResources(tb2Italic, "tb2Italic");
            resources.ApplyResources(tb2Underline, "tb2Underline");
            resources.ApplyResources(cmbFontFamily, "cmbFontFamily");
            resources.ApplyResources(cmbFontSize, "cmbFontSize");

            resources.ApplyResources(lblSearch, "lblSearch");
            resources.ApplyResources(btnFindNext, "btnFindNext");
            resources.ApplyResources(chkMatchCase, "chkMatchCase");
            resources.ApplyResources(chkWholeWord, "chkWholeWord");
            resources.ApplyResources(btnFindClose, "btnFindClose");

            resources.ApplyResources(openFileDialog1, "openFileDialog1");
            resources.ApplyResources(saveFileDialog1, "saveFileDialog1");
            resources.ApplyResources(openFileDialogImage, "openFileDialogImage");

            mnuLangUk.Checked = currentLang == "uk";
            mnuLangEn.Checked = currentLang == "en";
            mnuLangDe.Checked = currentLang == "de";
        }

        private string LoadResourceString(string key)
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            return resources.GetString(key) ?? key;
        }

        private Form2 GetCurrentChild()
        {
            return this.ActiveMdiChild as Form2;
        }
        private RichTextBox GetCurrentEditor()
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) return frm.richTextBox1;
            return null;
        }

        private void ChangeLanguage(string lang)
        {
            currentLang = lang;

            CultureInfo culture;
            if (lang == "uk")
                culture = CultureInfo.InvariantCulture;
            else
                culture = new CultureInfo(lang);

            Thread.CurrentThread.CurrentUICulture = culture;

            SetFormLanguage();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ChangeLanguage("uk");

            foreach (FontFamily ff in FontFamily.Families)
            {
                cmbFontFamily.Items.Add(ff.Name);
            }
            int defaultFontIndex = cmbFontFamily.Items.IndexOf("Segoe UI");
            if (defaultFontIndex >= 0)
                cmbFontFamily.SelectedIndex = defaultFontIndex;
            else if (cmbFontFamily.Items.Count > 0)
                cmbFontFamily.SelectedIndex = 0;

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
            {
                cmbFontSize.Items.Add(s.ToString());
            }
            int defaultSizeIndex = cmbFontSize.Items.IndexOf("14");
            if (defaultSizeIndex >= 0)
                cmbFontSize.SelectedIndex = defaultSizeIndex;
            else
                cmbFontSize.SelectedIndex = 4;
        }

        private void mnuNew_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.DocName = LoadResourceString("Untitled") + " " + ++openDocuments;
            frm.MdiParent = this;
            frm.Text = frm.DocName;
            frm.Show();
            RefreshSaveButtons();
        }

        private void mnuOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Form2 frm = new Form2();
                frm.Open(openFileDialog1.FileName);
                frm.MdiParent = this;
                frm.DocName = openFileDialog1.FileName;
                frm.Text = Path.GetFileName(frm.DocName);
                frm.Show();
                mnuSave.Enabled = true;
                tbSave.Enabled = true;
            }
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm == null) return;

            if (frm.DocName.StartsWith(LoadResourceString("Untitled")))
            {
                mnuSaveAs_Click(sender, e);
                return;
            }

            frm.Save(frm.DocName);
            frm.IsSaved = true;
        }

        private void mnuSaveAs_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm == null) return;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                frm.Save(saveFileDialog1.FileName);
                frm.DocName = saveFileDialog1.FileName;
                frm.Text = Path.GetFileName(frm.DocName);
                frm.IsSaved = true;
                mnuSave.Enabled = true;
                tbSave.Enabled = true;
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuCut_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) frm.Cut();
        }

        private void mnuCopy_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) frm.Copy();
        }

        private void mnuPaste_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) frm.PasteText();
        }

        private void mnuDelete_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) frm.Delete();
        }

        private void mnuSelectAll_Click(object sender, EventArgs e)
        {
            Form2 frm = GetCurrentChild();
            if (frm != null) frm.SelectAllText();
        }

        private void mnuFind_Click(object sender, EventArgs e)
        {
            pnlSearch.Visible = true;
            txtSearch.Focus();
        }

        private void btnFindNext_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null || string.IsNullOrEmpty(txtSearch.Text)) return;

            RichTextBoxFinds options = RichTextBoxFinds.None;
            if (chkMatchCase.Checked) options |= RichTextBoxFinds.MatchCase;
            if (chkWholeWord.Checked) options |= RichTextBoxFinds.WholeWord;

            int start = rtb.SelectionStart + rtb.SelectionLength;
            int index = rtb.Find(txtSearch.Text, start, options);

            if (index == -1)
            {
                index = rtb.Find(txtSearch.Text, 0, options);
                if (index == -1)
                {
                    MessageBox.Show(LoadResourceString("NotFound"), LoadResourceString("SearchTitle"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnFindClose_Click(object sender, EventArgs e)
        {
            pnlSearch.Visible = false;
        }

        private void mnuFont_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null) return;

            fontDialog1.ShowColor = true;
            fontDialog1.Font = rtb.SelectionFont ?? rtb.Font;
            fontDialog1.Color = rtb.SelectionColor;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb.SelectionFont = fontDialog1.Font;
                rtb.SelectionColor = fontDialog1.Color;
            }
        }

        private void mnuColor_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null) return;

            colorDialog1.Color = rtb.SelectionColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rtb.SelectionColor = colorDialog1.Color;
            }
        }

        private void mnuAlignLeft_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void mnuAlignCenter_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void mnuAlignRight_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb != null) rtb.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void mnuInsertImage_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null) return;

            if (openFileDialogImage.ShowDialog() == DialogResult.OK)
            {
                Image img = Image.FromFile(openFileDialogImage.FileName);
                Clipboard.SetImage(img);
                rtb.Paste();
            }
        }

        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuArrangeIcons_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void mnuLangUk_Click(object sender, EventArgs e)
        {
            ChangeLanguage("uk");
        }

        private void mnuLangEn_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en");
        }

        private void mnuLangDe_Click(object sender, EventArgs e)
        {
            ChangeLanguage("de");
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(LoadResourceString("AboutText"), LoadResourceString("AboutTitle"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tbHighlight_Click(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null) return;

            if (tbHighlight.Checked)
            {
                HighlightCSharpSyntax(rtb);
            }
            else
            {
                RemoveHighlighting(rtb);
            }
        }

        private void HighlightCSharpSyntax(RichTextBox rtb)
        {
            int selStart = rtb.SelectionStart;
            int selLength = rtb.SelectionLength;

            rtb.SuspendLayout();

            rtb.SelectAll();
            rtb.SelectionColor = Color.Black;
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Regular);

            string text = rtb.Text;

            MatchCollection singleLineComments = Regex.Matches(text, @"//[^\r\n]*");
            foreach (Match m in singleLineComments)
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(0, 128, 0);
            }

            MatchCollection multiLineComments = Regex.Matches(text, @"/\*[\s\S]*?\*/");
            foreach (Match m in multiLineComments)
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(0, 128, 0);
            }

            MatchCollection strings = Regex.Matches(text, @"""([^""\\]|\\.)*""");
            foreach (Match m in strings)
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(163, 21, 21);
            }

            MatchCollection charLiterals = Regex.Matches(text, @"'([^'\\]|\\.)'");
            foreach (Match m in charLiterals)
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(163, 21, 21);
            }

            foreach (string keyword in CSharpKeywords)
            {
                string pattern = @"\b" + keyword + @"\b";
                MatchCollection matches = Regex.Matches(text, pattern);
                foreach (Match m in matches)
                {
                    if (IsCommentOrLiteral(text, m.Index)) continue;
                    rtb.Select(m.Index, m.Length);
                    rtb.SelectionColor = Color.FromArgb(0, 0, 255);
                    rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
                }
            }

            foreach (string type in CSharpTypes)
            {
                string pattern = @"\b" + type + @"\b";
                MatchCollection matches = Regex.Matches(text, pattern);
                foreach (Match m in matches)
                {
                    if (IsCommentOrLiteral(text, m.Index)) continue;
                    rtb.Select(m.Index, m.Length);
                    rtb.SelectionColor = Color.FromArgb(43, 145, 175);
                }
            }

            MatchCollection numbers = Regex.Matches(text, @"\b\d+(\.\d+)?\b");
            foreach (Match m in numbers)
            {
                if (IsCommentOrLiteral(text, m.Index)) continue;
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(9, 134, 88);
            }

            MatchCollection preprocessor = Regex.Matches(text, @"^\s*#\w+[^\r\n]*", RegexOptions.Multiline);
            foreach (Match m in preprocessor)
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.FromArgb(128, 128, 128);
            }

            rtb.SelectionStart = selStart;
            rtb.SelectionLength = 0;
            rtb.SelectionColor = Color.Black;
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Regular);
            rtb.SelectionLength = selLength;
            rtb.ResumeLayout();
        }

        private bool IsCommentOrLiteral(string text, int position)
        {
            bool inSingleLineComment = false;
            bool inMultiLineComment = false;
            bool inString = false;

            for (int i = 0; i < position && i < text.Length; i++)
            {
                if (inSingleLineComment)
                {
                    if (text[i] == '\n') inSingleLineComment = false;
                    continue;
                }
                if (inMultiLineComment)
                {
                    if (i + 1 < text.Length && text[i] == '*' && text[i + 1] == '/')
                    {
                        inMultiLineComment = false;
                        i++;
                    }
                    continue;
                }
                if (inString)
                {
                    if (text[i] == '\\') { i++; continue; }
                    if (text[i] == '"') inString = false;
                    continue;
                }

                if (i + 1 < text.Length && text[i] == '/' && text[i + 1] == '/')
                {
                    inSingleLineComment = true;
                    i++;
                    continue;
                }
                if (i + 1 < text.Length && text[i] == '/' && text[i + 1] == '*')
                {
                    inMultiLineComment = true;
                    i++;
                    continue;
                }
                if (text[i] == '"')
                {
                    inString = true;
                    continue;
                }
            }

            return inSingleLineComment || inMultiLineComment || inString;
        }

        private void RemoveHighlighting(RichTextBox rtb)
        {
            int selStart = rtb.SelectionStart;
            int selLength = rtb.SelectionLength;

            rtb.SuspendLayout();
            rtb.SelectAll();
            rtb.SelectionColor = Color.Black;
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Regular);
            rtb.SelectionStart = selStart;
            rtb.SelectionLength = selLength;
            rtb.ResumeLayout();
        }

        private void RefreshSaveButtons()
        {
            bool hasChild = this.ActiveMdiChild != null;
            mnuSave.Enabled = hasChild;
            tbSave.Enabled = hasChild;
            mnuSaveAs.Enabled = hasChild;
        }

        private void ApplyFontStyle(FontStyle style, bool apply)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null) return;

            Font currentFont = rtb.SelectionFont ?? rtb.Font;
            FontStyle newStyle = currentFont.Style;

            if (apply)
                newStyle |= style;
            else
                newStyle &= ~style;

            rtb.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
        }

        private void tb2Bold_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Bold, tb2Bold.Checked);
        }

        private void tb2Italic_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Italic, tb2Italic.Checked);
        }

        private void tb2Underline_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Underline, tb2Underline.Checked);
        }

        private void cmbFontFamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null || cmbFontFamily.SelectedIndex < 0) return;

            string familyName = cmbFontFamily.SelectedItem.ToString();
            Font currentFont = rtb.SelectionFont ?? rtb.Font;
            rtb.SelectionFont = new Font(familyName, currentFont.Size, currentFont.Style);
        }

        private void cmbFontSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            RichTextBox rtb = GetCurrentEditor();
            if (rtb == null || cmbFontSize.SelectedIndex < 0) return;

            float size = float.Parse(cmbFontSize.SelectedItem.ToString());
            Font currentFont = rtb.SelectionFont ?? rtb.Font;
            rtb.SelectionFont = new Font(currentFont.FontFamily, size, currentFont.Style);
        }
    }
}