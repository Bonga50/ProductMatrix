using ProductMatrix;

Console.WriteLine("Hello, World!");
ProductMatrixSolution solution = new ProductMatrixSolution();
solution.ConstructProductMatrix(new int[][] { new int[] { 1, 2 }, new int[] { 3, 4 } });

solution.ConstructProductMatrix(new int[][] { 
    new int[] { 12345 },
    new int[] { 2 },
    new int[] { 1 },
});

//solution.ConstructProductMatrix(new int[][] {
//    new int[] { 3,7,8,8,2,4,3,7,4,5,2,3,1,8,2,1,5,1,2}, 
//    new int[] { 5, 1, 4, 1, 2, 2, 5, 3, 6, 7, 6, 4, 3, 8, 7, 6, 4, 3, 4 },
//    new int[] { 7,6,2,3,1,4,6,3,4,6,1,3,8,7,5,3,8,5,7 },
//    new int[] { 6,2,8,5,8,5,2,8,2,2,7,4,7,3,3,4,1,7,1 },
//});