using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Windows.Forms;
using InfinityCalc.Classes;

namespace InfinityCalc.Forms
{

    public partial class MainForm : Form
    {
        private List<string> _history = new List<string>();  // Список для зберігання історії
        private bool _errorState = false;                     // Чи є помилка у полі виводу

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "InfinityCalc — Калькулятор нескінченної точності";
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.MinimumSize = new Size(480, 650);
            this.Size = new Size(480, 680);
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnDigit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (_errorState)
            {
                txtDisplay.Text = "";
                _errorState = false;
            }
            txtDisplay.Text += btn.Text;
            txtDisplay.SelectionStart = txtDisplay.Text.Length;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (_errorState) { txtDisplay.Text = ""; _errorState = false; }
            txtDisplay.Text += ".";
            txtDisplay.SelectionStart = txtDisplay.Text.Length;
        }


        // Кнопки операцій +, -, *, /
        private void btnOperator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (_errorState) { txtDisplay.Text = ""; _errorState = false; }
            txtDisplay.Text += btn.Text;
            txtDisplay.SelectionStart = txtDisplay.Text.Length;
        }

        // Кнопки дужок
        private void btnBracket_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (_errorState) { txtDisplay.Text = ""; _errorState = false; }
            txtDisplay.Text += btn.Text;
            txtDisplay.SelectionStart = txtDisplay.Text.Length;
        }

        //  КНОПКА "=" — ОБЧИСЛЕННЯ 
        private void btnEquals_Click(object sender, EventArgs e)
        {
            string expression = txtDisplay.Text.Trim();

            if (string.IsNullOrEmpty(expression))
            {
                ShowError("Введіть вираз");
                return;
            }

            try
            {
                // Перевірка виразу перед обчисленням
                string validationError = ExpressionValidator.Validate(expression);
                if (validationError != null)
                {
                    ShowError(validationError);
                    return;
                }

                // Обчислення
                string result = ExpressionEvaluator.Evaluate(expression);

                // Додаємо в історію
                string historyLine = $"{expression} = {result}";
                _history.Add(historyLine);
                lstHistory.Items.Insert(0, historyLine);

                // Показуємо результат
                txtDisplay.Text = result;
                _errorState = false;
            }
            catch (DivideByZeroException)
            {
                ShowError("Помилка: ділення на нуль");
            }
            catch (OverflowException)
            {
                ShowError("Помилка: переповнення");
            }
            catch (Exception ex)
            {
                ShowError("Помилка: " + ex.Message);
            }
        }

        //  КНОПКА "C" — ПОВНЕ ОЧИЩЕННЯ 
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "";
            _errorState = false;
        }

        //  КНОПКА "CE" — ВИДАЛЕННЯ ОСТАННЬОГО СИМВОЛУ 
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (_errorState)
            {
                txtDisplay.Text = "";
                _errorState = false;
                return;
            }

            if (txtDisplay.Text.Length > 0)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
        }

        //  КНОПКА "Зберегти" — ЗБЕРЕЖЕННЯ ІСТОРІЇ У ФАЙЛ 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_history.Count == 0)
            {
                MessageBox.Show("Історія порожня. Немає що зберігати.", "Збереження",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстовий файл (*.txt)|*.txt";
                dlg.FileName = $"InfinityCalc_History_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                dlg.Title = "Зберегти історію обчислень";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(dlg.FileName, false,
                            System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("=== InfinityCalc — Історія обчислень ===");
                            sw.WriteLine($"Дата збереження: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                            sw.WriteLine(new string('-', 40));
                            foreach (string line in _history)
                                sw.WriteLine(line);
                            sw.WriteLine(new string('-', 40));
                            sw.WriteLine($"Всього записів: {_history.Count}");
                        }
                        MessageBox.Show($"Збережено у файл:\n{dlg.FileName}", "Успішно",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        //  КНОПКА "Очистити історію" 
        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистити всю історію?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _history.Clear();
                lstHistory.Items.Clear();
            }
        }

        //  КНОПКА "Про програму" 
        private void btnAbout_Click(object sender, EventArgs e)
        {
            AboutForm about = new AboutForm();
            about.ShowDialog(this);
        }

        //  ДОПОМІЖНІ МЕТОДИ 
        private void ShowError(string message)
        {
            txtDisplay.Text = message;
            txtDisplay.ForeColor = Color.FromArgb(255, 80, 80);
            _errorState = true;
        }

        // Скидання кольору при нормальному стані
        private void txtDisplay_TextChanged(object sender, EventArgs e)
        {
            if (!_errorState)
                txtDisplay.ForeColor = Color.White;
        }

        // Обробка натискання клавіш з клавіатури
        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (char.IsDigit(c) || c == '+' || c == '-' || c == '*' ||
                c == '/' || c == '(' || c == ')' || c == '.')
            {
                if (_errorState) { txtDisplay.Text = ""; _errorState = false; }
                txtDisplay.Text += c;
                e.Handled = true;
            }
            else if (c == (char)Keys.Enter)
            {
                btnEquals_Click(null, EventArgs.Empty);
                e.Handled = true;
            }
            else if (c == (char)Keys.Back)
            {
                btnBackspace_Click(null, EventArgs.Empty);
                e.Handled = true;
            }
        }

        // Подвійний клік по запису в історії — вставляє вираз у поле
        private void lstHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lstHistory.SelectedItem != null)
            {
                string line = lstHistory.SelectedItem.ToString();
                // Беремо тільки ліву частину (вираз, до " = ")
                int eqIdx = line.LastIndexOf(" = ");
                if (eqIdx >= 0)
                {
                    txtDisplay.Text = line.Substring(0, eqIdx);
                    _errorState = false;
                }
            }
        }
    }
}
