using final_Project.Data;
using final_Project.Models;
using System;
using System.Windows.Forms; // 💥 لازم يكون هذا موجود

namespace final_Project
{
    public partial class Form2 : Form
    {
        // متغيرات لحفظ البيانات اللي جاية من Form1
        private string _userName;
        private double _height;
        private double _weight;
        private double _bmiValue;
        private string _bmiCategory;

        // 💥 الدالة البانية (Constructor) الصحيحة بـ 5 متغيرات (CS1729 محلول)
        public Form2(string userName, double height, double weight, double bmiValue, string bmiCategory)
        {
            InitializeComponent();
            _userName = userName;
            _height = height;
            _weight = weight;
            _bmiValue = bmiValue;
            _bmiCategory = bmiCategory;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // عرض البيانات المستلمة في الـ Labels
            reWeight.Text = $"{_weight:F2} كجم";
            reHeight.Text = $"{_height:F2} سم";
            reBMI.Text = $"{_bmiValue:F2}";
            reHealthStatus.Text = _bmiCategory;
            reConditionDescription.Text = GetConditionDescription(_bmiCategory);
        }

        // دالة النقر على زر "حفظ النتيجة"
        private void saveResult_Click(object sender, EventArgs e)
        {
            SaveMeasurementRecord(_userName, _height, _weight, _bmiValue, _bmiCategory);
        }

        // دالة النقر على زر "رجوع"
        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // دالة النقر على زر "السجل"
        private void record_Click(object sender, EventArgs e)
        {
            Form3 recordForm = new Form3();
            recordForm.ShowDialog();
        }

        // دالة الحفظ التي تستخدم DbContext
        private void SaveMeasurementRecord(string userName, double height, double weight, double bmiValue, string bmiCategory)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var newRecord = new MeasurementRecord
                    {
                        UserName = userName,
                        Date = DateTime.Now,
                        Height = height,
                        Weight = weight,
                        BMIValue = bmiValue,
                        BMICategory = bmiCategory
                    };

                    db.Measurements.Add(newRecord);
                    db.SaveChanges();

                    MessageBox.Show("تم حفظ بياناتك بنجاح في قاعدة البيانات.", "نجاح الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ البيانات: " + ex.Message, "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دالة مساعدة لإضافة وصف للحالة
        private string GetConditionDescription(string bmiCategory)
        {
            if (bmiCategory.Contains("نحافة")) return "تحتاج لزيادة الوزن والاهتمام بالتغذية.";
            if (bmiCategory.Contains("صحي")) return "تهانينا! وزنك مثالي وحالتك ممتازة.";
            if (bmiCategory.Contains("زيادة وزن")) return "يوصى ببعض النشاط البدني والحمية المتوازنة.";
            if (bmiCategory.Contains("سمنة")) return "ينبغي استشارة طبيب أو مختص تغذية لبدء خطة صحية.";
            return "بيانات غير كافية.";
        }

        // الدوال الفارغة المطلوبة من Designer
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
    }
}