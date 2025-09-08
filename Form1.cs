using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btap_thaygiao_ptrinhbac2_tachten_maytinh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnGpt_Click(object sender, EventArgs e)
        {
            double a, b;
            if (!radPtbn.Checked && !radPtbh.Checked)
                MessageBox.Show(
                    "Bạn hãy chọn loại phương trình!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            else if (!double.TryParse(this.txtA.Text, out a) || a == 0)
                MessageBox.Show(
                    "a phải là số và a phải khác 0!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            else if (!double.TryParse(this.txtB.Text, out b))
                MessageBox.Show(
                    "b phải là số!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            else if (radPtbn.Checked)
            {
                this.txtKq.Text = "Phương trình có nghiệm" + Environment.NewLine + "x = " + Math.Round((-b / a), 2).ToString();
            }
            else
            {
                double c;
                if (!double.TryParse(this.txtC.Text, out c))
                    MessageBox.Show(
                        "c phải là số!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                    this.txtKq.Text = "Phương trình vô nghiệm!";
                else if (delta == 0)
                    this.txtKq.Text = "Phương trình có nghiệm kép:" + Environment.NewLine + "x1 = x2 = " + Math.Round((-b / (2 * a)), 2).ToString();
                else
                    this.txtKq.Text = "Phương trình có hai nghiệm phân biệt:" + Environment.NewLine + "x1 = " + Math.Round(((-b + Math.Sqrt(delta)) / (2 * a)), 2).ToString() + Environment.NewLine + "x2 = " + Math.Round(((-b - Math.Sqrt(delta)) / (2 * a)), 2).ToString();
            } 
                
        }
                
            

        private void btnReset_Click(object sender, EventArgs e)
        {
            radPtbn.Checked = false;
            radPtbh.Checked = false;
            this.txtA.Clear();
            this.txtB.Clear();
            this.txtC.Clear();
            this.txtKq.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?", 
                "Xác nhận", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                {
                Application.Exit();
            }
        }

        private void radPtbn_CheckedChanged(object sender, EventArgs e)
        {
            if (radPtbn.Checked)
            this.txtC.Enabled = false; // Vô hiệu hóa txtC khi chọn phương trình bậc nhất
        }

        private void radPtbh_CheckedChanged(object sender, EventArgs e)
        {
            if (radPtbh.Checked)
                this.txtC.Enabled = true; // Kích hoạt txtC khi chọn phương trình bậc hai
        }
    }
}
