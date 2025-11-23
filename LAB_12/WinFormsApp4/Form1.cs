using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrderPipelineApp
{
    public class Form1 : Form
    {
        // CUSTOM EVENTARGS CLASSES
        public class OrderEventArgs : EventArgs
        {
            public string Customer { get; }
            public string Product { get; }
            public int Quantity { get; }

            public OrderEventArgs(string c, string p, int q)
            {
                Customer = c;
                Product = p;
                Quantity = q;
            }
        }

        public class ShipEventArgs : EventArgs
        {
            public string Product { get; }
            public bool Express { get; }

            public ShipEventArgs(string p, bool ex)
                => (Product, Express) = (p, ex);
        }

        
        // CUSTOM EVENTS
        public event EventHandler<OrderEventArgs> OrderCreated;
        public event EventHandler OrderRejected;
        public event EventHandler<OrderEventArgs> OrderConfirmed;
        public event EventHandler<ShipEventArgs> OrderShipped;

        bool isOrderConfirmed = false;

        // MANUAL UI CONTROLS
        
        private Label lblStatus;
        private TextBox txtCustomer;
        private ComboBox comboProduct;
        private NumericUpDown numQty;
        private Button btnProcessOrder;
        private Button btnShipOrder;
        private CheckBox chkExpress;

        public Form1()
        {
            CreateUI();
            WireEvents();
        }

      
        // UI SETUP
        
        private void CreateUI()
        {
            this.Text = "OrderPipeline - Manual UI";
            this.Size = new Size(600, 450);

            Label lbl1 = new Label() { Text = "Customer Name:", Location = new Point(20, 20), AutoSize = true };
            txtCustomer = new TextBox() { Location = new Point(150, 20), Width = 200 };

            Label lbl2 = new Label() { Text = "Product:", Location = new Point(20, 70), AutoSize = true };
            comboProduct = new ComboBox()
            {
                Location = new Point(150, 70),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboProduct.Items.AddRange(new object[] { "Laptop", "Mouse", "Keyboard" });

            Label lbl3 = new Label() { Text = "Quantity:", Location = new Point(20, 120), AutoSize = true };
            numQty = new NumericUpDown() { Location = new Point(150, 120), Width = 70 };

            btnProcessOrder = new Button()
            {
                Text = "Process Order",
                Location = new Point(20, 170),
                Width = 200
            };

            chkExpress = new CheckBox()
            {
                Text = "Express Shipping",
                Location = new Point(20, 220),
                AutoSize = true
            };

            btnShipOrder = new Button()
            {
                Text = "Ship Order",
                Location = new Point(20, 260),
                Width = 200
            };

            lblStatus = new Label()
            {
                Text = "Status: Waiting",
                Location = new Point(20, 320),
                AutoSize = true,
                Font = new Font("Segoe UI", 12)
            };

            Controls.Add(lbl1);
            Controls.Add(txtCustomer);
            Controls.Add(lbl2);
            Controls.Add(comboProduct);
            Controls.Add(lbl3);
            Controls.Add(numQty);
            Controls.Add(btnProcessOrder);
            Controls.Add(chkExpress);
            Controls.Add(btnShipOrder);
            Controls.Add(lblStatus);
        }

      
        // WIRE UP ALL EVENTS

        private void WireEvents()
        {
            // OrderCreated subscribers
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            // OrderRejected
            OrderRejected += ShowRejection;

            // OrderConfirmed
            OrderConfirmed += ShowConfirmation;

            // UI button clicks
            btnProcessOrder.Click += (s, e) => RaiseOrderCreated();
            btnShipOrder.Click += (s, e) => RaiseOrderShipped();
        }

        // EVENT RAISERS

        private void RaiseOrderCreated()
        {
            if (comboProduct.SelectedItem == null)
            {
                MessageBox.Show("Select a product!");
                return;
            }

            var args = new OrderEventArgs(
                txtCustomer.Text,
                comboProduct.SelectedItem.ToString(),
                (int)numQty.Value
            );

            OrderCreated?.Invoke(this, args);
        }

        private void RaiseOrderShipped()
        {
            if (!isOrderConfirmed)
            {
                MessageBox.Show("Order not confirmed yet!");
                return;
            }

            // dynamic subscriber control
            OrderShipped -= NotifyCourier;
            if (chkExpress.Checked)
                OrderShipped += NotifyCourier;

            bool express = chkExpress.Checked;
            string product = comboProduct.SelectedItem.ToString();

            OrderShipped?.Invoke(this, new ShipEventArgs(product, express));
        }

        
        // EVENT SUBSCRIBERS

        private void ValidateOrder(object sender, OrderEventArgs e)
        {
            if (e.Quantity <= 0)
            {
                lblStatus.Text = "Order Invalid!";
                isOrderConfirmed = false;
                OrderRejected?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                lblStatus.Text = "Validated!";
                isOrderConfirmed = true;
                OrderConfirmed?.Invoke(this, e);
            }
        }

        private void DisplayOrderInfo(object sender, OrderEventArgs e)
        {
            MessageBox.Show(
                $"Customer: {e.Customer}\nProduct: {e.Product}\nQuantity: {e.Quantity}",
                 "Order Created"
            );
        }

        private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.Text = "Order Invalid – Please retry";
        }

        private void ShowConfirmation(object sender, OrderEventArgs e)
        {
            lblStatus.Text = $"Order Processed Successfully for {e.Customer}";
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
                MessageBox.Show("Express delivery initiated!");
        }

        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }
    }
}
