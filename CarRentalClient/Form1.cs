using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRentalClient
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient = new();
        private readonly string _apiUrl = "https://localhost:7081/api/requests";

        private DataGridView dataGridViewRequests = null!;
        private TextBox txtTitle = null!;
        private TextBox txtAuthor = null!;
        private TextBox txtDescription = null!;
        private ComboBox cmbPriority = null!;
        private ComboBox cmbStatus = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnRefresh = null!;

        public Form1()
        {
            InitializeComponent(); // вызов дизайнера (пустая форма)
            this.Load += Form1_Load!;
            SetupForm();
            CreateControls();
        }

        private void SetupForm()
        {
            this.Text = "Система аренды автомобилей";
            this.Size = new Size(950, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CreateControls()
        {
            dataGridViewRequests = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(920, 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dataGridViewRequests.SelectionChanged += DataGridViewRequests_SelectionChanged!;

            txtTitle = new TextBox { Location = new Point(12, 330), Size = new Size(180, 23), PlaceholderText = "Марка автомобиля" };
            txtAuthor = new TextBox { Location = new Point(200, 330), Size = new Size(180, 23), PlaceholderText = "ФИО клиента" };
            txtDescription = new TextBox { Location = new Point(390, 330), Size = new Size(200, 23), PlaceholderText = "Пожелания / описание" };

            cmbPriority = new ComboBox { Location = new Point(600, 330), Size = new Size(100, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(["Низкий", "Средний", "Высокий"]);
            cmbPriority.SelectedIndex = 1;

            cmbStatus = new ComboBox { Location = new Point(710, 330), Size = new Size(100, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(["New", "InProgress", "Completed", "Cancelled"]);
            cmbStatus.SelectedIndex = 0;

            btnAdd = new Button { Text = "Добавить", Location = new Point(12, 370), Size = new Size(100, 30), BackColor = Color.LightGreen };
            btnAdd.Click += BtnAdd_Click!;
            btnUpdate = new Button { Text = "Изменить", Location = new Point(120, 370), Size = new Size(100, 30), BackColor = Color.LightYellow };
            btnUpdate.Click += BtnUpdate_Click!;
            btnDelete = new Button { Text = "Удалить", Location = new Point(230, 370), Size = new Size(100, 30), BackColor = Color.LightCoral };
            btnDelete.Click += BtnDelete_Click!;
            btnRefresh = new Button { Text = "Обновить", Location = new Point(340, 370), Size = new Size(100, 30), BackColor = Color.LightBlue };
            btnRefresh.Click += BtnRefresh_Click!;

            Controls.Add(dataGridViewRequests);
            Controls.Add(txtTitle);
            Controls.Add(txtAuthor);
            Controls.Add(txtDescription);
            Controls.Add(cmbPriority);
            Controls.Add(cmbStatus);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
        }

        private async void Form1_Load(object sender, EventArgs e) => await LoadRequestsAsync();

        private async void BtnAdd_Click(object sender, EventArgs e) => await AddRequest();
        private async void BtnUpdate_Click(object sender, EventArgs e) => await UpdateRequest();
        private async void BtnDelete_Click(object sender, EventArgs e) => await DeleteRequest();
        private async void BtnRefresh_Click(object sender, EventArgs e) => await LoadRequestsAsync();

        private async Task AddRequest()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Заполните марку авто и ФИО клиента", "Ошибка");
                return;
            }

            var newRequest = new UserRequest
            {
                Title = txtTitle.Text.Trim(),
                AuthorName = txtAuthor.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = cmbPriority.SelectedItem?.ToString() ?? "Средний",
                Status = Enum.Parse<RequestStatus>(cmbStatus.SelectedItem?.ToString() ?? "New")
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync(_apiUrl, newRequest);
                if (response.IsSuccessStatusCode)
                {
                    await LoadRequestsAsync();
                    ClearFields();
                }
                else MessageBox.Show($"Ошибка добавления: {response.StatusCode}");
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private async Task UpdateRequest()
        {
            if (dataGridViewRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку");
                return;
            }

            var selectedId = (Guid)dataGridViewRequests.SelectedRows[0].Cells["Id"].Value;
            var updatedRequest = new UserRequest
            {
                Id = selectedId,
                Title = txtTitle.Text.Trim(),
                AuthorName = txtAuthor.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = cmbPriority.SelectedItem?.ToString(),
                Status = Enum.Parse<RequestStatus>(cmbStatus.SelectedItem?.ToString() ?? "New")
            };

            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_apiUrl}/{selectedId}", updatedRequest);
                if (response.IsSuccessStatusCode)
                {
                    await LoadRequestsAsync();
                    ClearFields();
                }
                else MessageBox.Show($"Ошибка обновления: {response.StatusCode}");
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private async Task DeleteRequest()
        {
            if (dataGridViewRequests.SelectedRows.Count == 0) return;
            var selectedId = (Guid)dataGridViewRequests.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show("Удалить заявку?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"{_apiUrl}/{selectedId}");
                    if (response.IsSuccessStatusCode) await LoadRequestsAsync();
                    else MessageBox.Show($"Ошибка удаления: {response.StatusCode}");
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private async Task LoadRequestsAsync()
        {
            try
            {
                var requests = await _httpClient.GetFromJsonAsync<List<UserRequest>>(_apiUrl);
                dataGridViewRequests.DataSource = null;
                dataGridViewRequests.DataSource = requests;
                if (dataGridViewRequests.Columns["Id"] != null)
                    dataGridViewRequests.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\nПроверьте API на {_apiUrl}");
            }
        }

        private void DataGridViewRequests_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                var row = dataGridViewRequests.SelectedRows[0];
                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                txtAuthor.Text = row.Cells["AuthorName"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
                cmbPriority.SelectedItem = row.Cells["Priority"].Value?.ToString();
                if (row.Cells["Status"].Value != null)
                    cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtDescription.Clear();
            cmbPriority.SelectedIndex = 1;
            cmbStatus.SelectedIndex = 0;
        }
    }

    // Модели для клиента
    public class UserRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public RequestStatus Status { get; set; }
        public string Priority { get; set; } = string.Empty;
    }

    public enum RequestStatus
    {
        New,
        InProgress,
        Completed,
        Cancelled
    }
}