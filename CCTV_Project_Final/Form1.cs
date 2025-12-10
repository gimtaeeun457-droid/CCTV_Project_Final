using System;
using System.Drawing;
using System.Drawing.Imaging; // 이미지 저장용
using System.IO;              // 파일/폴더 관리용
using System.Windows.Forms;
using System.Data.SQLite;     // DB 연결용

namespace CCTV_Project_Final
{
    public partial class Form1 : Form
    {
        // 1. 서버 및 UI 관리 변수
        private CCTVServer server;
        private PictureBox[] outputScreens;
        private Panel[] borderPanels;

        // ★ [추가] 현재 로그인한 사용자 ID 저장용 변수
        private string currentUserID = string.Empty;

        // ★ [추가] 카메라별 쿨타임 상태 관리 (false: 감지 가능, true: 쿨타임 중)
        private bool[] isCoolingDown = new bool[] { false, false };

        // =========================================================================
        // [중요] 경로 설정 (본인 PC 환경에 맞게 확인하세요)
        // =========================================================================
        string imageSavePath = @"C:\CCTV\LogImages";
        
        string dbPath = "Data Source=cctv.db;Version=3;";
        public Form1()
        {
            InitializeComponent();

            // UI 컨트롤 배열 초기화 (디자인 화면의 이름과 똑같아야 합니다)
            outputScreens = new PictureBox[] { pictureBox1, pictureBox2 };
            borderPanels = new Panel[] { panel1, panel2 };

            // 주의: lblLoggedInUser가 Form1.Designer.cs에 정의되어 있어야 합니다.
            // 예를 들어, this.lblLoggedInUser.Name = "lblLoggedInUser";
            // 만약 다른 이름이라면, 아래 코드의 lblLoggedInUser를 변경하세요.

            // 통신 서버 준비
            server = new CCTVServer();
            server.OnDataReceived += Server_OnDataReceived;
        }

        // =========================================================================
        // 2. 프로그램 시작 (서버 가동 & 로그인 화면 먼저 보여주기)
        // =========================================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            // A. 서버 무조건 시작 (프로그램 켜지자마자 라즈베리파이 접속 가능)
            try
            {
                server.StartServer(9999);
            }
            catch (Exception ex)
            {
                MessageBox.Show("서버 시작 실패: " + ex.Message);
            }

            // B. 화면 초기화: 로그인 패널은 보이고, CCTV 패널은 숨김
            SwitchScreen(isLoginView: true);
        }

        // 화면 전환을 담당하는 헬퍼 함수
        private void SwitchScreen(bool isLoginView)
        {
            if (isLoginView)
            {
                pnlLogin.Visible = true;  // 로그인창 보임
                pnlLogin.Dock = DockStyle.Fill;

                pnlCCTV.Visible = false;  // CCTV창 숨김
                pnlCCTV.Dock = DockStyle.Fill;

                txtID.Focus(); // 커서를 아이디 입력칸에 둠
            }
            else
            {
                pnlLogin.Visible = false; // 로그인창 숨김
                pnlCCTV.Visible = true;   // CCTV창 보임
            }
        }

