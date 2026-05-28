using System;
using System.Drawing;
using System.Windows.Forms;

namespace InfinityCalc.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        //  ЕЛЕМЕНТИ ІНТЕРФЕЙСУ 
        private TextBox txtDisplay;       // Поле для введення та виведення виразу/результату
        private Label lblExpression;      // Підпис поля
        private Label lblHistory;         // Підпис панелі історії
        private ListBox lstHistory;       // Список-панель для відображення історії
        private Button btnSave;           // Зберегти історію
        private Button btnClearHistory;   // Очистити історію
        private Button btnAbout;          // Про програму
        private Panel pnlButtons;         // Панель з кнопками калькулятора

        // Кнопки цифр
        private Button btn0, btn1, btn2, btn3, btn4;
        private Button btn5, btn6, btn7, btn8, btn9;
        // Кнопки операцій
        private Button btnAdd, btnSub, btnMul, btnDiv;
        // Кнопки дужок
        private Button btnLParen, btnRParen;
        // Кнопка крапки
        private Button btnDot;
        // Кнопка рівно
        private Button btnEquals;
        // Кнопки очищення
        private Button btnClear, btnBackspace;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            //  ПОЛЕ ВІДОБРАЖЕННЯ 
            lblExpression = new Label
            {
                Text = "Введіть вираз:",
                ForeColor = Color.FromArgb(160, 160, 160),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9),
                Location = new Point(12, 10),
                AutoSize = true
            };

            txtDisplay = new TextBox
            {
                Location = new Point(12, 30),
                Size = new Size(450, 52),
                Font = new Font("Consolas", 20, FontStyle.Regular),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                Text = ""
            };
            txtDisplay.TextChanged += new EventHandler(txtDisplay_TextChanged);

            //  ПАНЕЛЬ КНОПОК 
            pnlButtons = new Panel
            {
                Location = new Point(12, 95),
                Size = new Size(450, 310),
                BackColor = Color.FromArgb(18, 18, 18)
            };

            // Розміри кнопок
            int bw = 100, bh = 58, gap = 6;

            // === РЯДОК 1: ( ) CE C ===
            btnLParen  = CreateButton("(", 0*bw+0*gap, 0,     bw, bh, Color.FromArgb(55,55,65));
            btnRParen  = CreateButton(")", 1*bw+1*gap, 0,     bw, bh, Color.FromArgb(55,55,65));
            btnBackspace = CreateButton("⌫", 2*bw+2*gap, 0,   bw, bh, Color.FromArgb(70,40,40));
            btnClear   = CreateButton("C",  3*bw+3*gap, 0,    bw, bh, Color.FromArgb(180,50,50));

            // === РЯДОК 2: 7 8 9 / ===
            btn7 = CreateButton("7", 0*bw+0*gap, bh+gap,     bw, bh, Color.FromArgb(45,45,55));
            btn8 = CreateButton("8", 1*bw+1*gap, bh+gap,     bw, bh, Color.FromArgb(45,45,55));
            btn9 = CreateButton("9", 2*bw+2*gap, bh+gap,     bw, bh, Color.FromArgb(45,45,55));
            btnDiv = CreateButton("/", 3*bw+3*gap, bh+gap,   bw, bh, Color.FromArgb(0,122,204));

            // === РЯДОК 3: 4 5 6 * ===
            btn4 = CreateButton("4", 0*bw+0*gap, 2*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btn5 = CreateButton("5", 1*bw+1*gap, 2*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btn6 = CreateButton("6", 2*bw+2*gap, 2*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btnMul = CreateButton("*", 3*bw+3*gap, 2*(bh+gap), bw, bh, Color.FromArgb(0,122,204));

            // === РЯДОК 4: 1 2 3 - ===
            btn1 = CreateButton("1", 0*bw+0*gap, 3*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btn2 = CreateButton("2", 1*bw+1*gap, 3*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btn3 = CreateButton("3", 2*bw+2*gap, 3*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btnSub = CreateButton("-", 3*bw+3*gap, 3*(bh+gap), bw, bh, Color.FromArgb(0,122,204));

            // === РЯДОК 5: 0 . = + ===
            btn0  = CreateButton("0",  0*bw+0*gap, 4*(bh+gap), bw, bh, Color.FromArgb(45,45,55));
            btnDot = CreateButton(".", 1*bw+1*gap, 4*(bh+gap), bw, bh, Color.FromArgb(55,55,65));
            btnEquals = CreateButton("=", 2*bw+2*gap, 4*(bh+gap), bw, bh, Color.FromArgb(0,180,100));
            btnAdd = CreateButton("+", 3*bw+3*gap, 4*(bh+gap), bw, bh, Color.FromArgb(0,122,204));

            // Великий шрифт для = 
            btnEquals.Font = new Font("Segoe UI", 18, FontStyle.Bold);

            // Прив'язка подій
            btn0.Click += btnDigit_Click;  btn1.Click += btnDigit_Click;
            btn2.Click += btnDigit_Click;  btn3.Click += btnDigit_Click;
            btn4.Click += btnDigit_Click;  btn5.Click += btnDigit_Click;
            btn6.Click += btnDigit_Click;  btn7.Click += btnDigit_Click;
            btn8.Click += btnDigit_Click;  btn9.Click += btnDigit_Click;
            btnDot.Click += btnDot_Click;
            btnAdd.Click += btnOperator_Click;  btnSub.Click += btnOperator_Click;
            btnMul.Click += btnOperator_Click;  btnDiv.Click += btnOperator_Click;
            btnLParen.Click += btnBracket_Click; btnRParen.Click += btnBracket_Click;
            btnEquals.Click += btnEquals_Click;
            btnClear.Click += btnClear_Click;
            btnBackspace.Click += btnBackspace_Click;

            pnlButtons.Controls.AddRange(new Control[] {
                btnLParen, btnRParen, btnBackspace, btnClear,
                btn7, btn8, btn9, btnDiv,
                btn4, btn5, btn6, btnMul,
                btn1, btn2, btn3, btnSub,
                btn0, btnDot, btnEquals, btnAdd
            });

            //  ПАНЕЛЬ ІСТОРІЇ 
            lblHistory = new Label
            {
                Text = "Історія обчислень:",
                ForeColor = Color.FromArgb(160, 160, 160),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9),
                Location = new Point(12, 415),
                AutoSize = true
            };

            lstHistory = new ListBox
            {
                Location = new Point(12, 435),
                Size = new Size(450, 120),
                BackColor = Color.FromArgb(25, 25, 35),
                ForeColor = Color.FromArgb(180, 220, 255),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle,
                HorizontalScrollbar = true
            };
            lstHistory.DoubleClick += lstHistory_DoubleClick;

            //  КНОПКИ ПІД ІСТОРІЄЮ 
            btnSave = new Button
            {
                Text = "💾 Зберегти",
                Location = new Point(12, 565),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(0, 100, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            btnClearHistory = new Button
            {
                Text = "🗑 Очистити",
                Location = new Point(162, 565),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(100, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnClearHistory.FlatAppearance.BorderSize = 0;
            btnClearHistory.Click += btnClearHistory_Click;

            btnAbout = new Button
            {
                Text = "ℹ Про програму",
                Location = new Point(322, 565),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(50, 50, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnAbout.FlatAppearance.BorderSize = 0;
            btnAbout.Click += btnAbout_Click;

            //  ДОДАЄМО ВСЕ НА ФОРМУ 
            this.Controls.AddRange(new Control[] {
                lblExpression, txtDisplay, pnlButtons,
                lblHistory, lstHistory,
                btnSave, btnClearHistory, btnAbout
            });

            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(MainForm_KeyPress);
        }

        //  ФАБРИЧНИЙ МЕТОД ДЛЯ КНОПОК 
        private Button CreateButton(string text, int x, int y, int w, int h, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.3f);
            return btn;
        }
    }
}
