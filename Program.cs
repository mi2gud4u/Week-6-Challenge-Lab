namespace Week_6_Challenge_Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] array = 
            { 
                { 1, 2, 3 }, 
                { 4, 5, 6 }, 
                { 7, 8, 9 } 
            };
            Console.WriteLine("Original Array:");
            Print(array);

            Console.WriteLine("\nRotated Array:");
            TransposeArray(array);
            ReverseArray(array);
            Print(array);
            Console.WriteLine();
            int[,] array2 =
            {
                { 5,1,9,11 },
                { 2,4,8,10 },
                { 13,3,6,7 },
                { 15,14,12,16 }

            };
            Console.WriteLine("Original Array:");
            Print(array2);

            Console.WriteLine("\nRotated Array:");
            TransposeArray(array2);
            ReverseArray(array2);
            Print(array2);
        }

        static void TransposeArray(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
                for (int j = i + 1; j < array.GetLength(0); j++)  //looks at upper diagonal triangle
                {
                    int temp = array[i, j];    //stores original matrix position, to preserve the upper half
                    array[i, j] = array[j, i]; //transpose matrix and overwrite the upper diagonal positions
                    array[j, i] = temp;        //transpose upper into the lower half of matrix
                }

        }

        static void ReverseArray(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
                for (int j = 0; j < array.GetLength(0) / 2; j++)  //loops through half the column
                {
                    int temp = array[i, j];                                 //stores original matrix positions, to preserve the column half
                    array[i, j] = array[i, array.GetLength(0) - 1 - j];     //overwrite the left side with right side
                    array[i, array.GetLength(0) - 1 - j] = temp;            //overwrite the right side with left side
                }
        }

        static void Print(int[,] array)
        {
            for (int i = 0; i <  array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write(array[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
