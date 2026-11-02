using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Lab2
{   
    public partial class MyMatrix
    {
        public static MyMatrix operator +(MyMatrix fist_matrix,MyMatrix second_matrix)
        {
            if (fist_matrix==null || second_matrix == null)
            {
                throw new ArgumentNullException("Матриці повині бути заповненими");
            }

            if (fist_matrix.Height!=second_matrix.Height || 
                fist_matrix.Width != second_matrix.Width)
            {
                throw new ArgumentNullException("Матриці повині бути однаквоими за розміром");
            }

            MyMatrix result = new MyMatrix(fist_matrix);

            for (int i = 0; i < fist_matrix.Height; i++)
            {
                for (int j = 0; j < fist_matrix.Width; j++)
                {
                    result[i, j] = fist_matrix[i, j] + second_matrix[i, j];
                }
            }

            return result;

        }

        public static MyMatrix operator *(MyMatrix fist_matrix, MyMatrix second_matrix)
        {
            if (fist_matrix == null || second_matrix == null)
            {
                throw new ArgumentNullException(fist_matrix == null ? nameof(fist_matrix) : nameof(second_matrix), "Матриці повинні бути заповненими");
            }

            if (fist_matrix.Width != second_matrix.Height)
            {
                throw new ArgumentException("Кількість стовпчиків першої матриці має дорівнювати кількості рядків другої");
            }

            double[,] resultArray = new double[fist_matrix.Height, second_matrix.Width];

            for (int i = 0; i < fist_matrix.Height; i++)
            {
                for (int j = 0; j < second_matrix.Width; j++)
                {
                    double summary = 0;
                    for (int k = 0; k < fist_matrix.Width; k++)
                    {
                        summary += fist_matrix[i, k] * second_matrix[k, j];
                    }
                    resultArray[i, j] = summary;
                }
            }

            return new MyMatrix(resultArray);
        }



        private double[,] GetTransponedArray()
        {
            double[,] transponed = new double[Width,Height];

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    transponed[j, i] = this[i, j];
                }
            }

            return transponed;
        }

        public MyMatrix GetTransponedCopy()
        {
            double[,] transponedArray = GetTransponedArray();
            return new MyMatrix(transponedArray);
        }

        public void TransponeMe()
        {
            double[,] transponedArray = GetTransponedArray();
            matrix = transponedArray;
        }

        public int Return_MaxRow(int y, int x, double[,] clone_matrix)
        {
            int max_rowindex = y;
            double max_elem = Math.Abs(clone_matrix[y, x]);

            for (int i = y + 1; i < Height; i++)
            {
                double currentAbs = Math.Abs(clone_matrix[i, x]);

                if (currentAbs > max_elem)
                {
                    max_elem = currentAbs;
                    max_rowindex = i;
                }
            }

            return max_rowindex;
        }

        public int GetHashcode(double[,] clone_matrix)
        {
            CheckNotNull_Matrix();
            HashCode hash = new HashCode();

            hash.Add(Height);
            hash.Add(Width);

            foreach (var item in matrix)
            {
                hash.Add(item);
            }

            return hash.ToHashCode();
        }

        public void Swap_Rows(double[,] clone_matrix,int firstrow_index,int secondrow_index)
        {
            for(int i = 0;i<Width;i++)
            {
                (clone_matrix[firstrow_index, i], clone_matrix[secondrow_index, i])
                    = (clone_matrix[secondrow_index, i], clone_matrix[firstrow_index, i]);
            }

        }


        public void Build_Column(double divider, int y, int x, double[,] clone_matrix)
        {
            for (int i = y + 1; i < Height; i++)
            {
                double k = clone_matrix[i, x] / divider;

                for (int j = x; j < Width; j++)
                {
                    clone_matrix[i, j] -= clone_matrix[y, j] * k;
                }
            }
        }

        public double CalcDeterminant()
        {
            CheckNotNull_Matrix();

            int hash = GetHashcode(matrix);

            if (determinants.ContainsKey(hash))
            {
                Console.WriteLine("Значення отримано з хешкоду");
                return determinants[hash];
            }

            if (Height == Width && Width!=1)
            {

                if (Height == 2 && Width == 2)
                {
                    double first_sum = matrix[0, 0] * matrix[1, 1];
                    double second_sum = matrix[1, 0] * matrix[0, 1];

                    return first_sum - second_sum;
                }

                else if(Height == 3 && Width == 3)
                {

                    double left_sum = 0;
                    double right_sum = 0;

                    for (int j = 0;j<Width;j++)
                    {    
                        int k = j;
                        int i = 0;

                        double upper_matrix = 1;
                        double lower_matrix = 1;

                        while (i<Height)
                        {
                            if (k >= Width)
                                k -= Width;

                            upper_matrix *= matrix[i, k];
                            lower_matrix *= matrix[Height-1-i,k];

                            i += 1;
                            k += 1;
                        }

                        left_sum += upper_matrix;
                        right_sum += lower_matrix;
                    }

                    return left_sum-right_sum;
                }

                else
                {                   
                    double[,] clone_matrix = (double[,])matrix.Clone();          

                    int y = 0;
                    int x = 0;

                    int mark = 1;

                    double divider = clone_matrix[y, x];

                    while (y<Height-1)
                    {
                        int max_rowindex = Return_MaxRow(y, x, clone_matrix);

                        if (max_rowindex != y)
                        {
                            Swap_Rows(clone_matrix, y, max_rowindex);
                            mark *= -1;                             
                        }

                        divider = clone_matrix[y, x];
                        if (Math.Abs(divider) < 1e-12)
                        {
                            return 0;
                        }

                        Build_Column(divider, y, x, clone_matrix);

                        y += 1;
                        x += 1;
                    }

                    double det = mark;
                    

                    for (int i = 0; i < Height; i++)
                    {
                        det *= clone_matrix[i, i];
                    }

                    determinants.Add(hash, det);

                    return det;
                }
            }

            return matrix[0, 0];
        }
    }
}
