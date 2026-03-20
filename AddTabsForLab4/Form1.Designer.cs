namespace AddTabsForLab4
{
    partial class AddForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabCustomers = new TabControl();
            Tab = new TabPage();
            btnAcceptDelivery = new Button();
            btnRejectDelivery = new Button();
            lblDeliveryPrice = new Label();
            lblDeliveryGenre = new Label();
            lblDeliveryAuthor = new Label();
            lblDeliveryTitle = new Label();
            rbPlagiarism = new RadioButton();
            rbTypo = new RadioButton();
            rbCorrect = new RadioButton();
            txtDeliveryPrice = new TextBox();
            txtDeliveryGenre = new TextBox();
            txtDeliveryAuthor = new TextBox();
            txtDeliveryTitle = new TextBox();
            lblStatus = new Label();
            tabPage2 = new TabPage();
            lblUnsatisfiedCount = new Label();
            pnlCustomerProcessing = new Panel();
            btnCancelCustomer = new Button();
            btnSellToCustomer = new Button();
            txtSellingPrice = new TextBox();
            cmbAvailableBooks = new ComboBox();
            lblCustomerRequest = new Label();
            btnSellFromShelf = new Button();
            lstCustomerQueue = new ListBox();
            lblNoCustomers = new Label();
            tabCustomers.SuspendLayout();
            Tab.SuspendLayout();
            tabPage2.SuspendLayout();
            pnlCustomerProcessing.SuspendLayout();
            SuspendLayout();
            // 
            // tabCustomers
            // 
            tabCustomers.Controls.Add(Tab);
            tabCustomers.Controls.Add(tabPage2);
            tabCustomers.Location = new Point(34, 12);
            tabCustomers.Name = "tabCustomers";
            tabCustomers.SelectedIndex = 0;
            tabCustomers.Size = new Size(729, 393);
            tabCustomers.TabIndex = 0;
            // 
            // Tab
            // 
            Tab.BackColor = SystemColors.GradientActiveCaption;
            Tab.Controls.Add(btnAcceptDelivery);
            Tab.Controls.Add(btnRejectDelivery);
            Tab.Controls.Add(lblDeliveryPrice);
            Tab.Controls.Add(lblDeliveryGenre);
            Tab.Controls.Add(lblDeliveryAuthor);
            Tab.Controls.Add(lblDeliveryTitle);
            Tab.Controls.Add(rbPlagiarism);
            Tab.Controls.Add(rbTypo);
            Tab.Controls.Add(rbCorrect);
            Tab.Controls.Add(txtDeliveryPrice);
            Tab.Controls.Add(txtDeliveryGenre);
            Tab.Controls.Add(txtDeliveryAuthor);
            Tab.Controls.Add(txtDeliveryTitle);
            Tab.Controls.Add(lblStatus);
            Tab.Location = new Point(4, 29);
            Tab.Name = "Tab";
            Tab.Padding = new Padding(3);
            Tab.Size = new Size(721, 360);
            Tab.TabIndex = 0;
            Tab.Text = "Поставки";
            Tab.Click += tabPage1_Click;
            // 
            // btnAcceptDelivery
            // 
            btnAcceptDelivery.Location = new Point(159, 210);
            btnAcceptDelivery.Name = "btnAcceptDelivery";
            btnAcceptDelivery.Size = new Size(174, 39);
            btnAcceptDelivery.TabIndex = 13;
            btnAcceptDelivery.Text = "Принять книгу";
            btnAcceptDelivery.UseVisualStyleBackColor = true;
            // 
            // btnRejectDelivery
            // 
            btnRejectDelivery.Location = new Point(390, 210);
            btnRejectDelivery.Name = "btnRejectDelivery";
            btnRejectDelivery.Size = new Size(174, 39);
            btnRejectDelivery.TabIndex = 12;
            btnRejectDelivery.Text = "Отклонить книгу";
            btnRejectDelivery.UseVisualStyleBackColor = true;
            // 
            // lblDeliveryPrice
            // 
            lblDeliveryPrice.AutoSize = true;
            lblDeliveryPrice.Location = new Point(47, 131);
            lblDeliveryPrice.Name = "lblDeliveryPrice";
            lblDeliveryPrice.Size = new Size(48, 20);
            lblDeliveryPrice.TabIndex = 11;
            lblDeliveryPrice.Text = "Цена:";
            // 
            // lblDeliveryGenre
            // 
            lblDeliveryGenre.AutoSize = true;
            lblDeliveryGenre.Location = new Point(47, 98);
            lblDeliveryGenre.Name = "lblDeliveryGenre";
            lblDeliveryGenre.Size = new Size(51, 20);
            lblDeliveryGenre.TabIndex = 10;
            lblDeliveryGenre.Text = "Жанр:";
            // 
            // lblDeliveryAuthor
            // 
            lblDeliveryAuthor.AutoSize = true;
            lblDeliveryAuthor.Location = new Point(47, 64);
            lblDeliveryAuthor.Name = "lblDeliveryAuthor";
            lblDeliveryAuthor.Size = new Size(54, 20);
            lblDeliveryAuthor.TabIndex = 9;
            lblDeliveryAuthor.Text = "Автор:";
            // 
            // lblDeliveryTitle
            // 
            lblDeliveryTitle.AutoSize = true;
            lblDeliveryTitle.Location = new Point(47, 32);
            lblDeliveryTitle.Name = "lblDeliveryTitle";
            lblDeliveryTitle.Size = new Size(124, 20);
            lblDeliveryTitle.TabIndex = 8;
            lblDeliveryTitle.Text = "Название книги:";
            // 
            // rbPlagiarism
            // 
            rbPlagiarism.AutoSize = true;
            rbPlagiarism.Enabled = false;
            rbPlagiarism.Location = new Point(334, 92);
            rbPlagiarism.Name = "rbPlagiarism";
            rbPlagiarism.Size = new Size(86, 24);
            rbPlagiarism.TabIndex = 7;
            rbPlagiarism.TabStop = true;
            rbPlagiarism.Text = "Плагиат";
            rbPlagiarism.UseVisualStyleBackColor = true;
            // 
            // rbTypo
            // 
            rbTypo.AutoSize = true;
            rbTypo.Enabled = false;
            rbTypo.Location = new Point(334, 62);
            rbTypo.Name = "rbTypo";
            rbTypo.Size = new Size(95, 24);
            rbTypo.TabIndex = 6;
            rbTypo.TabStop = true;
            rbTypo.Text = "Опечатка";
            rbTypo.UseVisualStyleBackColor = true;
            // 
            // rbCorrect
            // 
            rbCorrect.AutoSize = true;
            rbCorrect.Enabled = false;
            rbCorrect.Location = new Point(334, 32);
            rbCorrect.Name = "rbCorrect";
            rbCorrect.Size = new Size(74, 24);
            rbCorrect.TabIndex = 5;
            rbCorrect.TabStop = true;
            rbCorrect.Text = "Верно";
            rbCorrect.UseVisualStyleBackColor = true;
            // 
            // txtDeliveryPrice
            // 
            txtDeliveryPrice.Location = new Point(189, 128);
            txtDeliveryPrice.Name = "txtDeliveryPrice";
            txtDeliveryPrice.ReadOnly = true;
            txtDeliveryPrice.Size = new Size(125, 27);
            txtDeliveryPrice.TabIndex = 4;
            // 
            // txtDeliveryGenre
            // 
            txtDeliveryGenre.Location = new Point(189, 95);
            txtDeliveryGenre.Name = "txtDeliveryGenre";
            txtDeliveryGenre.ReadOnly = true;
            txtDeliveryGenre.Size = new Size(125, 27);
            txtDeliveryGenre.TabIndex = 3;
            // 
            // txtDeliveryAuthor
            // 
            txtDeliveryAuthor.Location = new Point(189, 62);
            txtDeliveryAuthor.Name = "txtDeliveryAuthor";
            txtDeliveryAuthor.ReadOnly = true;
            txtDeliveryAuthor.Size = new Size(125, 27);
            txtDeliveryAuthor.TabIndex = 2;
            // 
            // txtDeliveryTitle
            // 
            txtDeliveryTitle.Location = new Point(189, 29);
            txtDeliveryTitle.Name = "txtDeliveryTitle";
            txtDeliveryTitle.ReadOnly = true;
            txtDeliveryTitle.Size = new Size(125, 27);
            txtDeliveryTitle.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(47, 302);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = SystemColors.GradientActiveCaption;
            tabPage2.Controls.Add(lblUnsatisfiedCount);
            tabPage2.Controls.Add(pnlCustomerProcessing);
            tabPage2.Controls.Add(btnSellFromShelf);
            tabPage2.Controls.Add(lstCustomerQueue);
            tabPage2.Controls.Add(lblNoCustomers);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(721, 360);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Покупатели";
            tabPage2.Click += tabPage2_Click;
            // 
            // lblUnsatisfiedCount
            // 
            lblUnsatisfiedCount.AutoSize = true;
            lblUnsatisfiedCount.Location = new Point(376, 105);
            lblUnsatisfiedCount.Name = "lblUnsatisfiedCount";
            lblUnsatisfiedCount.Size = new Size(50, 20);
            lblUnsatisfiedCount.TabIndex = 4;
            lblUnsatisfiedCount.Text = "label1";
            lblUnsatisfiedCount.Visible = false;
            // 
            // pnlCustomerProcessing
            // 
            pnlCustomerProcessing.Controls.Add(btnCancelCustomer);
            pnlCustomerProcessing.Controls.Add(btnSellToCustomer);
            pnlCustomerProcessing.Controls.Add(txtSellingPrice);
            pnlCustomerProcessing.Controls.Add(cmbAvailableBooks);
            pnlCustomerProcessing.Controls.Add(lblCustomerRequest);
            pnlCustomerProcessing.Location = new Point(112, 101);
            pnlCustomerProcessing.Name = "pnlCustomerProcessing";
            pnlCustomerProcessing.Size = new Size(181, 170);
            pnlCustomerProcessing.TabIndex = 3;
            // 
            // btnCancelCustomer
            // 
            btnCancelCustomer.Location = new Point(12, 137);
            btnCancelCustomer.Name = "btnCancelCustomer";
            btnCancelCustomer.Size = new Size(94, 29);
            btnCancelCustomer.TabIndex = 4;
            btnCancelCustomer.Text = "Отказаться";
            btnCancelCustomer.UseVisualStyleBackColor = true;
            btnCancelCustomer.Visible = false;
            // 
            // btnSellToCustomer
            // 
            btnSellToCustomer.Location = new Point(12, 102);
            btnSellToCustomer.Name = "btnSellToCustomer";
            btnSellToCustomer.Size = new Size(94, 29);
            btnSellToCustomer.TabIndex = 3;
            btnSellToCustomer.Text = "Продать";
            btnSellToCustomer.UseVisualStyleBackColor = true;
            btnSellToCustomer.Visible = false;
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.Location = new Point(12, 69);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.Size = new Size(125, 27);
            txtSellingPrice.TabIndex = 2;
            txtSellingPrice.Visible = false;
            // 
            // cmbAvailableBooks
            // 
            cmbAvailableBooks.FormattingEnabled = true;
            cmbAvailableBooks.Location = new Point(12, 35);
            cmbAvailableBooks.Name = "cmbAvailableBooks";
            cmbAvailableBooks.Size = new Size(151, 28);
            cmbAvailableBooks.TabIndex = 1;
            cmbAvailableBooks.Visible = false;
            // 
            // lblCustomerRequest
            // 
            lblCustomerRequest.AutoSize = true;
            lblCustomerRequest.Location = new Point(12, 12);
            lblCustomerRequest.Name = "lblCustomerRequest";
            lblCustomerRequest.Size = new Size(50, 20);
            lblCustomerRequest.TabIndex = 0;
            lblCustomerRequest.Text = "label1";
            lblCustomerRequest.Visible = false;
            // 
            // btnSellFromShelf
            // 
            btnSellFromShelf.Location = new Point(376, 203);
            btnSellFromShelf.Name = "btnSellFromShelf";
            btnSellFromShelf.Size = new Size(227, 64);
            btnSellFromShelf.TabIndex = 2;
            btnSellFromShelf.Text = "Продать книгу со шкафа";
            btnSellFromShelf.UseVisualStyleBackColor = true;
            btnSellFromShelf.Visible = false;
            // 
            // lstCustomerQueue
            // 
            lstCustomerQueue.FormattingEnabled = true;
            lstCustomerQueue.Location = new Point(376, 128);
            lstCustomerQueue.Name = "lstCustomerQueue";
            lstCustomerQueue.Size = new Size(227, 64);
            lstCustomerQueue.TabIndex = 1;
            lstCustomerQueue.Visible = false;
            // 
            // lblNoCustomers
            // 
            lblNoCustomers.AutoSize = true;
            lblNoCustomers.Location = new Point(229, 57);
            lblNoCustomers.Name = "lblNoCustomers";
            lblNoCustomers.Size = new Size(269, 20);
            lblNoCustomers.TabIndex = 0;
            lblNoCustomers.Text = "У Вас пока нет ни одного покупателя";
            lblNoCustomers.Visible = false;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabCustomers);
            Name = "AddForm";
            Text = "Вкладки";
            Load += Form1_Load;
            tabCustomers.ResumeLayout(false);
            Tab.ResumeLayout(false);
            Tab.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            pnlCustomerProcessing.ResumeLayout(false);
            pnlCustomerProcessing.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabCustomers;
        private TabPage Tab;
        private TabPage tabPage2;
        private Label lblStatus;
        private TextBox txtDeliveryTitle;
        private TextBox txtDeliveryAuthor;
        private TextBox txtDeliveryGenre;
        private TextBox txtDeliveryPrice;
        private RadioButton rbCorrect;
        private RadioButton rbTypo;
        private RadioButton rbPlagiarism;
        private Label lblDeliveryGenre;
        private Label lblDeliveryAuthor;
        private Label lblDeliveryTitle;
        private Label lblDeliveryPrice;
        private Button btnAcceptDelivery;
        private Button btnRejectDelivery;
        private Label lblNoCustomers;
        private ListBox lstCustomerQueue;
        private Button btnSellFromShelf;
        private Panel pnlCustomerProcessing;
        private Label lblCustomerRequest;
        private ComboBox cmbAvailableBooks;
        private TextBox txtSellingPrice;
        private Button btnCancelCustomer;
        private Button btnSellToCustomer;
        private Label lblUnsatisfiedCount;
    }
}
