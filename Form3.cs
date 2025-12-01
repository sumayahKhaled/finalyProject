using final_Project.Data;
using final_Project.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace final_Project
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        
        private void Form3_Load(object sender, EventArgs e)
        {
            // عند تحميل النموذج، نقوم بتحميل السجلات من قاعدة البيانات
            LoadRecords();
        }

      
        private void LoadRecords()
        {
            try
            {
               
                dataGridRecords.SuspendLayout();

                using (var db = new AppDbContext())
                {
                   
                    var records = db.Measurements
                                    .OrderByDescending(r => r.Date)
                                    .ToList();

                    
                    dataGridRecords.DataSource = records;

                   
                    if (dataGridRecords.Columns.Count > 0)
                    {
                        
                        dataGridRecords.Columns["Id"].Visible = false;

                        
                        dataGridRecords.Columns["UserName"].HeaderText = "الإسم";
                        dataGridRecords.Columns["Date"].HeaderText = "التاريخ";
                        dataGridRecords.Columns["Height"].HeaderText = "الطول (سم)";
                        dataGridRecords.Columns["Weight"].HeaderText = "الوزن (كجم)";
                        dataGridRecords.Columns["BMIValue"].HeaderText = "الـ BMI";
                        dataGridRecords.Columns["BMICategory"].HeaderText = "الحالة الصحية";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل السجلات: " + ex.Message, "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dataGridRecords.ResumeLayout();
            }
        }
    } 
}