using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace TransportTask
{
    /// <summary>
    /// Главное окно: ввод данных транспортной задачи, построение опорного плана
    /// и его оптимизация методом потенциалов.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Последний построенный или оптимизированный план.
        /// </summary>
        private double[,] _lastPlan;

        /// <summary>
        /// Матрица стоимостей, соответствующая <see cref="_lastPlan"/>.
        /// </summary>
        private double[,] _lastC;

        /// <summary>
        /// Число реальных строк и столбцов (без фиктивных) в последнем плане.
        /// </summary>
        private int _lastM, _lastN;

        /// <summary>
        /// Инициализирует окно.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Разбирает строку чисел, разделённых запятой или пробелом.
        /// </summary>
        /// <param name="text">Строка с числами.</param>
        /// <returns>Массив чисел.</returns>
        private static double[] ParseRow(string text)
        {
            return text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(double.Parse).ToArray();
        }

        /// <summary>
        /// Разбирает матрицу из многострочного текста.
        /// </summary>
        /// <param name="text">Текст матрицы (строки через Enter, значения через запятую).</param>
        /// <returns>Двумерный массив стоимостей.</returns>
        private static double[,] ParseMatrix(string text)
        {
            var rows = text.Split('\n').Select(r => r.Trim())
                           .Where(r => r.Length > 0).Select(ParseRow).ToList();
            int m = rows.Count, n = rows[0].Length;
            if (rows.Any(r => r.Length != n))
                throw new ArgumentException("Строки матрицы имеют разную длину");
            var c = new double[m, n];
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++) c[i, j] = rows[i][j];
            return c;
        }

        /// <summary>
        /// Приводит задачу к сбалансированному виду, добавляя фиктивного поставщика или потребителя.
        /// </summary>
        /// <param name="a">Запасы поставщиков.</param>
        /// <param name="b">Потребности потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        private static void Balance(ref double[] a, ref double[] b, ref double[,] c)
        {
            double sumA = a.Sum(), sumB = b.Sum();
            int m = a.Length, n = b.Length;
            if (Math.Abs(sumA - sumB) < 1e-9) return;

            if (sumA < sumB)
            {
                var newA = new double[m + 1]; Array.Copy(a, newA, m); newA[m] = sumB - sumA;
                var newC = new double[m + 1, n];
                for (int i = 0; i < m; i++) for (int j = 0; j < n; j++) newC[i, j] = c[i, j];
                a = newA; c = newC;
            }
            else
            {
                var newB = new double[n + 1]; Array.Copy(b, newB, n); newB[n] = sumA - sumB;
                var newC = new double[m, n + 1];
                for (int i = 0; i < m; i++) for (int j = 0; j < n; j++) newC[i, j] = c[i, j];
                b = newB; c = newC;
            }
        }

        /// <summary>
        /// Строит опорный план методом северо-западного угла.
        /// </summary>
        /// <param name="a">Запасы поставщиков.</param>
        /// <param name="b">Потребности потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <returns>Опорный план.</returns>
        private static double[,] NorthWestCorner(double[] a, double[] b, double[,] c)
        {
            int m = a.Length, n = b.Length;
            var sup = (double[])a.Clone(); var dem = (double[])b.Clone();
            var plan = new double[m, n];
            int i = 0, j = 0;
            while (i < m && j < n)
            {
                double x = Math.Min(sup[i], dem[j]);
                plan[i, j] = x; sup[i] -= x; dem[j] -= x;
                if (sup[i] < 1e-9 && dem[j] < 1e-9) { i++; j++; }
                else if (sup[i] < 1e-9) i++;
                else if (dem[j] < 1e-9) j++;
            }
            return plan;
        }

        /// <summary>
        /// Строит опорный план методом минимальных элементов.
        /// </summary>
        /// <param name="a">Запасы поставщиков.</param>
        /// <param name="b">Потребности потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <returns>Опорный план.</returns>
        private static double[,] MinElement(double[] a, double[] b, double[,] c)
        {
            int m = a.Length, n = b.Length;
            var sup = (double[])a.Clone(); var dem = (double[])b.Clone();
            var plan = new double[m, n];
            var rowDone = new bool[m]; var colDone = new bool[n];
            int remaining = m + n;
            while (remaining > 1)
            {
                double min = double.MaxValue; int bi = -1, bj = -1;
                for (int i = 0; i < m; i++)
                {
                    if (rowDone[i]) continue;
                    for (int j = 0; j < n; j++)
                    {
                        if (colDone[j]) continue;
                        if (c[i, j] < min) { min = c[i, j]; bi = i; bj = j; }
                    }
                }
                if (bi < 0) break;
                double x = Math.Min(sup[bi], dem[bj]);
                plan[bi, bj] = x; sup[bi] -= x; dem[bj] -= x;
                if (sup[bi] < 1e-9) { rowDone[bi] = true; remaining--; }
                if (dem[bj] < 1e-9) { colDone[bj] = true; remaining--; }
            }
            return plan;
        }

        /// <summary>
        /// Вычисляет потенциалы строк и столбцов для заданного плана.
        /// </summary>
        /// <param name="plan">Текущий план.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <param name="m">Число строк.</param>
        /// <param name="n">Число столбцов.</param>
        /// <returns>Массив потенциалов: сначала u, затем v.</returns>
        private static double[] Potentials(double[,] plan, double[,] c, int m, int n)
        {
            var u = new double[m]; var v = new double[n];
            var usedU = new bool[m]; var usedV = new bool[n];
            var queue = new Queue<(int i, int j, bool fromU)>();
            usedU[0] = true; queue.Enqueue((0, -1, true));
            while (queue.Count > 0)
            {
                var (i, j, fromU2) = queue.Dequeue();
                if (fromU2)
                {
                    for (int jj = 0; jj < n; jj++)
                        if (plan[i, jj] > 0 && !usedV[jj])
                        { v[jj] = c[i, jj] - u[i]; usedV[jj] = true; queue.Enqueue((i, jj, false)); }
                }
                else
                {
                    for (int ii = 0; ii < m; ii++)
                        if (plan[ii, j] > 0 && !usedU[ii])
                        { u[ii] = c[ii, j] - v[j]; usedU[ii] = true; queue.Enqueue((ii, j, true)); }
                }
            }
            var uv = new double[m + n];
            Array.Copy(u, uv, m); Array.Copy(v, 0, uv, m, n);
            return uv;
        }

        /// <summary>
        /// Находит цикл перераспределения для клетки (r, c).
        /// </summary>
        /// <param name="plan">Текущий план.</param>
        /// <param name="m">Число строк.</param>
        /// <param name="n">Число столбцов.</param>
        /// <param name="r">Строка свободной клетки.</param>
        /// <param name="c">Столбец свободной клетки.</param>
        /// <returns>Список клеток цикла или <c>null</c>, если цикл не найден.</returns>
        private static List<(int, int)> FindCycle(double[,] plan, int m, int n, int r, int c)
        {
            var path = new List<(int, int)> { (r, c) };
            if (FindCycleDfs(plan, m, n, path, r, c, true)) return path;
            return null;
        }

        /// <summary>
        /// Рекурсивный поиск цикла по строкам и столбцам.
        /// </summary>
        /// <param name="plan">Текущий план.</param>
        /// <param name="m">Число строк.</param>
        /// <param name="n">Число столбцов.</param>
        /// <param name="path">Текущий путь.</param>
        /// <param name="r">Текущая строка.</param>
        /// <param name="c">Текущий столбец.</param>
        /// <param name="byRow">Искать следующую клетку по строке (<c>true</c>) или по столбцу (<c>false</c>).</param>
        /// <returns><c>true</c>, если цикл найден.</returns>
        private static bool FindCycleDfs(double[,] plan, int m, int n, List<(int, int)> path, int r, int c, bool byRow)
        {
            var (sr, sc) = path[0];
            if (byRow)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j == c) continue;
                    bool isStart = (r == sr && j == sc);
                    if (isStart && path.Count >= 4) { path.Add((r, j)); return true; }
                    if (plan[r, j] > 0 && !path.Contains((r, j)))
                    {
                        path.Add((r, j));
                        if (FindCycleDfs(plan, m, n, path, r, j, false)) return true;
                        path.RemoveAt(path.Count - 1);
                    }
                }
            }
            else
            {
                for (int i = 0; i < m; i++)
                {
                    if (i == r) continue;
                    bool isStart = (i == sr && c == sc);
                    if (isStart && path.Count >= 4) { path.Add((i, c)); return true; }
                    if (plan[i, c] > 0 && !path.Contains((i, c)))
                    {
                        path.Add((i, c));
                        if (FindCycleDfs(plan, m, n, path, i, c, true)) return true;
                        path.RemoveAt(path.Count - 1);
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Считает суммарную стоимость плана.
        /// </summary>
        /// <param name="plan">План перевозок.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <returns>Суммарная стоимость.</returns>
        private static double TotalCost(double[,] plan, double[,] c)
        {
            double s = 0;
            for (int i = 0; i < plan.GetLength(0); i++)
                for (int j = 0; j < plan.GetLength(1); j++) s += plan[i, j] * c[i, j];
            return s;
        }

        /// <summary>
        /// Выполняет одну итерацию оптимизации методом потенциалов.
        /// </summary>
        /// <param name="plan">Текущий план (изменяется на месте).</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <param name="m">Число строк.</param>
        /// <param name="n">Число столбцов.</param>
        /// <returns><c>true</c>, если план был улучшен.</returns>
        private static bool OptimizeOnce(double[,] plan, double[,] c, int m, int n)
        {
            var uv = Potentials(plan, c, m, n);
            var u = uv.Take(m).ToArray(); var v = uv.Skip(m).ToArray();

            double minDelta = -1e-9; int bi = -1, bj = -1;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (plan[i, j] <= 0)
                    {
                        double d = c[i, j] - u[i] - v[j];
                        if (d < minDelta) { minDelta = d; bi = i; bj = j; }
                    }
            if (bi < 0) return false;

            var cycle = FindCycle(plan, m, n, bi, bj);
            if (cycle == null || cycle.Count < 4) return false;

            double theta = double.MaxValue;
            for (int k = 1; k < cycle.Count - 1; k += 2)
                theta = Math.Min(theta, plan[cycle[k].Item1, cycle[k].Item2]);

            for (int k = 0; k < cycle.Count - 1; k++)
            {
                var (ci, cj) = cycle[k];
                plan[ci, cj] += (k % 2 == 0) ? theta : -theta;
            }
            return true;
        }

        /// <summary>
        /// Форматирует план в текстовую таблицу.
        /// </summary>
        /// <param name="plan">План перевозок.</param>
        /// <param name="realM">Число реальных поставщиков.</param>
        /// <param name="realN">Число реальных потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <returns>Текстовая таблица плана.</returns>
        private string FormatPlan(double[,] plan, int realM, int realN, double[,] c)
        {
            int m = plan.GetLength(0), n = plan.GetLength(1);
            var sb = new StringBuilder();
            sb.Append("      ");
            for (int j = 0; j < n; j++) sb.Append((j < realN ? "B" + (j + 1) : "Фикт").PadRight(8));
            sb.AppendLine();
            for (int i = 0; i < m; i++)
            {
                sb.Append((i < realM ? "A" + (i + 1) : "Фикт").PadRight(6));
                for (int j = 0; j < n; j++)
                {
                    string cell = plan[i, j] > 0 ? plan[i, j].ToString("G") : "·";
                    sb.Append(cell.PadRight(8));
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        /// <summary>
        /// Читает входные данные и балансирует задачу.
        /// </summary>
        /// <param name="a">Запасы поставщиков.</param>
        /// <param name="b">Потребности потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <param name="realM">Число реальных поставщиков.</param>
        /// <param name="realN">Число реальных потребителей.</param>
        private void PrepareData(out double[] a, out double[] b, out double[,] c,
                                 out int realM, out int realN)
        {
            a = ParseRow(TbSupply.Text); b = ParseRow(TbDemand.Text); c = ParseMatrix(TbCost.Text);
            realM = a.Length; realN = b.Length;
            Balance(ref a, ref b, ref c);
        }

        /// <summary>
        /// Выводит план и его стоимость в интерфейс.
        /// </summary>
        /// <param name="title">Заголовок метода.</param>
        /// <param name="plan">План перевозок.</param>
        /// <param name="a">Запасы поставщиков.</param>
        /// <param name="b">Потребности потребителей.</param>
        /// <param name="c">Матрица стоимостей.</param>
        /// <param name="realM">Число реальных поставщиков.</param>
        /// <param name="realN">Число реальных потребителей.</param>
        private void ShowPlan(string title, double[,] plan, double[] a, double[] b, double[,] c,
                              int realM, int realN)
        {
            _lastPlan = plan; _lastC = c; _lastM = realM; _lastN = realN;
            TbTotalCost.Text = title + ". Стоимость: " + TotalCost(plan, c).ToString("G");
            TbPlan.Text = FormatPlan(plan, realM, realN, c);
        }

        /// <summary>
        /// Строит план методом северо-западного угла.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnNW_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrepareData(out var a, out var b, out var c, out var m, out var n);
                ShowPlan("Северо-западный угол", NorthWestCorner(a, b, c), a, b, c, m, n);
            }
            catch (Exception ex) { Warn(ex); }
        }

        /// <summary>
        /// Строит план методом минимальных элементов.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnMin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrepareData(out var a, out var b, out var c, out var m, out var n);
                ShowPlan("Метод минимальных элементов", MinElement(a, b, c), a, b, c, m, n);
            }
            catch (Exception ex) { Warn(ex); }
        }

        /// <summary>
        /// Оптимизирует последний построенный план методом потенциалов.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnPot_Click(object sender, RoutedEventArgs e)
        {
            if (_lastPlan == null)
            {
                MessageBox.Show("Сначала постройте опорный план (СЗУ или минимальных элементов).",
                    "Нет плана", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                int m = _lastPlan.GetLength(0), n = _lastPlan.GetLength(1);
                var plan = (double[,])_lastPlan.Clone();
                int iter = 0;
                while (OptimizeOnce(plan, _lastC, m, n)) iter++;
                TbTotalCost.Text = $"Оптимум методом потенциалов после {iter} перераспределений. Стоимость: "
                                   + TotalCost(plan, _lastC).ToString("G");
                TbPlan.Text = FormatPlan(plan, _lastM, _lastN, _lastC);
            }
            catch (Exception ex) { Warn(ex); }
        }

        /// <summary>
        /// Показывает сообщение об ошибке ввода.
        /// </summary>
        /// <param name="ex">Исключение.</param>
        private static void Warn(Exception ex)
        {
            MessageBox.Show("Ошибка ввода: " + ex.Message, "Проверьте данные",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
} 