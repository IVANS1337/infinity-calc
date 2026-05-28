using System;
using System.Drawing;
using System.Windows.Forms;

namespace InfinityCalc.Forms
{

    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "Про програму";
            this.Size = new Size(400, 280);
            this.BackColor = Color.FromArgb(22, 22, 32);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10);

            // Заголовок
            Label lblTitle = new Label
            {
                Text = "InfinityCalc",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 120),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Версія
            Label lblVersion = new Label
            {
                Text = "Версія 1.0  |  Калькулятор нескінченної точності",
                ForeColor = Color.FromArgb(160, 160, 160),
                Location = new Point(20, 70),
                AutoSize = true
            };

            // Опис
            Label lblDesc = new Label
            {
                Text = "Виконує арифметичні операції з довільною точністю.\n" +
                       "Підтримує великі числа, дроби та дужки.\n" +
                       "Зберігає історію обчислень у текстовий файл.",
                ForeColor = Color.FromArgb(200, 200, 210),
                Location = new Point(20, 105),
                Size = new Size(360, 80)
            };

            // Автор
            Label lblAuthor = new Label
            {
                Text = "Курсова робота  |  C# Windows Forms",
                ForeColor = Color.FromArgb(100, 140, 200),
                Location = new Point(20, 185),
                AutoSize = true
            };

            // Кнопка закрити
            Button btnClose = new Button
            {
                Text = "Закрити",
                Location = new Point(280, 200),
                Size = new Size(90, 34),
                BackColor = Color.FromArgb(0, 100, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblVersion, lblDesc, lblAuthor, btnClose
            });
        }
    }
}
