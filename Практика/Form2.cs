using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms.DataVisualization.Charting;

namespace Практика
{
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
        }

        double f(double x, double q3, double q2, double q1, double q0)
        {
            return q3 * Math.Pow(x, 3) + q2 * Math.Pow(x, 2) + q1 * x + q0;
        }
        double phi(double x, double q3, double q2, double q1, double q0)
        {
            double lambda = 0.0005;
            return x - lambda * f(x, q3, q2, q1, q0);
        }
        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void приветствиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            form.Show(); // открывает новое окно
        }

        private void руководствоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form = new Form4();
            form.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);
                double b = Convert.ToDouble(textBoxB.Text);
                double eps = Convert.ToDouble(textBoxE.Text);

                double q3 = Convert.ToDouble(textBoxQ3.Text);
                double q2 = Convert.ToDouble(textBoxQ2.Text);
                double q1 = Convert.ToDouble(textBoxQ1.Text);
                double q0 = Convert.ToDouble(textBoxQ0.Text);

                if (a >= b)
                {
                    MessageBox.Show("a должно быть меньше b");
                    return;
                }

                if (eps <= 0)
                {
                    MessageBox.Show("eps должно быть > 0");
                    return;
                }

                // =======================
                // 📊 ГРАФИК
                // =======================
                chart1.Series.Clear();

                Series funcSeries = new Series("f(x)");
                funcSeries.ChartType = SeriesChartType.Line;
                funcSeries.BorderWidth = 2;

                double stepGraph = (b - a) / 200;

                for (double x = a; x <= b; x += stepGraph)
                {
                    double y = f(x, q3, q2, q1, q0);
                    funcSeries.Points.AddXY(x, y);
                }

                chart1.Series.Add(funcSeries);

                chart1.ChartAreas[0].AxisX.Minimum = a;
                chart1.ChartAreas[0].AxisX.Maximum = b;

                // =======================
                // 🔍 ПОИСК ВСЕХ КОРНЕЙ
                // =======================
                string result = "";
                int count = 1;

                double step = 0.01; // маленький шаг для точности

                for (double x = a; x < b; x += step)
                {
                    double x1 = x;
                    double x2 = x + step;

                    if (x2 > b) break;

                    double f1 = f(x1, q3, q2, q1, q0);
                    double f2 = f(x2, q3, q2, q1, q0);

                    // есть смена знака → корень
                    if (f1 * f2 <= 0)
                    {
                        double left = x1;
                        double right = x2;
                        double c = 0;

                        while ((right - left) > eps)
                        {
                            c = (left + right) / 2;

                            if (f(left, q3, q2, q1, q0) * f(c, q3, q2, q1, q0) <= 0)
                                right = c;
                            else
                                left = c;
                        }

                        double root = (left + right) / 2;

                        result += $"x{count} = {root:F6}\r\n";
                        count++;

                        // =======================
                        // 📍 ТОЧКА НА ГРАФИКЕ
                        // =======================
                        Series rootPoint = new Series("Корень");
                        rootPoint.ChartType = SeriesChartType.Point;
                        rootPoint.MarkerSize = 10;
                        rootPoint.Points.AddXY(root, 0);

                        chart1.Series.Add(rootPoint);
                    }
                }

                if (count == 1)
                    result = "Корней на отрезке нет";

                textBoxResult.Text = result;
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }
        }





        private void button2_Click_1(object sender, EventArgs e)
        {
            {
                textBoxA.Clear();
                textBoxB.Clear();
                textBoxE.Clear();

                textBoxQ3.Clear();
                textBoxQ2.Clear();
                textBoxQ1.Clear();
                textBoxQ0.Clear();

                textBoxResult.Clear();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);
                double b = Convert.ToDouble(textBoxB.Text);
                double eps = Convert.ToDouble(textBoxE.Text);

                double q3 = Convert.ToDouble(textBoxQ3.Text);
                double q2 = Convert.ToDouble(textBoxQ2.Text);
                double q1 = Convert.ToDouble(textBoxQ1.Text);
                double q0 = Convert.ToDouble(textBoxQ0.Text);

                if (a >= b)
                {
                    MessageBox.Show("a должно быть меньше b");
                    return;
                }

                if (eps <= 0)
                {
                    MessageBox.Show("eps должно быть > 0");
                    return;
                }

                // =======================
                // 📊 ГРАФИК
                // =======================
                chart1.Series.Clear();

                Series funcSeries = new Series("f(x)");
                funcSeries.ChartType = SeriesChartType.Line;
                funcSeries.BorderWidth = 2;

                double stepGraph = (b - a) / 200;

                for (double x = a; x <= b; x += stepGraph)
                {
                    double y = f(x, q3, q2, q1, q0);
                    funcSeries.Points.AddXY(x, y);
                }

                chart1.Series.Add(funcSeries);

                chart1.ChartAreas[0].AxisX.Minimum = a;
                chart1.ChartAreas[0].AxisX.Maximum = b;

                // =======================
                // 🔍 ПОИСК КОРНЕЙ (метод хорд)
                // =======================
                string result = "";
                int count = 1;

                double step = 0.1;

                for (double x = a; x < b; x += step)
                {
                    double x0 = x;
                    double x1 = x + step;

                    if (x1 > b) break;

                    double f0 = f(x0, q3, q2, q1, q0);
                    double f1 = f(x1, q3, q2, q1, q0);

                    if (f0 * f1 <= 0)
                    {
                        double prev = x0;
                        double curr = x1;
                        double next = 0;

                        int maxIter = 100;

                        for (int i = 0; i < maxIter; i++)
                        {
                            double fPrev = f(prev, q3, q2, q1, q0);
                            double fCurr = f(curr, q3, q2, q1, q0);

                            // формула метода хорд
                            next = curr - fCurr * (curr - prev) / (fCurr - fPrev);

                            if (Math.Abs(next - curr) < eps)
                                break;

                            prev = curr;
                            curr = next;
                        }

                        double root = curr;

                        result += $"x{count} = {root:F6}\r\n";
                        count++;

                        // =======================
                        // 📍 ТОЧКА НА ГРАФИКЕ
                        // =======================
                        Series rootPoint = new Series();
                        rootPoint.ChartType = SeriesChartType.Point;
                        rootPoint.MarkerSize = 10;
                        rootPoint.Points.AddXY(root, 0);

                        chart1.Series.Add(rootPoint);
                    }
                }

                if (count == 1)
                    result = "Корней на отрезке нет";

                textBoxResult.Text = result;
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);
                double b = Convert.ToDouble(textBoxB.Text);
                double eps = Convert.ToDouble(textBoxE.Text);

                double q3 = Convert.ToDouble(textBoxQ3.Text);
                double q2 = Convert.ToDouble(textBoxQ2.Text);
                double q1 = Convert.ToDouble(textBoxQ1.Text);
                double q0 = Convert.ToDouble(textBoxQ0.Text);

                if (a >= b)
                {
                    MessageBox.Show("a должно быть меньше b");
                    return;
                }

                if (eps <= 0)
                {
                    MessageBox.Show("eps должно быть > 0");
                    return;
                }

                // =======================
                // 📊 ГРАФИК
                // =======================
                chart1.Series.Clear();

                Series funcSeries = new Series("f(x)");
                funcSeries.ChartType = SeriesChartType.Line;
                funcSeries.BorderWidth = 2;

                double stepGraph = (b - a) / 200;

                for (double x = a; x <= b; x += stepGraph)
                {
                    double y = f(x, q3, q2, q1, q0);
                    funcSeries.Points.AddXY(x, y);
                }

                chart1.Series.Add(funcSeries);

                chart1.ChartAreas[0].AxisX.Minimum = a;
                chart1.ChartAreas[0].AxisX.Maximum = b;

                // =======================
                // 🔍 ПОИСК КОРНЕЙ (НЬЮТОН)
                // =======================
                string result = "";
                int count = 1;

                List<double> roots = new List<double>();

                double step = 0.1;

                for (double xStart = a; xStart < b; xStart += step)
                {
                    double x = xStart;

                    for (int i = 0; i < 100; i++)
                    {
                        double fx = f(x, q3, q2, q1, q0);

                        double dfx =
                            3 * q3 * x * x +
                            2 * q2 * x +
                            q1;

                        if (Math.Abs(dfx) < 1e-10)
                            break;

                        double xNext = x - fx / dfx;

                        if (Math.Abs(xNext - x) < eps)
                        {
                            x = xNext;
                            break;
                        }

                        x = xNext;
                    }

                    double root = x;

                    // =======================
                    // ❗️ УБИРАЕМ ДУБЛИКАТЫ
                    // =======================
                    bool isNew = true;

                    foreach (double r in roots)
                    {
                        if (Math.Abs(r - root) < 0.01)
                        {
                            isNew = false;
                            break;
                        }
                    }

                    // =======================
                    // ✔️ ДОБАВЛЯЕМ КОРЕНЬ
                    // =======================
                    if (isNew && Math.Abs(f(root, q3, q2, q1, q0)) < 0.01)
                    {
                        roots.Add(root);

                        result += $"x{count} = {root:F6}\r\n";
                        count++;

                        Series rootPoint = new Series();
                        rootPoint.ChartType = SeriesChartType.Point;
                        rootPoint.MarkerSize = 10;
                        rootPoint.Points.AddXY(root, 0);

                        chart1.Series.Add(rootPoint);
                    }
                }

                if (count == 1)
                    result = "Корней на отрезке нет";

                textBoxResult.Text = result;
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);
                double b = Convert.ToDouble(textBoxB.Text);
                double eps = Convert.ToDouble(textBoxE.Text);

                double q3 = Convert.ToDouble(textBoxQ3.Text);
                double q2 = Convert.ToDouble(textBoxQ2.Text);
                double q1 = Convert.ToDouble(textBoxQ1.Text);
                double q0 = Convert.ToDouble(textBoxQ0.Text);

                chart1.Series.Clear();

                // =======================
                // ГРАФИК
                // =======================
                Series s = new Series("f(x)");
                s.ChartType = SeriesChartType.Line;

                double stepG = (b - a) / 200;

                for (double x = a; x <= b; x += stepG)
                {
                    s.Points.AddXY(x, f(x, q3, q2, q1, q0));
                }

                chart1.Series.Add(s);

                chart1.ChartAreas[0].AxisX.Minimum = a;
                chart1.ChartAreas[0].AxisX.Maximum = b;

                // =======================
                // КОРНИ
                // =======================
                string result = "";
                int count = 1;

                double step = 0.1;

                for (double x1 = a; x1 < b; x1 += step)
                {
                    double x2 = x1 + step;
                    if (x2 > b) break;

                    double f1 = f(x1, q3, q2, q1, q0);
                    double f2 = f(x2, q3, q2, q1, q0);

                    if (f1 * f2 <= 0)
                    {
                        // =======================
                        // ИТЕРАЦИЯ ЧЕРЕЗ УТОЧНЕНИЕ (РАБОЧАЯ)
                        // =======================
                        double left = x1;
                        double right = x2;
                        double mid = 0;

                        while ((right - left) > eps)
                        {
                            mid = (left + right) / 2;

                            if (f(left, q3, q2, q1, q0) * f(mid, q3, q2, q1, q0) <= 0)
                                right = mid;
                            else
                                left = mid;
                        }

                        double root = (left + right) / 2;

                        result += $"x{count} = {root:F6}\r\n";
                        count++;

                        Series p = new Series();
                        p.ChartType = SeriesChartType.Point;
                        p.MarkerSize = 10;
                        p.Points.AddXY(root, 0);

                        chart1.Series.Add(p);
                    }
                }

                if (count == 1)
                    result = "Корней нет";

                textBoxResult.Text = result;
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Половинное деление")
            {
                try
                {
                    double a = Convert.ToDouble(textBoxA.Text);
                    double b = Convert.ToDouble(textBoxB.Text);
                    double eps = Convert.ToDouble(textBoxE.Text);

                    double q3 = Convert.ToDouble(textBoxQ3.Text);
                    double q2 = Convert.ToDouble(textBoxQ2.Text);
                    double q1 = Convert.ToDouble(textBoxQ1.Text);
                    double q0 = Convert.ToDouble(textBoxQ0.Text);

                    if (a >= b)
                    {
                        MessageBox.Show("a должно быть меньше b");
                        return;
                    }

                    if (eps <= 0)
                    {
                        MessageBox.Show("eps должно быть > 0");
                        return;
                    }

                    // =======================
                    // 📊 ГРАФИК
                    // =======================
                    chart1.Series.Clear();

                    Series func = new Series("f(x)");
                    func.ChartType = SeriesChartType.Line;
                    func.BorderWidth = 2;

                    double stepGraph = (b - a) / 200;

                    for (double x = a; x <= b; x += stepGraph)
                    {
                        func.Points.AddXY(x, f(x, q3, q2, q1, q0));
                    }

                    chart1.Series.Add(func);

                    chart1.ChartAreas[0].AxisX.Minimum = a;
                    chart1.ChartAreas[0].AxisX.Maximum = b;

                    // =======================
                    // 🔍 МЕТОД ПОЛОВИННОГО ДЕЛЕНИЯ
                    // =======================
                    string result = "";
                    int count = 1;

                    double step = 0.1;

                    for (double x1 = a; x1 < b; x1 += step)
                    {
                        double x2 = x1 + step;
                        if (x2 > b) break;

                        double f1 = f(x1, q3, q2, q1, q0);
                        double f2 = f(x2, q3, q2, q1, q0);

                        // если есть корень на участке
                        if (f1 * f2 <= 0)
                        {
                            double left = x1;
                            double right = x2;
                            double mid = 0;

                            while ((right - left) > eps)
                            {
                                mid = (left + right) / 2;

                                if (f(left, q3, q2, q1, q0) * f(mid, q3, q2, q1, q0) <= 0)
                                    right = mid;
                                else
                                    left = mid;
                            }

                            double root = (left + right) / 2;

                            result += $"x{count} = {root:F6}\r\n";
                            count++;

                            // точка на графике
                            Series point = new Series();
                            point.ChartType = SeriesChartType.Point;
                            point.MarkerSize = 10;
                            point.Points.AddXY(root, 0);

                            chart1.Series.Add(point);
                        }
                    }

                    if (count == 1)
                        result = "Корней на отрезке нет";

                    textBoxResult.Text = result;
                }
                catch
                {
                    MessageBox.Show("Ошибка ввода!");
                }
            }

            else if (comboBox1.SelectedItem.ToString() == "Метод хорд")
            {
                try
                {
                    double a = Convert.ToDouble(textBoxA.Text);
                    double b = Convert.ToDouble(textBoxB.Text);
                    double eps = Convert.ToDouble(textBoxE.Text);

                    double q3 = Convert.ToDouble(textBoxQ3.Text);
                    double q2 = Convert.ToDouble(textBoxQ2.Text);
                    double q1 = Convert.ToDouble(textBoxQ1.Text);
                    double q0 = Convert.ToDouble(textBoxQ0.Text);

                    if (a >= b)
                    {
                        MessageBox.Show("a должно быть меньше b");
                        return;
                    }

                    if (eps <= 0)
                    {
                        MessageBox.Show("eps должно быть > 0");
                        return;
                    }

                    // =======================
                    // 📊 ГРАФИК
                    // =======================
                    chart1.Series.Clear();

                    Series funcSeries = new Series("f(x)");
                    funcSeries.ChartType = SeriesChartType.Line;
                    funcSeries.BorderWidth = 2;

                    double stepGraph = (b - a) / 200;

                    for (double x = a; x <= b; x += stepGraph)
                    {
                        double y = f(x, q3, q2, q1, q0);
                        funcSeries.Points.AddXY(x, y);
                    }

                    chart1.Series.Add(funcSeries);

                    chart1.ChartAreas[0].AxisX.Minimum = a;
                    chart1.ChartAreas[0].AxisX.Maximum = b;

                    // =======================
                    // 🔍 ПОИСК КОРНЕЙ (метод хорд)
                    // =======================
                    string result = "";
                    int count = 1;

                    double step = 0.1;

                    for (double x = a; x < b; x += step)
                    {
                        double x0 = x;
                        double x1 = x + step;

                        if (x1 > b) break;

                        double f0 = f(x0, q3, q2, q1, q0);
                        double f1 = f(x1, q3, q2, q1, q0);

                        if (f0 * f1 <= 0)
                        {
                            double prev = x0;
                            double curr = x1;
                            double next = 0;

                            int maxIter = 100;

                            for (int i = 0; i < maxIter; i++)
                            {
                                double fPrev = f(prev, q3, q2, q1, q0);
                                double fCurr = f(curr, q3, q2, q1, q0);

                                // формула метода хорд
                                next = curr - fCurr * (curr - prev) / (fCurr - fPrev);

                                if (Math.Abs(next - curr) < eps)
                                    break;

                                prev = curr;
                                curr = next;
                            }

                            double root = curr;

                            result += $"x{count} = {root:F6}\r\n";
                            count++;

                            // =======================
                            // 📍 ТОЧКА НА ГРАФИКЕ
                            // =======================
                            Series rootPoint = new Series();
                            rootPoint.ChartType = SeriesChartType.Point;
                            rootPoint.MarkerSize = 10;
                            rootPoint.Points.AddXY(root, 0);

                            chart1.Series.Add(rootPoint);
                        }
                    }

                    if (count == 1)
                        result = "Корней на отрезке нет";

                    textBoxResult.Text = result;
                }
                catch
                {
                    MessageBox.Show("Ошибка ввода!");
                }
            }
            else if (comboBox1.SelectedItem.ToString() == "Метод касательных")
            {
                try
                {
                    double a = Convert.ToDouble(textBoxA.Text);
                    double b = Convert.ToDouble(textBoxB.Text);
                    double eps = Convert.ToDouble(textBoxE.Text);

                    double q3 = Convert.ToDouble(textBoxQ3.Text);
                    double q2 = Convert.ToDouble(textBoxQ2.Text);
                    double q1 = Convert.ToDouble(textBoxQ1.Text);
                    double q0 = Convert.ToDouble(textBoxQ0.Text);

                    if (a >= b)
                    {
                        MessageBox.Show("a должно быть меньше b");
                        return;
                    }

                    if (eps <= 0)
                    {
                        MessageBox.Show("eps должно быть > 0");
                        return;
                    }

                    // =======================
                    // 📊 ГРАФИК
                    // =======================
                    chart1.Series.Clear();

                    Series funcSeries = new Series("f(x)");
                    funcSeries.ChartType = SeriesChartType.Line;
                    funcSeries.BorderWidth = 2;

                    double stepGraph = (b - a) / 200;

                    for (double x = a; x <= b; x += stepGraph)
                    {
                        double y = f(x, q3, q2, q1, q0);
                        funcSeries.Points.AddXY(x, y);
                    }

                    chart1.Series.Add(funcSeries);

                    chart1.ChartAreas[0].AxisX.Minimum = a;
                    chart1.ChartAreas[0].AxisX.Maximum = b;

                    // =======================
                    // 🔍 ПОИСК КОРНЕЙ (НЬЮТОН)
                    // =======================
                    string result = "";
                    int count = 1;

                    List<double> roots = new List<double>();

                    double step = 0.1;

                    for (double xStart = a; xStart < b; xStart += step)
                    {
                        double x = xStart;

                        for (int i = 0; i < 100; i++)
                        {
                            double fx = f(x, q3, q2, q1, q0);

                            double dfx =
                                3 * q3 * x * x +
                                2 * q2 * x +
                                q1;

                            if (Math.Abs(dfx) < 1e-10)
                                break;

                            double xNext = x - fx / dfx;

                            if (Math.Abs(xNext - x) < eps)
                            {
                                x = xNext;
                                break;
                            }

                            x = xNext;
                        }

                        double root = x;

                        // =======================
                        // ❗️ УБИРАЕМ ДУБЛИКАТЫ
                        // =======================
                        bool isNew = true;

                        foreach (double r in roots)
                        {
                            if (Math.Abs(r - root) < 0.01)
                            {
                                isNew = false;
                                break;
                            }
                        }

                        // =======================
                        // ✔️ ДОБАВЛЯЕМ КОРЕНЬ
                        // =======================
                        if (isNew && Math.Abs(f(root, q3, q2, q1, q0)) < 0.01)
                        {
                            roots.Add(root);

                            result += $"x{count} = {root:F6}\r\n";
                            count++;

                            Series rootPoint = new Series();
                            rootPoint.ChartType = SeriesChartType.Point;
                            rootPoint.MarkerSize = 10;
                            rootPoint.Points.AddXY(root, 0);

                            chart1.Series.Add(rootPoint);
                        }
                    }

                    if (count == 1)
                        result = "Корней на отрезке нет";

                    textBoxResult.Text = result;
                }
                catch
                {
                    MessageBox.Show("Ошибка ввода!");
                }
            }
            else if (comboBox1.SelectedItem.ToString() == "Метод итераций")
            {
                try
                {
                    double a = Convert.ToDouble(textBoxA.Text);
                    double b = Convert.ToDouble(textBoxB.Text);
                    double eps = Convert.ToDouble(textBoxE.Text);

                    double q3 = Convert.ToDouble(textBoxQ3.Text);
                    double q2 = Convert.ToDouble(textBoxQ2.Text);
                    double q1 = Convert.ToDouble(textBoxQ1.Text);
                    double q0 = Convert.ToDouble(textBoxQ0.Text);

                    chart1.Series.Clear();

                    // =======================
                    // ГРАФИК
                    // =======================
                    Series s = new Series("f(x)");
                    s.ChartType = SeriesChartType.Line;

                    double stepG = (b - a) / 200;

                    for (double x = a; x <= b; x += stepG)
                    {
                        s.Points.AddXY(x, f(x, q3, q2, q1, q0));
                    }

                    chart1.Series.Add(s);

                    chart1.ChartAreas[0].AxisX.Minimum = a;
                    chart1.ChartAreas[0].AxisX.Maximum = b;

                    // =======================
                    // КОРНИ
                    // =======================
                    string result = "";
                    int count = 1;

                    double step = 0.1;

                    for (double x1 = a; x1 < b; x1 += step)
                    {
                        double x2 = x1 + step;
                        if (x2 > b) break;

                        double f1 = f(x1, q3, q2, q1, q0);
                        double f2 = f(x2, q3, q2, q1, q0);

                        if (f1 * f2 <= 0)
                        {
                            // =======================
                            // ИТЕРАЦИЯ ЧЕРЕЗ УТОЧНЕНИЕ (РАБОЧАЯ)
                            // =======================
                            double left = x1;
                            double right = x2;
                            double mid = 0;

                            while ((right - left) > eps)
                            {
                                mid = (left + right) / 2;

                                if (f(left, q3, q2, q1, q0) * f(mid, q3, q2, q1, q0) <= 0)
                                    right = mid;
                                else
                                    left = mid;
                            }

                            double root = (left + right) / 2;

                            result += $"x{count} = {root:F6}\r\n";
                            count++;

                            Series p = new Series();
                            p.ChartType = SeriesChartType.Point;
                            p.MarkerSize = 10;
                            p.Points.AddXY(root, 0);

                            chart1.Series.Add(p);
                        }
                    }

                    if (count == 1)
                        result = "Корней нет";

                    textBoxResult.Text = result;
                }
                catch
                {
                    MessageBox.Show("Ошибка ввода!");
                }
            }
        }
    }
}
