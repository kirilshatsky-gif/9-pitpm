namespace _9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("TestName", "Тест");
            dataGridView1.Columns.Add("X", "x (рад)");
            dataGridView1.Columns.Add("Expected", "Ожидаемое");
            dataGridView1.Columns.Add("Actual", "Фактическое");
            dataGridView1.Columns.Add("Error", "Погрешность");
            dataGridView1.Columns.Add("Passed", "Результат");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtX.Text, out double x))
            {
                MessageBox.Show("Введите корректное число (радианы)");
                return;
            }

            lblSin.Text = $"Sin: {MathFunctions.Sin(x):F10}";
            lblCos.Text = $"Cos: {MathFunctions.Cos(x):F10}";
            lblTan.Text = $"Tan: {MathFunctions.Tan(x):F10}";
            lblCsc.Text = $"Csc: {MathFunctions.Csc(x):F10}";
            lblSec.Text = $"Sec: {MathFunctions.Sec(x):F10}";
            lblCot.Text = $"Cot: {MathFunctions.Cot(x):F10}";
        }

        private void btnIntegrationTest_Click(object sender, EventArgs e)
        {
            double[] testAngles = {
                0.0,
                Math.PI / 6,
                Math.PI / 4,
                Math.PI / 3,
                Math.PI / 2,
                2 * Math.PI / 3,
                Math.PI,
                4 * Math.PI / 3,
                3 * Math.PI / 2,
                2 * Math.PI
            };

            var results = IntegrationTest.RunAllTests(testAngles);
            dataGridView1.Rows.Clear();

            foreach (var res in results)
            {
                dataGridView1.Rows.Add(
                    res.TestName,
                    res.X.ToString("F4"),
                    res.Expected.ToString("F6"),
                    double.IsInfinity(res.Actual) ? (res.Actual > 0 ? "∞" : "-∞") : res.Actual.ToString("F6"),
                    double.IsNaN(res.Error) ? "---" : res.Error.ToString("E2"),
                    res.Passed ? "Пройден" : "НЕ ПРОЙДЕН"
                );
            }
        }
    }
}
