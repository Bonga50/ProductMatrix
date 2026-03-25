using System.Numerics;

namespace ProductMatrix
{
    internal class ProductMatrixSolution
    {

        public int[][] ConstructProductMatrix(int[][] grid)
        {
            int[] flattendGrid = grid.SelectMany(row => row).ToArray();
            int[] aggregets1 = new int[flattendGrid.Length];
            int[] aggregets2 = new int[flattendGrid.Length];
            int mod = 12345;
            int[][] res = new int[grid.Length][];
            for (int i = 0; i < grid.Length; i++)
            {
                res[i] = new int[grid[0].Length];
            }
            int t1 = 0;
            int t2 = 0;
            for (int i = 0; i < flattendGrid.Length; i++)
            {
                if (i == 0)
                {
                    aggregets1[i] = 1;
                    aggregets2[flattendGrid.Length - 1] = 1;
                    t1 = 1; t2 = 1;
                }
                else
                {
                    aggregets1[i] = (int)((long)t1 * flattendGrid[i - 1] % mod);
                    t1 = aggregets1[i];

                    aggregets2[flattendGrid.Length - 1 - i] = (int)((long)t2 * flattendGrid[flattendGrid.Length - i] % mod);
                    t2 = aggregets2[flattendGrid.Length - 1 - i];
                }
            }

            int delim = grid[0].Length;
            int count = 0;
            for (int i = 0; i < aggregets1.Length; i++)
            {
                if (i == 0)
                {
                    res[count][0] = (int)((long)aggregets1[i] * aggregets2[i] % mod);
                }
                else if (i % delim == 0)
                {
                    count++;
                    res[count][0] = (int)((long)aggregets1[i] * aggregets2[i] % mod);
                }
                else
                {
                    res[count][i % delim] = (int)((long)aggregets1[i] * aggregets2[i] % mod);
                }
            }
            return res;
        }

        public int[][] ConstructProductMatrixV3(int[][] grid)
        {

            BigInteger[][] aggregets1 = new BigInteger[grid.Length][];
            BigInteger[][] aggregets2 = new BigInteger[grid.Length][];
            int mod = 12345;
            int[][] res = new int[grid.Length][];
            // Initialize the aggregate arrays
            for (int i = 0; i < grid.Length; i++)
            {
                aggregets1[i] = new BigInteger[grid[i].Length];
                aggregets2[i] = new BigInteger[grid[i].Length];
                res[i] = new int[grid[i].Length];
            }

            BigInteger t1 = 0;
            BigInteger t2 = 0;
            for (int i = 0; i < grid.Length; i++)
            {

                for (int j = 0; j < grid[i].Length; j++)
                {
                    if (j == 0 && i == 0)
                    {
                        aggregets1[i][j] = 1;
                        aggregets2[grid.Length - 1][grid[i].Length - 1] = 1;
                        t1 = 1; t2 = 1;
                    }
                    else
                    {
                        if (j == 0)
                        {
                            aggregets1[i][j] = t1 * grid[i - 1][grid[i - 1].Length - 1];
                            t1 = aggregets1[i][j];

                            aggregets2[grid.Length - 1 - i][grid[i].Length - 1 - j] = t2 * grid[grid.Length - 1 - i + 1][0];
                            t2 = aggregets2[grid.Length - 1 - i][grid[i].Length - 1 - j];
                        }
                        else
                        {
                            aggregets1[i][j] = t1 * grid[i][j - 1];
                            t1 = aggregets1[i][j];

                            aggregets2[grid.Length - 1 - i][grid[i].Length - 1 - j] = t2 * grid[grid.Length - 1 - i][grid[i].Length - j];
                            t2 = aggregets2[grid.Length - 1 - i][grid[i].Length - 1 - j];
                        }




                    }
                }

            }

            for (int i = 0; i < grid.Length; i++)
            {

                for (int j = 0; j < grid[i].Length; j++)
                {
                    BigInteger ans = aggregets1[i][j] * aggregets2[i][j];
                    ans = ans % mod;
                    res[i][j] = (int)ans;
                }

            }



            return res;
        }


        public int[][] ConstructProductMatrixV2(int[][] grid)
        {
            BigInteger[] aggregets = new BigInteger[grid.Length];
            int mod = 12345;
            int[][] res = new int[grid.Length][];

            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    if (aggregets[i] > 0)
                    {
                        BigInteger x = aggregets[i] * grid[i][j];
                        aggregets[i] = x;
                    }
                    else
                    {
                        aggregets[i] = grid[i][j];
                    }

                }

            }

            BigInteger totalProduct = aggregets.Aggregate((accumulator, currentNumber) => accumulator * currentNumber);

            for (int i = 0; i < grid.Length; i++)
            {
                res[i] = new int[grid[i].Length];
                for (int j = 0; j < grid[i].Length; j++)
                {

                    res[i][j] = (int)((totalProduct / grid[i][j]) % mod);
                }
            }

            return res;
        }
    }
}
