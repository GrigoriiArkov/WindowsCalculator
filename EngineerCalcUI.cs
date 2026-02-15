using Calculator;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace SimpleCalculator
{
    //Инженерный калькулятор- наследник обычного калькулятора
    public class EngineerCalcUI:CalcUI
    {
        private System.Windows.Forms.Button KeyPower; //Возведение в степень 
        private System.Windows.Forms.Button KeySqrt; //Кводратный корень
        private System.Windows.Forms.Button KeyReciprocal; //обратное значение
        private System.Windows.Forms.Button KeySquare; //Квадрат числа
        private System.Windows.Forms.Button KeyFactorial; //Факториал
        private System.Windows.Forms.Button KeyCubeRoot; //Кубический корень
        private System.Windows.Forms.Button KeyQuadratic; //Квадратное уравнение
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.ToolTip toolTip;
        
        public EngineerCalcUI() 
        {
            InitializeEngineerComponents();
            this.Text = "Инженерный калькулятор";
            this.VersionInfo.Text = CalcEngine.GetVersion()+ " - Инженерный";
            this.Width = 350;
            this.Height = 400;
            this.PerformLayout();
        }
        private void InitializeEngineerComponents()
        {
            this.toolTip = new System.Windows.Forms.ToolTip();
            this.toolTip.AutoPopDelay = 3000;
            this.toolTip.InitialDelay = 500;
            this.toolTip.ReshowDelay = 100;
            this.toolTip.ShowAlways = true;
            this.KeyPower = new System.Windows.Forms.Button();
            this.KeySqrt = new System.Windows.Forms.Button();
            this.KeyReciprocal = new System.Windows.Forms.Button();
            this.KeySquare = new System.Windows.Forms.Button();
            this.KeyFactorial = new System.Windows.Forms.Button();
            this.KeyCubeRoot = new System.Windows.Forms.Button();
            this.KeyQuadratic = new System.Windows.Forms.Button();
            int baseX = 264;
            int startY = 72;
            int buttonWidth = 56;
            int buttonHeight = 40;
            int spacing = 8;
            //Кнопка "x^y" (Возведение в степень)
            this.KeyPower.Location = new System.Drawing.Point(baseX, startY);
            this.KeyPower.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeyPower.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeyPower.ForeColor = System.Drawing.Color.Green;
            this.KeyPower.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeyPower.Text = "x^y";
            this.KeyPower.Click += new System.EventHandler(this.KeyPower_Click);
            this.KeyPower.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeyPower, "Возведение в степень (x^y)");
            // Кнопка "√" (Квадратный корень)
            this.KeySqrt.Location = new System.Drawing.Point(baseX, startY + (buttonHeight + spacing));
            this.KeySqrt.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeySqrt.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeySqrt.ForeColor = System.Drawing.Color.Green;
            this.KeySqrt.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeySqrt.Text = "√";
            this.KeySqrt.Click += new System.EventHandler(this.KeySqrt_Click);
            this.KeySqrt.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeySqrt, "Квадратный корень");
            // Кнопка "1/x" (Обратное значение)
            this.KeyReciprocal.Location = new System.Drawing.Point(baseX, startY + 2 * (buttonHeight + spacing));
            this.KeyReciprocal.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeyReciprocal.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeyReciprocal.ForeColor = System.Drawing.Color.Green;
            this.KeyReciprocal.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeyReciprocal.Text = "1/x";
            this.KeyReciprocal.Click += new System.EventHandler(this.KeyReciprocal_Click);
            this.KeyReciprocal.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeyReciprocal, "Обратное значение (1/x)");
            // Кнопка "x²" (Квадрат числа)
            this.KeySquare.Location = new System.Drawing.Point(baseX, startY + 3 * (buttonHeight + spacing));
            this.KeySquare.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeySquare.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeySquare.ForeColor = System.Drawing.Color.Green;
            this.KeySquare.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeySquare.Text = "x²";
            this.KeySquare.Click += new System.EventHandler(this.KeySquare_Click);
            this.KeySquare.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeySquare, "Квадрат числа");
            // Кнопка "n!"(Факториал)
            this.KeyFactorial.Location = new System.Drawing.Point(baseX, startY + 4 * (buttonHeight + spacing));
            this.KeyFactorial.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeyFactorial.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeyFactorial.ForeColor = System.Drawing.Color.Green;
            this.KeyFactorial.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeyFactorial.Text = "n!";
            this.KeyFactorial.Click += new System.EventHandler(this.KeyFactorial_Click);
            this.KeyFactorial.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeyFactorial, "Факториал числа");
            //Кнопка "∛" (Кубический корень)
            this.KeyCubeRoot.Location = new System.Drawing.Point(baseX, startY + 5 * (buttonHeight + spacing));
            this.KeyCubeRoot.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.KeyCubeRoot.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.KeyCubeRoot.ForeColor = System.Drawing.Color.Green;
            this.KeyCubeRoot.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeyCubeRoot.Text = "∛";
            this.KeyCubeRoot.Click += new System.EventHandler(this.KeyCubeRoot_Click);
            this.KeyCubeRoot.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeyCubeRoot, "Кубический корень");
            //Кнопка Решение кводратного уравнения
            int newButtonY = startY + 4 * (buttonHeight + spacing) + 20;
            int newButtonWidth = baseX - 16;
            this.KeyQuadratic.Location = new System.Drawing.Point(8, newButtonY);
            this.KeyQuadratic.Size = new System.Drawing.Size(newButtonWidth, buttonHeight);
            this.KeyQuadratic.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold);
            this.KeyQuadratic.ForeColor = System.Drawing.Color.Green;
            this.KeyQuadratic.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.KeyQuadratic.Text = "Решение квадратного уравнения";
            this.KeyQuadratic.TextAlign = ContentAlignment.MiddleCenter;
            this.KeyQuadratic.Click += new System.EventHandler(this.KeyQuadratic_Click);
            this.KeyQuadratic.Cursor = Cursors.Hand;
            this.toolTip.SetToolTip(this.KeyQuadratic, "Ввод коэффициентов a, b, c");
            //Добавляем кнопки на форму
            this.Controls.Add(this.KeyPower);
            this.Controls.Add(this.KeySqrt);
            this.Controls.Add(this.KeyReciprocal);
            this.Controls.Add(this.KeySquare);
            this.Controls.Add(this.KeyFactorial);
            this.Controls.Add(this.KeyCubeRoot);
            this.Controls.Add(this.KeyQuadratic);
            //this.ClientSize = new System.Drawing.Size(264 + buttonWidth + spacing, newButtonY + buttonHeight +30);
        }
        //Обработчики событий для новых кнопок
        protected void KeyPower_Click(object sender, System.EventArgs e)
        {
            CalcEngine.CalcOperation(CalcEngine.Operator.ePower);
        }

        protected void KeySqrt_Click(object sender, System.EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcSquareRoot();
        }

        protected void KeyReciprocal_Click(object sender, System.EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcReciprocal();
        }

        protected void KeySquare_Click(object sender, System.EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcSquare();
        }

        protected void KeyFactorial_Click(object sender, System.EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcFactorial();
        }

        protected void KeyCubeRoot_Click(object sender, System.EventArgs e)
        {
            OutputDisplay.Text = CalcEngine.CalcCubeRoot();
        }
        public static new void Main()
        {
            Application.Run(new EngineerCalcUI());
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // EngineerCalcUI
            // 
            //this.ClientSize = new System.Drawing.Size(264, 295);
            this.Name = "EngineerCalcUI";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        protected void KeyQuadratic_Click(object sender, System.EventArgs e)
        {
            using (QuadraticDialog dialog = new QuadraticDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    double a = dialog.A;
                    double b = dialog.B;
                    double c = dialog.C;
                    string result = CalcEngine.SolutionQuagratic(a, b, c);
                    OutputDisplay.Text = result;
                    CalcEngine.CalcReset();
                }
            }
        }
    }
}
