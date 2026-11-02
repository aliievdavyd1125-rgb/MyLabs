using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Lab2
{
    using System;
    using System.Linq;

    public partial class MyMatrix
    {
        private double[,] matrix;
        public Dictionary<int, double> determinants = new();

        public MyMatrix(MyMatrix other)
        {   
            
            if (other == null || other.matrix == null)
                throw new ArgumentNullException(nameof(other), "Об'єкт або його матриця не можуть бути null.");

            matrix = (double[,])other.matrix.Clone();
        }


        public MyMatrix(double[,] input_matrix)
        {
            if (input_matrix == null || input_matrix.Length == 0)
                throw new ArgumentException("Масив не може бути порожнім.");

            matrix = (double[,])input_matrix.Clone();
        }


        public MyMatrix(double[][] jaggedArray)
        {
            if (jaggedArray == null || jaggedArray.Length == 0 || jaggedArray[0] == null)
                throw new ArgumentException("Зубчастий масив не може бути порожнім.");

            int rows = jaggedArray.Length;
            int cols = jaggedArray[0].Length;

            for (int i = 0; i < rows; i++)
            {
                if (jaggedArray[i] == null || jaggedArray[i].Length != cols)
                    throw new ArgumentException("Зубчастий масив не є прямокутним!");
            }

            matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = jaggedArray[i][j];
        }


        public MyMatrix(string[] new_matrix)
        {
            if (new_matrix == null || new_matrix.Length == 0 || new_matrix[0] == null)
                throw new ArgumentException("Масив рядків не може бути порожнім.");

            int rows = new_matrix.Length;
            char[] separators = new[] {' ', '\t' };

            double[] firstRow = ParseStringRow(new_matrix[0], separators);
            int cols = firstRow.Length;

            

            for (int i = 1; i < rows; i++)
            {
                double[] row = ParseStringRow(new_matrix[i], separators);

                if (row.Length != cols)
                    throw new ArgumentException($"Рядок {i} має некоректну кількість елементів.");
            }

            matrix = new double[rows, cols];

            for (int i=0;i< rows; i++)
            {   
                double[] row = ParseStringRow(new_matrix[i], separators);

                for (int j = 0; j < cols; j++)
                    matrix[i, j] = row[j];
            }
    
        }

        public MyMatrix(string input)
            : this(input?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
        }


        private static double[] ParseStringRow(string line, char[] separators)
        {
            if (string.IsNullOrWhiteSpace(line))
                throw new ArgumentException("Помилка: Передано порожній рядок для парсингу.");

            try
            {
                return line.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                           .Select(double.Parse)
                           .ToArray();
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException("Не вдалося розпарсити рядок: виявлено нечислові символи або букви.", ex);
            }
        }

        public void CheckNotNull_Matrix()
        {
            if (matrix == null)
            {
                throw new InvalidOperationException("Наразі матриця є пустою.");
            }
        }

        public void Check_index(int row, int col)
        {
            CheckNotNull_Matrix();

            if (row < 0 || row >= matrix.GetLength(0) || col < 0 || col >= matrix.GetLength(1))
            {
                throw new IndexOutOfRangeException($"Індекси [{row}, {col}] виходять за межі матриці.");
            }
        }

        public int Height
        {
            get
            {
                CheckNotNull_Matrix();
                return matrix.GetLength(0);
            }
        }

        public int Width
        {
            get
            {
                CheckNotNull_Matrix();
                return matrix.GetLength(1);
            }
        }

        public int getHeight() => Height;
        public int getWidth() => Width;


        public double this[int row, int col]
        {
            get
            {
                Check_index(row, col);
                return matrix[row, col];
            }
            set
            {
                Check_index(row, col);
                matrix[row, col] = value;
            }
        }
        

        public double getElem(int row, int col)
        {
            return this[row, col]; 
        }

        public void setElem(int row, int col, double value)
        {
            this[row, col] = value;
        }

        public override string ToString()
        {
            if (matrix == null)
            {
                Console.WriteLine("Матриця є пустою");
                return string.Empty;
            }

            int rows = Height;
            int cols = Width;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j]);

                    
                    if (j < cols - 1)
                    {
                        sb.Append('\t');
                    }
                }

                
                if (i < rows - 1)
                {
                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }
    }
}
