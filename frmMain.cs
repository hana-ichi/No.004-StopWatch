using System.Diagnostics;

namespace StopWatchStudy
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // Startボタン（Start button）
        private async void btnStart_Click(object sender, EventArgs e)
        {
            ((Button)sender).Enabled = false;
            rtbDelta.Clear();

            // 待ち時間とループ回数設定
            var timeMS = int.Parse(txtTime.Text);
            var count = sender == btnStart ? 1 : 1000;

            // 1回または1000回実行
            int errCount = 0;    
            for (int i = 0; i < count; i++)
            {
                // タイマー実行
                var delta = await TimerMS(timeMS);
                errCount += delta >= 1.0 ? 1 : 0;

                // 結果表示
                rtbDelta.AppendText(delta.ToString("f5") + Environment.NewLine);

                // カウントアップ
                if (sender == btn1000)
                { 
                    btn1000.Text = (i + 1).ToString();
                    btn1000.Update();
                }
            }

            // エラー数表示
            rtbDelta.AppendText($"Err = {errCount.ToString()}" + Environment.NewLine);

            ((Button)sender).Enabled = true;
        }

        // Timer
        private async Task<double> TimerMS(int timeMS)
        {
            var sw = Stopwatch.StartNew();

            // ラフに待つ（CPUに負荷をかけない）
            while (timeMS > sw.Elapsed.TotalMilliseconds + 100)
                await Task.Delay(1);

            // 正確に待つ（CPUを占有して待つ）
            while (timeMS > sw.Elapsed.TotalMilliseconds)
                Thread.SpinWait(100); // 100はループ回数

            sw.Stop();

            // 目標時間との差を返す
            return sw.Elapsed.TotalMilliseconds - timeMS;
        }
    }
}
