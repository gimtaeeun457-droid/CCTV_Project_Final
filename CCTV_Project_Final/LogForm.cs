using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;

namespace CCTV_Project_Final
{
    public partial class LogForm : Form
    {
       
        string dbPath = "Data Source=cctv.db;Version=3;";
        public LogForm()
        {
            InitializeComponent();
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpEnd.Format = DateTimePickerFormat.Short;

            // 이벤트 코드로 연결 (디자인에서 안 해도 됨)
            btnSearch.Click += BtnSearch_Click;
            btnClose.Click += (s, e) => this.Close();
            dgvLogs.CellClick += DgvLogs_CellClick;

            // 오늘 날짜로 초기 검색
            LoadLogData(DateTime.Now.Date, DateTime.Now.Date);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // 날짜만 가져오기 (.Date)
            LoadLogData(dtpStart.Value.Date, dtpEnd.Value.Date);
        }

        private void LoadLogData(DateTime start, DateTime end)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dbPath))
                {
                    conn.Open();

                    // ★ 수정됨: 순서를 '감지시간', '카메라' 순으로 변경하고 '번호'는 뺐습니다.
                    // image_path는 숨겨서 가져옵니다 (클릭할 때 필요함)
                    string sql = @"SELECT detection_time AS '감지시간', 
                                  camera_id AS '카메라', 
                                  image_path 
                           FROM logs 
                           WHERE detection_time BETWEEN @start AND @end 
                           ORDER BY detection_time DESC"; // 최신 시간이 위로 오게 정렬

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn);

                    // 날짜 범위 파라미터 설정
                    adapter.SelectCommand.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd 00:00:00"));
                    adapter.SelectCommand.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd 23:59:59"));

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvLogs.DataSource = dt;

                    // 'image_path' 컬럼은 화면에서 숨기기
                    if (dgvLogs.Columns.Contains("image_path"))
                    {
                        dgvLogs.Columns["image_path"].Visible = false;
                    }

                    // 표 너비 꽉 차게 조절
                    dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("로그 조회 실패: " + ex.Message);
            }
        }

        private void DgvLogs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                string path = dgvLogs.Rows[e.RowIndex].Cells["image_path"].Value.ToString();
                if (File.Exists(path))
                {
                    if (picLog.Image != null) picLog.Image.Dispose();
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        picLog.Image = Image.FromStream(fs);
                    }
                }
            }
            catch { }
        }
    }
}