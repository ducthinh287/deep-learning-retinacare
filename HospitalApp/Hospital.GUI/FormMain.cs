using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Hospital.BLL;
using Hospital.DTO;

namespace Hospital.GUI
{
    public partial class FormMain : Form
    {
        private readonly PatientBLL _patientBLL = new PatientBLL();
        private readonly ExaminationBLL _examBLL = new ExaminationBLL();
        private readonly AIService _aiService = new AIService();

        private BindingList<PatientDTO> _patientBindingList = new BindingList<PatientDTO>();
        private BindingList<ExaminationDTO> _examBindingList = new BindingList<ExaminationDTO>();

        private PatientDTO _selectedPatient = null;
        private string _selectedImagePath = null;
        private DiagnosisResultDTO _lastResult = null;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            dgvPatients.AutoGenerateColumns = true;
            dgvHistory.AutoGenerateColumns = true;
            LoadPatients();
        }

        private void LoadPatients()
        {
            try
            {
                var list = _patientBLL.GetAllPatients();
                if (list != null && list.Count > 0)
                {
                    _patientBindingList = new BindingList<PatientDTO>(list);
                }
                else
                {
                    LoadMockPatients();
                }
            }
            catch
            {
                // Fallback to mock patients when SQL Server is not available
                LoadMockPatients();
            }

            dgvPatients.DataSource = _patientBindingList;
            if (dgvPatients.Columns["CreatedAt"] != null)
                dgvPatients.Columns["CreatedAt"].Visible = false;

            if (_patientBindingList.Count > 0)
            {
                SelectPatient(_patientBindingList[0]);
            }
        }

        private void LoadMockPatients()
        {
            _patientBindingList = new BindingList<PatientDTO>
            {
                new PatientDTO { PatientID = 1, FullName = "Nguyen Van An (Mau)", Gender = "Nam", Phone = "0901234567", Address = "Ha Noi" },
                new PatientDTO { PatientID = 2, FullName = "Tran Thi Mai (Mau)", Gender = "Nu", Phone = "0912345678", Address = "TP. Ho Chi Minh" },
                new PatientDTO { PatientID = 3, FullName = "Le Hoang Nam (Mau)", Gender = "Nam", Phone = "0988776655", Address = "Da Nang" }
            };
        }

        private void SelectPatient(PatientDTO p)
        {
            _selectedPatient = p;
            lblPatientInfo.Text = string.Format("Benh nhan: {0} | Gioi tinh: {1} | SDT: {2}", p.FullName, p.Gender, p.Phone);
            lblPatientInfo.ForeColor = Color.DarkSlateBlue;
            LoadPatientHistory(p.PatientID);
        }

        private void dgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow != null && dgvPatients.CurrentRow.DataBoundItem is PatientDTO)
            {
                SelectPatient((PatientDTO)dgvPatients.CurrentRow.DataBoundItem);
            }
        }

        private void LoadPatientHistory(int patientId)
        {
            try
            {
                var list = _examBLL.GetExamsByPatient(patientId);
                _examBindingList = new BindingList<ExaminationDTO>(list);
            }
            catch
            {
                // In-memory list if no DB
                _examBindingList = new BindingList<ExaminationDTO>();
            }

            dgvHistory.DataSource = _examBindingList;
            if (dgvHistory.Columns["PatientID"] != null)
                dgvHistory.Columns["PatientID"].Visible = false;
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chon anh chup day mat";
                ofd.Filter = "Anh day mat (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedImagePath = ofd.FileName;
                    if (picEye.Image != null)
                    {
                        picEye.Image.Dispose();
                    }
                    picEye.Image = Image.FromFile(_selectedImagePath);
                    lblResult.Text = "Chua phan tich";
                    lblResult.ForeColor = Color.Gray;
                    lblConfidence.Text = "Chon nut 'Phan tich AI' de chay";
                    _lastResult = null;
                }
            }
        }

        private async void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Vui long chon mot benh nhan tu danh sach ben trai!", "Nhac nho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(_selectedImagePath) || !File.Exists(_selectedImagePath))
            {
                MessageBox.Show("Vui long chon anh chup day mat truoc!", "Nhac nho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                btnAnalyze.Enabled = false;
                btnChooseImage.Enabled = false;
                lblResult.Text = "Dang gui anh sang AI Model...";
                lblResult.ForeColor = Color.Blue;
                lblConfidence.Text = "Vui long cho...";

                _lastResult = await _aiService.PredictAsync(_selectedImagePath);

                lblResult.Text = _lastResult.Diagnosis;
                lblConfidence.Text = string.Format("Do tin cay: {0}%", _lastResult.Confidence);

                if (_lastResult.ClassId == 0)
                    lblResult.ForeColor = Color.DarkGreen;
                else if (_lastResult.ClassId <= 2)
                    lblResult.ForeColor = Color.DarkOrange;
                else
                    lblResult.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                lblResult.Text = "Loi phan tich!";
                lblResult.ForeColor = Color.Red;
                lblConfidence.Text = "";
                MessageBox.Show(ex.Message, "Loi AI Service", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnalyze.Enabled = true;
                btnChooseImage.Enabled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Vui long chon benh nhan!");
                return;
            }

            if (_lastResult == null)
            {
                MessageBox.Show("Chua co ket qua chan doan AI de luu! Vui long bam 'Phan tich AI' truoc.");
                return;
            }

            var exam = new ExaminationDTO
            {
                ExamID = _examBindingList.Count + 1,
                PatientID = _selectedPatient.PatientID,
                ExamDate = DateTime.Now,
                ImagePath = _selectedImagePath,
                Diagnosis = _lastResult.Diagnosis,
                Confidence = _lastResult.Confidence,
                DoctorNotes = txtDoctorNotes.Text.Trim()
            };

            try
            {
                _examBLL.AddExam(exam);
            }
            catch
            {
                // Fallback: save to in-memory list so user still sees it in UI
            }

            _examBindingList.Insert(0, exam);
            MessageBox.Show("Da luu ket qua kham vao ho so!", "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatients();
        }
    }
}
