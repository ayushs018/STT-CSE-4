using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp3   
{
    public class Form1 : Form
    {
        // custom delegate types
        public delegate void ColorChangedHandler(object sender, ColorEventArgs e);
        public delegate void TextChangedHandler(object sender, EventArgs e);

        // events
        public event ColorChangedHandler ColorChangedEvent;
        public event TextChangedHandler TextChangedEvent;

        // manual controls
        private Label label1;
        private ComboBox comboBoxColors;
        private Button btnChangeColor;
        private Button btnChangeText;

        public Form1()
        {
            // create UI manually
            SetupUI();

            // subscribers
            ColorChangedEvent += UpdateLabelColor;
            ColorChangedEvent += ShowNotification;
            TextChangedEvent += UpdateLabelText;

            // hook buttons
            btnChangeColor.Click += (s, e) => RaiseColorEvent();
            btnChangeText.Click += (s, e) => RaiseTextEvent();
        }

        private void SetupUI()
        {
            this.Text = "Manual Event Demo";
            this.Size = new Size(600, 300);

            label1 = new Label()
            {
                Text = "Welcome to Events Lab",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            };

            comboBoxColors = new ComboBox()
            {
                Location = new Point(20, 70),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxColors.Items.AddRange(new object[] { "Red", "Green", "Blue" });

            btnChangeColor = new Button()
            {
                Text = "Change Color",
                Location = new Point(20, 120),
                Width = 150
            };

            btnChangeText = new Button()
            {
                Text = "Change Text",
                Location = new Point(20, 170),
                Width = 150
            };

            Controls.Add(label1);
            Controls.Add(comboBoxColors);
            Controls.Add(btnChangeColor);
            Controls.Add(btnChangeText);
        }

        // event raisers
        private void RaiseColorEvent()
        {
            if (comboBoxColors.SelectedItem == null)
            {
                MessageBox.Show("Select a color first!");
                return;
            }

            string selected = comboBoxColors.SelectedItem.ToString();
            ColorChangedEvent?.Invoke(this, new ColorEventArgs(selected));
        }

        private void RaiseTextEvent()
        {
            TextChangedEvent?.Invoke(this, EventArgs.Empty);
        }

        // subscribers
        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            label1.ForeColor = Color.FromName(e.ColorName);
        }

        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show("Color changed to: " + e.ColorName);
        }

        private void UpdateLabelText(object sender, EventArgs e)
        {
            label1.Text = "Updated at: " + DateTime.Now.ToString();
        }
    }

    public class ColorEventArgs : EventArgs
    {
        public string ColorName { get; }

        public ColorEventArgs(string colorName)
        {
            ColorName = colorName;
        }
    }
}
