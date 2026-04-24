namespace GALINATO_IT202WM_LabExam2_Midterm
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "4JEE FOODS INC. POINT OF SALE";
            this.Size = new System.Drawing.Size(1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // ─── LEFT PANEL ───────────────────────────────────────
            Panel leftPanel = new Panel();
            leftPanel.Location = new System.Drawing.Point(10, 10);
            leftPanel.Size = new System.Drawing.Size(350, 680);
            leftPanel.BorderStyle = BorderStyle.FixedSingle;

            Label titleLabel = new Label();
            titleLabel.Text = "4JEE FOODS INC. POINT OF SALE";
            titleLabel.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(10, 8);
            titleLabel.Size = new System.Drawing.Size(330, 35);
            titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            leftPanel.Controls.Add(titleLabel);

            // Labels row
            Label lblCashier = new Label(); lblCashier.Text = "Cashier:"; lblCashier.Location = new System.Drawing.Point(10, 48); lblCashier.Size = new System.Drawing.Size(110, 20); leftPanel.Controls.Add(lblCashier);
            Label lblTerminal = new Label(); lblTerminal.Text = "Terminal #:"; lblTerminal.Location = new System.Drawing.Point(190, 48); lblTerminal.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblTerminal);

            Label lblItemName = new Label(); lblItemName.Text = "Item Name:"; lblItemName.Location = new System.Drawing.Point(10, 78); lblItemName.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblItemName);
            itemnametxtbox = new TextBox(); itemnametxtbox.Location = new System.Drawing.Point(95, 75); itemnametxtbox.Size = new System.Drawing.Size(240, 22); leftPanel.Controls.Add(itemnametxtbox);

            Label lblQty = new Label(); lblQty.Text = "Quantity:"; lblQty.Location = new System.Drawing.Point(10, 108); lblQty.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblQty);
            quantitytxtbox = new TextBox(); quantitytxtbox.Location = new System.Drawing.Point(95, 105); quantitytxtbox.Size = new System.Drawing.Size(240, 22); leftPanel.Controls.Add(quantitytxtbox);

            Label lblPrice = new Label(); lblPrice.Text = "Price:"; lblPrice.Location = new System.Drawing.Point(10, 138); lblPrice.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblPrice);
            pricetextbox = new TextBox(); pricetextbox.Location = new System.Drawing.Point(95, 135); pricetextbox.Size = new System.Drawing.Size(240, 22); leftPanel.Controls.Add(pricetextbox);

            Label lblDiscount = new Label(); lblDiscount.Text = "Discount:"; lblDiscount.Location = new System.Drawing.Point(10, 168); lblDiscount.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblDiscount);

            Label lblSenior = new Label(); lblSenior.Text = "Senior Citizen"; lblSenior.Location = new System.Drawing.Point(95, 165); lblSenior.Size = new System.Drawing.Size(100, 20); leftPanel.Controls.Add(lblSenior);
            radioButton1 = new RadioButton(); radioButton1.Text = "Senior Citizen"; radioButton1.Location = new System.Drawing.Point(95, 162); radioButton1.Size = new System.Drawing.Size(120, 22); radioButton1.CheckedChanged += new EventHandler(radioButton1_CheckedChanged); leftPanel.Controls.Add(radioButton1);

            regularRbtn = new RadioButton(); regularRbtn.Text = "Regular"; regularRbtn.Location = new System.Drawing.Point(95, 186); regularRbtn.Size = new System.Drawing.Size(80, 22); regularRbtn.CheckedChanged += new EventHandler(regularRbtn_CheckedChanged); leftPanel.Controls.Add(regularRbtn);

            EmployeeRdbtn = new RadioButton(); EmployeeRdbtn.Text = "Employee"; EmployeeRdbtn.Location = new System.Drawing.Point(180, 162); EmployeeRdbtn.Size = new System.Drawing.Size(90, 22); EmployeeRdbtn.CheckedChanged += new EventHandler(EmployeeRdbtn_CheckedChanged); leftPanel.Controls.Add(EmployeeRdbtn);

            noTaxRdbtn = new RadioButton(); noTaxRdbtn.Text = "No Discount"; noTaxRdbtn.Location = new System.Drawing.Point(180, 186); noTaxRdbtn.Size = new System.Drawing.Size(100, 22); noTaxRdbtn.CheckedChanged += new EventHandler(noTaxRdbtn_CheckedChanged); leftPanel.Controls.Add(noTaxRdbtn);

            Label lblDiscAmt = new Label(); lblDiscAmt.Text = "Discount Amount:"; lblDiscAmt.Location = new System.Drawing.Point(10, 218); lblDiscAmt.Size = new System.Drawing.Size(115, 20); leftPanel.Controls.Add(lblDiscAmt);
            discounttxtbox = new TextBox(); discounttxtbox.Location = new System.Drawing.Point(130, 215); discounttxtbox.Size = new System.Drawing.Size(205, 22); discounttxtbox.ReadOnly = true; leftPanel.Controls.Add(discounttxtbox);

            Label lblDiscounted = new Label(); lblDiscounted.Text = "Discounted Amt:"; lblDiscounted.Location = new System.Drawing.Point(10, 248); lblDiscounted.Size = new System.Drawing.Size(115, 20); leftPanel.Controls.Add(lblDiscounted);
            discountedtxtbox = new TextBox(); discountedtxtbox.Location = new System.Drawing.Point(130, 245); discountedtxtbox.Size = new System.Drawing.Size(205, 22); discountedtxtbox.ReadOnly = true; leftPanel.Controls.Add(discountedtxtbox);

            // Summary section
            Label lblSummary = new Label(); lblSummary.Text = "Summary"; lblSummary.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold); lblSummary.Location = new System.Drawing.Point(10, 278); lblSummary.Size = new System.Drawing.Size(80, 20); leftPanel.Controls.Add(lblSummary);

            Label lblTotalQty = new Label(); lblTotalQty.Text = "Total Quantity:"; lblTotalQty.Location = new System.Drawing.Point(10, 302); lblTotalQty.Size = new System.Drawing.Size(110, 20); leftPanel.Controls.Add(lblTotalQty);
            qty_totaltxtbox = new TextBox(); qty_totaltxtbox.Location = new System.Drawing.Point(130, 299); qty_totaltxtbox.Size = new System.Drawing.Size(205, 22); qty_totaltxtbox.ReadOnly = true; leftPanel.Controls.Add(qty_totaltxtbox);

            Label lblTotalDisc = new Label(); lblTotalDisc.Text = "Total Disc Given:"; lblTotalDisc.Location = new System.Drawing.Point(10, 332); lblTotalDisc.Size = new System.Drawing.Size(115, 20); leftPanel.Controls.Add(lblTotalDisc);
            discount_totaltxtbox = new TextBox(); discount_totaltxtbox.Location = new System.Drawing.Point(130, 329); discount_totaltxtbox.Size = new System.Drawing.Size(205, 22); discount_totaltxtbox.ReadOnly = true; leftPanel.Controls.Add(discount_totaltxtbox);

            Label lblTotalDiscount = new Label(); lblTotalDiscount.Text = "Total Discounted:"; lblTotalDiscount.Location = new System.Drawing.Point(10, 362); lblTotalDiscount.Size = new System.Drawing.Size(115, 20); leftPanel.Controls.Add(lblTotalDiscount);
            disconted_totaltxtbox = new TextBox(); disconted_totaltxtbox.Location = new System.Drawing.Point(130, 359); disconted_totaltxtbox.Size = new System.Drawing.Size(205, 22); disconted_totaltxtbox.ReadOnly = true; leftPanel.Controls.Add(disconted_totaltxtbox);

            // Cash section
            Label lblCashRendered = new Label(); lblCashRendered.Text = "Cash Rendered:"; lblCashRendered.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold); lblCashRendered.Location = new System.Drawing.Point(10, 400); lblCashRendered.Size = new System.Drawing.Size(120, 22); leftPanel.Controls.Add(lblCashRendered);
            Label lblChange = new Label(); lblChange.Text = "Change:"; lblChange.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold); lblChange.Location = new System.Drawing.Point(190, 400); lblChange.Size = new System.Drawing.Size(70, 22); leftPanel.Controls.Add(lblChange);

            cashre_renderedtxtbox = new TextBox(); cashre_renderedtxtbox.Location = new System.Drawing.Point(10, 427); cashre_renderedtxtbox.Size = new System.Drawing.Size(160, 28); cashre_renderedtxtbox.Font = new System.Drawing.Font("Arial", 11); leftPanel.Controls.Add(cashre_renderedtxtbox);
            changetxtbox = new TextBox(); changetxtbox.Location = new System.Drawing.Point(180, 427); changetxtbox.Size = new System.Drawing.Size(155, 28); changetxtbox.Font = new System.Drawing.Font("Arial", 11); changetxtbox.ReadOnly = true; leftPanel.Controls.Add(changetxtbox);

            // Amount paid
            Label lblAmtPaid = new Label(); lblAmtPaid.Text = "Amount Paid:"; lblAmtPaid.Location = new System.Drawing.Point(10, 468); lblAmtPaid.Size = new System.Drawing.Size(90, 20); leftPanel.Controls.Add(lblAmtPaid);
            amount_PaidTxtbox = new TextBox(); amount_PaidTxtbox.Location = new System.Drawing.Point(105, 465); amount_PaidTxtbox.Size = new System.Drawing.Size(230, 22); amount_PaidTxtbox.ReadOnly = true; leftPanel.Controls.Add(amount_PaidTxtbox);

            // Buttons
            Button btnCalculate = new Button(); btnCalculate.Text = "CALCULATE"; btnCalculate.Location = new System.Drawing.Point(10, 505); btnCalculate.Size = new System.Drawing.Size(100, 35); btnCalculate.BackColor = System.Drawing.Color.SteelBlue; btnCalculate.ForeColor = System.Drawing.Color.White; btnCalculate.Click += new EventHandler(btnCalculate_Click); leftPanel.Controls.Add(btnCalculate);
            Button btnClear = new Button(); btnClear.Text = "CLEAR"; btnClear.Location = new System.Drawing.Point(120, 505); btnClear.Size = new System.Drawing.Size(100, 35); btnClear.BackColor = System.Drawing.Color.Gray; btnClear.ForeColor = System.Drawing.Color.White; btnClear.Click += new EventHandler(btnClear_Click); leftPanel.Controls.Add(btnClear);
            Button btnExit = new Button(); btnExit.Text = "EXIT"; btnExit.Location = new System.Drawing.Point(230, 505); btnExit.Size = new System.Drawing.Size(100, 35); btnExit.BackColor = System.Drawing.Color.IndianRed; btnExit.ForeColor = System.Drawing.Color.White; btnExit.Click += new EventHandler(btnExit_Click); leftPanel.Controls.Add(btnExit);

            this.Controls.Add(leftPanel);

            // ─── RIGHT PANEL (Menu Images Grid) ───────────────────
            Panel rightPanel = new Panel();
            rightPanel.Location = new System.Drawing.Point(370, 10);
            rightPanel.Size = new System.Drawing.Size(710, 680);
            rightPanel.BorderStyle = BorderStyle.FixedSingle;

            Label menuTitle = new Label();
            menuTitle.Text = "Items Menu";
            menuTitle.Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);
            menuTitle.Location = new System.Drawing.Point(10, 5);
            menuTitle.Size = new System.Drawing.Size(690, 28);
            menuTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            rightPanel.Controls.Add(menuTitle);

            string[] mealNames = {
                "Meal A\n₱90.50", "Meal B\n₱120.50", "Meal C\n₱88.50", "Meal D\n₱100.50", "Meal 1\n₱95.00",
                "Meal 2\n₱120.50", "Meal 3\n₱120.50", "Meal 4\n₱120.50", "Combo A\n₱120.50", "Budget A\n₱110.00",
                "Solo A\n₱190.50", "Double A\n₱220.50", "Couple A\n₱100.99", "Friend A\n₱129.70", "Combo D\n₱220.50"
            };
            string[] mealPrices = {
                "90.50","120.50","88.50","100.50","95.00",
                "120.50","120.50","120.50","120.50","110",
                "190.50","220.50","100.99","129.70","220.50"
            };
            string[] mealLabels = {
                "Meal A","Meal B","Meal C","Meal D","Meal 1",
                "Meal 2","Meal 3","Meal 4","Meal Combo A","Meal Budget A",
                "Meal Solo A","Meal Double A","Meal Couple A","Meal Friend A","Meal Combo D"
            };

            int cols = 5;
            int btnW = 130, btnH = 90;
            int startX = 10, startY = 38;

            for (int i = 0; i < mealNames.Length; i++)
            {
                int row = i / cols;
                int col = i % cols;
                Button mealBtn = new Button();
                mealBtn.Text = mealNames[i];
                mealBtn.Location = new System.Drawing.Point(startX + col * (btnW + 4), startY + row * (btnH + 4));
                mealBtn.Size = new System.Drawing.Size(btnW, btnH);
                mealBtn.BackColor = System.Drawing.Color.LightYellow;
                mealBtn.Font = new System.Drawing.Font("Arial", 8, System.Drawing.FontStyle.Bold);
                mealBtn.Tag = new string[] { mealLabels[i], mealPrices[i] };
                mealBtn.Click += new EventHandler(MealButton_Click);
                rightPanel.Controls.Add(mealBtn);
            }

            this.Controls.Add(rightPanel);

            this.components = new System.ComponentModel.Container();
        }

        private TextBox itemnametxtbox = null!;
        private TextBox quantitytxtbox = null!;
        private TextBox pricetextbox = null!;
        private TextBox discounttxtbox = null!;
        private TextBox discountedtxtbox = null!;
        private TextBox qty_totaltxtbox = null!;
        private TextBox discount_totaltxtbox = null!;
        private TextBox disconted_totaltxtbox = null!;
        private TextBox cashre_renderedtxtbox = null!;
        private TextBox changetxtbox = null!;
        private TextBox amount_PaidTxtbox = null!;
        private RadioButton radioButton1 = null!;
        private RadioButton regularRbtn = null!;
        private RadioButton EmployeeRdbtn = null!;
        private RadioButton noTaxRdbtn = null!;
    }
}
