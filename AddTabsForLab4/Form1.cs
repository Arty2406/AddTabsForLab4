using System;
using System.Drawing;
using System.Windows.Forms;

namespace AddTabsForLab4
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
            Load += Form1_Load; // Подключаем обработчик загрузки формы
            btnAcceptDelivery.Click += btnAcceptDelivery_Click;
            btnRejectDelivery.Click += btnRejectDelivery_Click;
        }

        private bool isCurrentDeliveryProcessed = false; // флаг для того, чтобы обработать ситуацию с повторным нажатием кнопок

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ClearDeliveryFields(); // инициализация полей

        }

        // показ вкладки "Поставки"
        private void ShowIncomingBooksTab()
        {
            tabCustomers.Visible = true;
            DisplayCurrentDelivery();
        }

        // скрыть вкладку "Поставки"
        private void HideIncomingBooksTab()
        {
            tabCustomers.Visible = false;
        }

        // отображение инфомации о поставке
        private void DisplayCurrentDelivery()
        {
            // сброс выбора ошибки
            rbCorrect.Checked = true;
            rbTypo.Checked = false;
            rbPlagiarism.Checked = false;

            lblStatus.Text = "Ожидание подтверждения...";
            lblStatus.ForeColor = Color.Black;
        }

        // очистка полей
        private void ClearDeliveryFields()
        {
            txtDeliveryTitle.Text = "";
            txtDeliveryAuthor.Text = "";
            txtDeliveryGenre.Text = "";
            txtDeliveryPrice.Text = "";
            lblStatus.Text = "Нет текущих поставок";
            lblStatus.ForeColor = Color.Gray;
        }

        private void btnAcceptDelivery_Click(object sender, EventArgs e)
        {
            if (rbTypo.Checked)
            {
                lblStatus.Text = "Опечатка обнаружена! Книга отклонена. Премия +10 руб.";
                lblStatus.ForeColor = Color.Green;
            }
            else if (rbPlagiarism.Checked)
            {
                lblStatus.Text = "Плагиат обнаружен! Книга отклонена. Премия +10 руб.";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Книга принята на склад.";
                lblStatus.ForeColor = Color.Blue;
            }
        }

        private void btnRejectDelivery_Click(object sender, EventArgs e)
        {
            if (rbTypo.Checked || rbPlagiarism.Checked)
            {
                lblStatus.Text = "Ошибка обнаружена! Книга отклонена. Премия +10 руб.";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Книга отклонена (без ошибок). Средства не возвращаются.";
                lblStatus.ForeColor = Color.Orange;
            }
        }

        // lblNoCustomers - должна всегда быть видна, когда пользователей ещё нет
    }
}
