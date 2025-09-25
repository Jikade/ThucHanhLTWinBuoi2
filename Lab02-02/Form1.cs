using System;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Lab02_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int index = cmbFaculty.Items.IndexOf("QTKD");
            if (index >= 0)
                cmbFaculty.SelectedIndex = index;
            else if (cmbFaculty.Items.Count > 0)
                cmbFaculty.SelectedIndex = 0;
            optFemale.Checked = true;

            this.dgvStudent.CellClick += new DataGridViewCellEventHandler(this.dgvStudent_CellClick);


        }

        // Hàm reset dữ liệu nhập
        private void ResetInputFields()
        {
            txtStudentID.Text = "";
            txtFullName.Text = "";
            txtAverageScore.Text = "";
            optFemale.Checked = true;
            optMale.Checked = false;
            int index = cmbFaculty.Items.IndexOf("QTKD");
            if (index >= 0)
                cmbFaculty.SelectedIndex = index;
            else if (cmbFaculty.Items.Count > 0)
                cmbFaculty.SelectedIndex = 0;
        }

        // Kiểm tra nhập liệu bắt buộc
        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                (!optFemale.Checked && !optMale.Checked) ||
                string.IsNullOrWhiteSpace(txtAverageScore.Text) ||
                cmbFaculty.SelectedIndex < 0)
            {
                return false;
            }
            return true;
        }

        // Tìm dòng sinh viên theo StudentID
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                if (dgvStudent.Rows[i].Cells[0].Value != null &&
                    dgvStudent.Rows[i].Cells[0].Value.ToString() == studentID)
                {
                    return i;
                }
            }
            return -1;
        }

        // Thêm hoặc cập nhật dữ liệu sinh viên vào DataGridView
        private void InsertOrUpdateStudent(int rowIndex)
        {
            dgvStudent.Rows[rowIndex].Cells[0].Value = txtStudentID.Text;
            dgvStudent.Rows[rowIndex].Cells[1].Value = txtFullName.Text;
            dgvStudent.Rows[rowIndex].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";
            dgvStudent.Rows[rowIndex].Cells[3].Value = txtAverageScore.Text;
            dgvStudent.Rows[rowIndex].Cells[4].Value = cmbFaculty.Text;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsInputValid())
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int selectedRow = GetSelectedRow(txtStudentID.Text);

                if (selectedRow == -1)
                {
                    // Thêm mới
                    int newRow = dgvStudent.Rows.Add();
                    InsertOrUpdateStudent(newRow);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Cập nhật
                    InsertOrUpdateStudent(selectedRow);
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CountGender();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ResetInputFields();
                txtStudentID.Focus();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedRow = GetSelectedRow(txtStudentID.Text);

                if (selectedRow == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    "Bạn có muốn xóa sinh viên này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(selectedRow);
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CountGender();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ResetInputFields();
                txtStudentID.Focus();
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Đảm bảo không chọn vào dòng trống (header hoặc ngoài phạm vi)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

                // Gán dữ liệu từ DataGridView sang các ô nhập liệu
                txtStudentID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();

                // Giới tính: Nam / Nữ
                string gender = row.Cells[2].Value?.ToString();
                if (gender == "Nữ")
                {
                    optFemale.Checked = true;
                }
                else
                {
                    optMale.Checked = true;
                }

                txtAverageScore.Text = row.Cells[3].Value?.ToString();
                cmbFaculty.Text = row.Cells[4].Value?.ToString();
            }
        }

        //Đếm giới tính
        private void CountGender()
        {
            int countNam = 0;
            int countNu = 0;

            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.IsNewRow) continue; // bỏ qua dòng trống cuối DataGridView

                string gender = row.Cells[2].Value?.ToString();

                if (gender == "Nam")
                    countNam++;
                else if (gender == "Nữ")
                    countNu++;
            }

            // Xuất số lượng ra nút
            btnNam.Text = countNam.ToString();
            btnNu.Text = countNu.ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
