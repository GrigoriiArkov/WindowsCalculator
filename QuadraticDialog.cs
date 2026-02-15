using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public class QuadraticDialog:Form
    {
        private TextBox txtA, txtB, txtC;
        private Button btnOK, btnCancel;
        public double A { get; private set; }
        public double B { get; private set; }
        public double C { get; private set; }
        public QuadraticDialog()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            this.Text = "Квадратное уравнение";
            this.Size = new Size(280, 220);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            Label lblA = new Label() { Text = "a:", Location = new Point(10, 20), Size = new Size(30, 20) };
            txtA = new TextBox() { Location = new Point(50, 18), Size = new Size(180, 20), Text = "1" };
            Label lblB = new Label() { Text = "b:", Location = new Point(10, 50), Size = new Size(30, 20) };
            txtB = new TextBox() { Location = new Point(50, 48), Size = new Size(180, 20), Text = "0" };
            Label lblC = new Label() { Text = "c:", Location = new Point(10, 80), Size = new Size(30, 20) };
            txtC = new TextBox() { Location = new Point(50, 78), Size = new Size(180, 20), Text = "0" };
            btnOK = new Button() { Text = "Решить", Location = new Point(50, 120), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button() { Text = "Отмена", Location = new Point(140, 120), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            btnOK.Click += BtnOK_Click;
            this.Controls.AddRange(new Control[] { lblA, txtA, lblB, txtB, lblC, txtC, btnOK, btnCancel });
        }
        private void BtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                A = double.Parse(txtA.Text);
                B = double.Parse(txtB.Text);
                C = double.Parse(txtC.Text);
            }
            catch
            {
                MessageBox.Show("Введите числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
