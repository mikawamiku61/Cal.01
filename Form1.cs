using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cal._01
{
    public partial class Form1 : Form
    {
        // ตัวแปรเก็บค่าตัวเลข
        float x, y, result;
        public Form1()
        {
            InitializeComponent();
        }

        // ฟังก์ชันช่วยอ่านค่าจาก textbox
        private bool ReadInput()
        {
            try
            {
                x = Convert.ToSingle(textBox1.Text);
                y = Convert.ToSingle(textBox2.Text);
                return true;
            }
            catch
            {
                MessageBox.Show("กรุณาใส่ตัวเลขให้ถูกต้อง", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        // ปุ่ม +
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ReadInput()) return;

            result = x + y;
            label4.Text = result.ToString();
        }

        // ปุ่ม -
        private void button2_Click(object sender, EventArgs e)
        {
            if (!ReadInput()) return;

            result = x - y;
            label4.Text = result.ToString();
        }

        // ปุ่ม *
        private void button3_Click(object sender, EventArgs e)
        {
            if (!ReadInput()) return;

            result = x * y;
            label4.Text = result.ToString();
        }

        // ปุ่ม /
        private void button4_Click(object sender, EventArgs e)
        {
            if (!ReadInput()) return;

            if (y == 0)
            {
                MessageBox.Show("ห้ามหารด้วยศูนย์", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            result = x / y;
            label4.Text = result.ToString();

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            label4.Text = "";      // ล้างผลลัพธ์
            textBox1.Focus();      // ให้เคอร์เซอร์กลับไปที่ช่องแรก
        }
    }
}