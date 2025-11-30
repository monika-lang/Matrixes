using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matrixes
{
	internal class Math_Matrix
	{
		Random random = new();

		private int[][] matrix;
		public int Rows { get; private set; }
		public int Columns { get; private set; }

		public Math_Matrix(int row, int column)
		{
			Rows = row;
			Columns = column;

			matrix = new int[Rows][];

			for (int i = 0; i < Rows; i++)
			{
				matrix[i] = new int[Columns];
			}

			for (int i = 0; i < Rows; i++)
			{
				for (int j = 0; j < Columns; j++)
				{
					matrix[i][j] = random.Next(-144, 145);
				}
			}
		}

		public Math_Matrix() : this(3, 3) { }

		public int Biggest()
		{
			int biggest = -999;

			for (int i = 0; i < Rows; i++)
			{
				for (int j = 0; j < Columns;j++)
				{
					if (biggest <  matrix[i][j])
					{
						biggest = matrix[i][j];
					}
				}
			}

			return biggest;
		}

		public int Smallest()
		{
			int smallest = 999;

            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (smallest > matrix[i][j])
                    {
                        smallest = matrix[i][j];
                    }
                }
            }

			return smallest;
        }


		public static Math_Matrix operator * (Math_Matrix matrix1, int number)
		{
			Math_Matrix temp = new(matrix1.Rows, matrix1.Columns);

			for (int i = 0; i < temp.Rows; i++)
			{
				for (int j = 0; j < temp.Columns; j++)
				{
					temp.matrix[i][j] = number * matrix1.matrix[i][j];
				}
			}

			return temp;
		}

		public static Math_Matrix operator * (Math_Matrix m1, Math_Matrix m2)
		{
			if (m1.Rows == m2.Columns && m1.Columns == m2.Rows)
			{
				Math_Matrix temp = new(m1.Rows, m2.Columns);
				
				for (int i = 0; i < temp.Rows; i++)
				{
					for (int j = 0; j < temp.Columns; j++)
					{
						temp.matrix[i][j] = 0;
						for (int z = 0; z < m2.Rows; z++)
						{
							temp.matrix[i][j] += m1.matrix[i][z] * m2.matrix[z][j];
						}
					}
				}
				return temp;
			}
			else
			{
                Console.WriteLine("Matrixes not compatible for multiplication.");
				return m1;
			}
		}

		public void Transpose()
		{
			int[][] temp_matrix = new int[Columns][];
			for (int i = 0; i < Columns; i++)
			{
				temp_matrix[i] = new int[Rows];
			}

			for (int i = 0; i < Rows; i++)
			{
				for (int j = 0;j < Columns; j++)
				{
					temp_matrix[j][i] = matrix[i][j];
				}
			}

			int temp = Columns;
			Columns = Rows;
			Rows = temp;

			matrix = new int[Rows][];
            for (int i = 0; i < Rows; i++)
            {
                matrix[i] = new int[Columns];
            }

            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
					matrix[i][j] = temp_matrix[i][j];
                }
            }
        }

        public override string ToString()
        {
            string temp = string.Empty;
			for (int i = 0; i < Rows; i++)
			{
				temp += "{ ";
				for (int j = 0; j < Columns; j++)
				{
					temp += $"{matrix[i][j]} ";
				}
				temp += "}\n";
			}
			return temp;
        }
	}
}
