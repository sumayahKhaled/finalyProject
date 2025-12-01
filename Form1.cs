using final_Project.Data;
using final_Project.Models;
using System;
using System.Windows.Forms; 

namespace final_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

       
        private void results_Click(object sender, EventArgs e)
        {

            string userName = iName.Text.Trim();

            if (string.IsNullOrEmpty(userName) ||
                !double.TryParse(iHeight.Text, out double height) || height <= 0 ||
                !double.TryParse(iWeight.Text, out double weight) || weight <= 0)
            {
                MessageBox.Show("الرجاء إدخال الإسم، والطول، والوزن بأرقام صحيحة أكبر من الصفر.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            double heightInMeters = height / 100.0;
            double bmiValue = weight / (heightInMeters * heightInMeters);
            string bmiCategory = GetBMICategory(bmiValue);

            
            Form2 resultForm = new Form2(userName, height, weight, bmiValue, bmiCategory);

            this.Hide();           // إخفاء Form1
            resultForm.ShowDialog(); // عرض Form2
            this.Show();           // إظهار Form1 مرة أخرى بعد إغلاق Form2
        }

       
        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5) return "نحافة (Underweight)";
            if (bmi < 25) return "وزن صحي (Healthy Weight)";
            if (bmi < 30) return "زيادة وزن (Overweight)";
            return "سمنة (Obesity)";
        }

        
    }
}