        // =========================================================================
        // 3. [로그인 버튼] 클릭 이벤트
        // =========================================================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string inputID = txtID.Text;
            string inputPW = txtPW.Text;

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dbPath))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM users WHERE id = @id AND pw = @pw";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", inputID);
                    cmd.Parameters.AddWithValue("@pw", inputPW);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show($"환영합니다, {inputID}님!");

                        // ★ [수정] 로그인 성공 시 사용자 ID 저장
                        currentUserID = inputID;

                        // CCTV 화면으로 전환
                        SwitchScreen(isLoginView: false);

                        // ★ [추가] CCTV 화면의 라벨에 ID 표시
                        // 이 부분은 디자인에 lblLoggedInUser 라벨이 있다는 가정 하에 작성되었습니다.
                        lblLoggedInUser.Text = $"로그인 사용자: {currentUserID}";

                        // 입력한 정보 지우기 (보안)
                        txtID.Clear();
                        txtPW.Clear();
                    }
                    else
                    {
                        MessageBox.Show("아이디 또는 비밀번호를 확인해주세요.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 연결 오류: " + ex.Message);
            }
        }

        // =========================================================================
        // 4. [로그아웃 버튼] 클릭 이벤트
        // =========================================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("로그아웃 하시겠습니까?", "알림", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 다시 로그인 화면으로 전환 (서버는 계속 돌아감)
                SwitchScreen(isLoginView: true);

                // ★ [추가] 로그아웃 시 ID 정보 초기화
                currentUserID = string.Empty;
                lblLoggedInUser.Text = string.Empty; // 또는 "로그인이 필요합니다." 등으로 설정
            }
        }

        // =========================================================================
        // 5. [로그 조회 버튼] 클릭 이벤트
        // =========================================================================
        private void btnShowLogs_Click(object sender, EventArgs e)
        {
            // LogForm 클래스는 이 코드에 포함되지 않았으므로 별도로 정의되어 있어야 합니다.
            LogForm logForm = new LogForm();
            logForm.Show(); // Show()를 써야 CCTV 화면이 안 멈춥니다.
        }

        // =========================================================================
        // 6. 서버 데이터 수신 및 처리 (핵심 로직)
        // =========================================================================
        private void Server_OnDataReceived(object sender, CameraDataEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => Server_OnDataReceived(sender, e)));
                return;
            }

            int idx = e.CamIndex;
            if (idx >= 0 && idx < outputScreens.Length)
            {
                // 1. 실시간 영상은 무조건 계속 보여줌 (끊기면 안 되니까)
                if (outputScreens[idx].Image != null) outputScreens[idx].Image.Dispose();
                outputScreens[idx].Image = (Image)e.Img.Clone();

                // 2. 움직임 감지 처리
                if (e.IsMotionDetected)
                {
                    borderPanels[idx].BackColor = Color.Red; // 빨간 테두리는 즉시 표시

                    // ★ [수정됨] 현재 쿨타임 중이 아닐 때만 저장 프로세스 시작!
                    if (isCoolingDown[idx] == false)
                    {
                        // 비동기로 쿨타임 프로세스 실행 (화면 안 멈춤)
                        ProcessMotionCooldown(idx);
                    }
                }
                else
                {
                    borderPanels[idx].BackColor = Color.LightGreen;
                }
            }
        }

        // =========================================================================
        // 7. 로그 저장 함수 (파일 + DB)
        // =========================================================================
        private void SaveLogToDB(int camId, Image img)
        {
            try
            {
                // 폴더 없으면 생성
                if (!Directory.Exists(imageSavePath)) Directory.CreateDirectory(imageSavePath);

                // 파일 이름 생성 (중복 방지: 밀리초 포함)
                string fileName = $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_Cam{camId + 1}.jpg";
                string fullPath = Path.Combine(imageSavePath, fileName);

                // 이미지 파일 저장
                using (Bitmap bmp = new Bitmap(img))
                {
                    bmp.Save(fullPath, ImageFormat.Jpeg);
                }

                // DB에 기록
                using (SQLiteConnection conn = new SQLiteConnection(dbPath))
                {
                    conn.Open();
                    string sql = "INSERT INTO logs (camera_id, detection_time, image_path) VALUES (@cam, @time, @path)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cam", camId + 1);
                        cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@path", fullPath);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                // 저장 중 에러가 나도 서버가 멈추지 않도록 조용히 넘김 (필요 시 콘솔 출력)
            }
        }

        // ★ [신규 추가] 3초 쿨타임 프로세스 (비동기 async)
        // ★ [수정됨] 0.5초 대기 -> 캡처 -> 2.5초 쿨타임
        private async void ProcessMotionCooldown(int camIdx)
        {
            // 1. 쿨타임 시작 (중복 감지 방지)
            isCoolingDown[camIdx] = true;

            // 2. [변경] 0.5초만 짧게 대기 (반응 속도 UP)
            await System.Threading.Tasks.Task.Delay(500);

            // 3. 0.5초 뒤의 현재 화면을 캡처해서 저장
            if (outputScreens[camIdx].Image != null)
            {
                // 이미지를 복제하여 SaveLogToDB 함수에 전달합니다. (Dispose 오류 방지)
                Image currentImg = (Image)outputScreens[camIdx].Image.Clone();
                SaveLogToDB(camIdx, currentImg);
                currentImg.Dispose(); // 복제한 이미지 객체를 해제합니다.
            }

            // 4. [변경] 남은 2.5초 동안 대기 (총 3초 사이클 유지를 위해)
            await System.Threading.Tasks.Task.Delay(2500);

            // 5. 쿨타임 해제
            isCoolingDown[camIdx] = false;

            // (디버깅용 로그)
            System.Diagnostics.Debug.WriteLine($"카메라 {camIdx + 1} 저장 완료. 쿨타임 끝.");
        }


        // 폼 닫을 때 서버 종료
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // server 객체가 null이 아닐 때만 StopServer 호출
            if (server != null)
            {
                server.StopServer();
            }
        }
    }
}