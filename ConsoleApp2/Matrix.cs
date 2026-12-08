using System;



    public class Matrix
    {
        // ========== ПЕРЕМЕННЫЕ КЛАССА ==========
        private double[,] data;  // Двумерный массив вещественных чисел
        private int rows;        // Количество строк
        private int cols;        // Количество столбцов

        // ========== КОНСТРУКТОР ==========
        public Matrix(int rows, int cols)
        {
            this.rows = rows;
            this.cols = cols;
            data = new double[rows, cols];
        }

        // Доступ к элементам матрицы
        public double this[int i, int j]
        {
            get => data[i, j];
            set => data[i, j] = value;
        }

        // ========== МЕТОД 1: СЛОЖЕНИЕ МАТРИЦ ==========
        public Matrix Add(Matrix other)
        {
            if (rows != other.rows || cols != other.cols)
                throw new Exception("Матрицы должны быть одинакового размера!");

            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = this[i, j] + other[i, j];

            return result;
        }

        // ========== МЕТОД 2: УМНОЖЕНИЕ НА ЧИСЛО ==========
        public Matrix MultiplyByNumber(double number)
        {
            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = this[i, j] * number;

            return result;
        }

        // ========== МЕТОД 3: ВЫВОД НА ПЕЧАТЬ ==========
        public void Print()
        {
            Console.WriteLine($"Матрица {rows}×{cols}:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{data[i, j],8:F2}");
                Console.WriteLine();
            }
        }

        // ========== МЕТОД 4: УМНОЖЕНИЕ МАТРИЦ (дополнительно) ==========
        public Matrix Multiply(Matrix other)
        {
            if (cols != other.rows)
                throw new Exception("Число столбцов первой матрицы должно равняться числу строк второй!");

            Matrix result = new Matrix(rows, other.cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < other.cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < cols; k++)
                        sum += this[i, k] * other[k, j];
                    result[i, j] = sum;
                }

            return result;
        }

    }

