using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Практика_3_ООП
{
    // Класс Matrix — хранит матрицу и операции над ней
    public class Matrix
    {
        private readonly double[,] _data;
        public int Rows { get; } // количество строк
        public int Columns { get; } // количество столбцов

        // Конструктор: создать пустую матрицу заданного размера
        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new ArgumentException("Размеры матрицы должны быть положительными числами");
            Rows = rows;
            Columns = columns;
            _data = new double[rows, columns];
        }

        // Конструктор: создать матрицу из существующего массива
        public Matrix(double[,] data) : this(data.GetLength(0), data.GetLength(1))
        {
            Array.Copy(data, _data, data.Length);
        }

        // Индексатор — доступ к элементам matrix[i, j]
        public double this[int row, int col]
        {
            get => _data[row, col];
            set => _data[row, col] = value;
        }

        // Создаёт матрицу со случайными значениями
        public static Matrix CreateRandom(int rows, int columns, Random random)
        {
            var matrix = new Matrix(rows, columns);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < columns; j++)
                    matrix[i, j] = random.NextDouble() * 10;
            return matrix;
        }

        // Параллельное сложение: A + B
        public static Matrix AddParallel(Matrix a, Matrix b, int numberOfTasks)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Размеры матриц должны совпадать");

            var result = new Matrix(a.Rows, a.Columns);
            int rowsPerTask = a.Rows / numberOfTasks;
            int remainingRows = a.Rows % numberOfTasks;
            var tasks = new Task[numberOfTasks];
            int currentRow = 0;

            for (int i = 0; i < numberOfTasks; i++)
            {
                int taskRows = rowsPerTask + (i < remainingRows ? 1 : 0);
                if (taskRows == 0) continue;
                int startRow = currentRow;
                int endRow = startRow + taskRows;
                tasks[i] = Task.Run(() => AddRows(a, b, result, startRow, endRow));
                currentRow = endRow;
            }
            Task.WaitAll(tasks);
            return result;
        }

        // Параллельное вычитание: A - B
        public static Matrix SubtractParallel(Matrix a, Matrix b, int numberOfTasks)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Размеры матриц должны совпадать");

            var result = new Matrix(a.Rows, a.Columns);
            int rowsPerTask = a.Rows / numberOfTasks;
            int remainingRows = a.Rows % numberOfTasks;
            var tasks = new Task[numberOfTasks];
            int currentRow = 0;

            for (int i = 0; i < numberOfTasks; i++)
            {
                int taskRows = rowsPerTask + (i < remainingRows ? 1 : 0);
                if (taskRows == 0) continue;
                int startRow = currentRow;
                int endRow = startRow + taskRows;
                tasks[i] = Task.Run(() => SubtractRows(a, b, result, startRow, endRow));
                currentRow = endRow;
            }
            Task.WaitAll(tasks);
            return result;
        }

        // Параллельное умножение: A * B
        public static Matrix MultiplyParallel(Matrix a, Matrix b, int numberOfTasks)
        {
            if (a.Columns != b.Rows)
                throw new ArgumentException("Число столбцов первой матрицы должно равняться числу строк второй");

            var result = new Matrix(a.Rows, b.Columns);
            int rowsPerTask = a.Rows / numberOfTasks;
            int remainingRows = a.Rows % numberOfTasks;
            var tasks = new Task[numberOfTasks];
            int currentRow = 0;

            for (int i = 0; i < numberOfTasks; i++)
            {
                int taskRows = rowsPerTask + (i < remainingRows ? 1 : 0);
                if (taskRows == 0) continue;
                int startRow = currentRow;
                int endRow = startRow + taskRows;
                tasks[i] = Task.Run(() => MultiplyRows(a, b, result, startRow, endRow));
                currentRow = endRow;
            }
            Task.WaitAll(tasks);
            return result;
        }

        // Последовательное сложение: A + B
        public static Matrix AddSequential(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Размеры матриц должны совпадать");
            var result = new Matrix(a.Rows, a.Columns);
            AddRows(a, b, result, 0, a.Rows);
            return result;
        }

        // Последовательное вычитание: A - B
        public static Matrix SubtractSequential(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Размеры матриц должны совпадать");
            var result = new Matrix(a.Rows, a.Columns);
            SubtractRows(a, b, result, 0, a.Rows);
            return result;
        }

        // Последовательное умножение: A * B
        public static Matrix MultiplySequential(Matrix a, Matrix b)
        {
            if (a.Columns != b.Rows)
                throw new ArgumentException("Число столбцов первой матрицы должно равняться числу строк второй");
            var result = new Matrix(a.Rows, b.Columns);
            MultiplyRows(a, b, result, 0, a.Rows);
            return result;
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ

        // Обрабатывает диапазон строк при сложении
        public static void AddRows(Matrix a, Matrix b, Matrix result, int startRow, int endRow)
        {
            for (int i = startRow; i < endRow; i++)
                for (int j = 0; j < a.Columns; j++)
                    result[i, j] = a[i, j] + b[i, j];
        }

        // Обрабатывает диапазон строк при вычитании
        public static void SubtractRows(Matrix a, Matrix b, Matrix result, int startRow, int endRow)
        {
            for (int i = startRow; i < endRow; i++)
                for (int j = 0; j < a.Columns; j++)
                    result[i, j] = a[i, j] - b[i, j];
        }

        // Обрабатывает диапазон строк при умножении
        public static void MultiplyRows(Matrix a, Matrix b, Matrix result, int startRow, int endRow)
        {
            for (int i = startRow; i < endRow; i++)
                for (int j = 0; j < b.Columns; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.Columns; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
        }

        // Проверяет, что две матрицы совпадают с заданной точностью
        public static bool AreEqual(Matrix a, Matrix b, double epsilon = 1e-10)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                return false;
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Columns; j++)
                    if (Math.Abs(a[i, j] - b[i, j]) > epsilon)
                        return false;
            return true;
        }
    }

    // Точка входа в программу
    public class Program
    {
        public static void Main()
        {
            const int size = 500;                                   // размер матриц N×N
            int numberOfTasks = Environment.ProcessorCount;         // количество задач = число ядер ЦП
            var random = new Random();

            // Создаём случайные матрицы A, B, C, D
            Console.WriteLine("Создание матриц A, B, C, D...");
            var matrixA = Matrix.CreateRandom(size, size, random);
            var matrixB = Matrix.CreateRandom(size, size, random);
            var matrixC = Matrix.CreateRandom(size, size, random);
            var matrixD = Matrix.CreateRandom(size, size, random);
            Console.WriteLine("Матрицы созданы.");
            Console.WriteLine();

            // ПАРАЛЛЕЛЬНЫЙ РАСЧЁТ
            Console.WriteLine("Параллельный расчёт (A + B) * (C - D)");
            var stopwatch = Stopwatch.StartNew();

            var sumParallel  = Matrix.AddParallel(matrixA, matrixB, numberOfTasks);   // A + B
            var diffParallel = Matrix.SubtractParallel(matrixC, matrixD, numberOfTasks); // C - D
            var resultParallel = Matrix.MultiplyParallel(sumParallel, diffParallel, numberOfTasks); // (A+B)*(C-D)

            stopwatch.Stop();
            Console.WriteLine($"Параллельный расчёт занял: {stopwatch.ElapsedMilliseconds} мс");
            Console.WriteLine();

            // ПОСЛЕДОВАТЕЛЬНЫЙ РАСЧЁТ
            Console.WriteLine("Последовательный расчёт (A + B) * (C - D)");
            stopwatch.Restart();

            var sumSequential  = Matrix.AddSequential(matrixA, matrixB);       // A + B
            var diffSequential = Matrix.SubtractSequential(matrixC, matrixD);  // C - D
            var resultSequential = Matrix.MultiplySequential(sumSequential, diffSequential); // (A+B)*(C-D)

            stopwatch.Stop();
            Console.WriteLine($"Последовательный расчёт занял: {stopwatch.ElapsedMilliseconds} мс");
            Console.WriteLine();

            //  ПРОВЕРКА КОРРЕКТНОСТИ
            bool correct = Matrix.AreEqual(resultParallel, resultSequential);
            Console.WriteLine($"Результаты {(correct ? "совпадают ✓" : "не совпадают ✗")}");
        }
    }
}
