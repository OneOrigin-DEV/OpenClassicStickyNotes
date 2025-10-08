using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace OpenClassicStickyNotes
{
    public partial class Form1 : Form
    {
        // Drag-to-move variables
        bool dragging = false;
        Point dragCursorPoint;
        Point dragFormPoint;

        // RichTextBox instance promoted to field

        public Form1()
        {
            InitializeComponent();
            this.Shown += Form1_Shown;

            Panel topBar = new Panel();
            topBar.Name = "TopBar";
            topBar.Size = new Size(this.ClientSize.Width, 35);
            topBar.Location = new Point(0, 0);
            topBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            topBar.BackColor = DarkenColor(this.BackColor, 0.95f);
            topBar.MouseDown += Form1_MouseDown;
            topBar.MouseMove += Form1_MouseMove;
            topBar.MouseUp += Form1_MouseUp;
            this.Controls.Add(topBar);

            this.KeyPreview = true;

            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;

            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.BackColor = Color.LemonChiffon;
            this.ClientSize = new Size(300, 300);

            Panel textPanel = new Panel();
            textPanel.Location = new Point(0, 40);
            textPanel.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 40);
            textPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textPanel.BackColor = Color.LemonChiffon;
            this.Controls.Add(textPanel);

            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Fill;
            textBox1.BackColor = Color.LemonChiffon;
            textBox1.Font = new Font("Segoe Script", 12, FontStyle.Regular);
            textBox1.ForeColor = Color.Black;

            Button newNoteButton = new Button();
            newNoteButton.Text = "+";
            newNoteButton.Size = new Size(30, 30);
            newNoteButton.Font = new Font("Segoe Print", 10, FontStyle.Bold);
            newNoteButton.Location = new Point(5, 5);
            newNoteButton.FlatStyle = FlatStyle.Flat;
            newNoteButton.FlatAppearance.BorderSize = 0;
            newNoteButton.BackColor = Color.Transparent;
            newNoteButton.ForeColor = Color.Gray;
            newNoteButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            newNoteButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            newNoteButton.Click += (sender, e) =>
            {
                System.Threading.Thread t = new System.Threading.Thread(() =>
                {
                    Application.Run(new Form1());
                });
                t.SetApartmentState(System.Threading.ApartmentState.STA);
                t.Start();
            };
            this.Controls.Add(newNoteButton);

            Button closeButton = new Button();
            closeButton.Text = "✗";
            closeButton.Size = new Size(30, 30);
            closeButton.Font = new Font("Segoe Print", 10, FontStyle.Bold);
            closeButton.Location = new Point(this.ClientSize.Width - 35, 5);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.BackColor = Color.Transparent;
            closeButton.ForeColor = Color.Gray;
            closeButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            closeButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            closeButton.Click += (s, e) => this.Close();
            this.Controls.Add(closeButton);

            closeButton.MouseDown += Form1_MouseDown;
            closeButton.MouseMove += Form1_MouseMove;
            closeButton.MouseUp += Form1_MouseUp;

            textBox1.MouseDown += Form1_MouseDown;
            textBox1.MouseMove += Form1_MouseMove;
            textBox1.MouseUp += Form1_MouseUp;

            newNoteButton.MouseDown += Form1_MouseDown;
            newNoteButton.MouseMove += Form1_MouseMove;
            newNoteButton.MouseUp += Form1_MouseUp;

            topBar.Controls.Add(newNoteButton);
            topBar.Controls.Add(closeButton);

            textPanel.Controls.Add(textBox1);
        }

        // Apply internal padding to the RichTextBox AFTER layout
        private void Form1_Shown(object sender, EventArgs e)
        {
            int paddingLeft = 10;
            int paddingRight = 5;
            int paddingTop = 5;
            int paddingBottom = 5;

            RECT rect = new RECT();

            SendMessage(textBox1.Handle, EM_GETRECT, 0, ref rect);

            rect.left += paddingLeft;
            rect.top += paddingTop;
            rect.right -= paddingRight;
            rect.bottom -= paddingBottom;

            SendMessage(textBox1.Handle, EM_SETRECT, 0, ref rect);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, ref RECT lParam);

        private struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        private const int EM_SETRECT = 0xB3;
        private const int EM_GETRECT = 0xB2;

        private Color DarkenColor(Color color, float factor)
        {
            int r = (int)(color.R * factor);
            int g = (int)(color.G * factor);
            int b = (int)(color.B * factor);
            return Color.FromArgb(r, g, b);
        }

        private void ApplyColorTheme(Color color)
        {
            this.BackColor = color;

            foreach (Control control in this.Controls)
            {
                if (control is Button) continue;

                control.BackColor = color;

                if (control is Panel panel)
                {
                    panel.BackColor = color;

                    foreach (Control child in panel.Controls)
                    {
                        if (child is Button) continue;
                        child.BackColor = color;
                    }

                    if (panel.Name == "TopBar")
                    {
                        panel.BackColor = DarkenColor(color, 0.95f);
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.D1:
                    ApplyColorTheme(Color.LemonChiffon); // Yellow
                    return true;
                case Keys.Control | Keys.D2:
                    ApplyColorTheme(Color.LightBlue); // Blue
                    return true;
                case Keys.Control | Keys.D3:
                    ApplyColorTheme(Color.FromArgb(194, 240, 185)); // Green
                    return true;
                case Keys.Control | Keys.D4:
                    ApplyColorTheme(Color.MistyRose); // Pink
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        // Drag-to-move event handlers
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(diff));
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
    }
}
