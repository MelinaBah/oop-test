int[,] sudoku = {
    {4,6,1,8,3,9,5,2,7},
    {3,8,9,2,7,5,1,4,6},
    {5,2,7,6,4,1,9,8,3},
    {2,5,8,1,6,7,3,9,4},
    {6,7,3,9,8,4,2,5,1},
    {9,1,4,5,2,3,6,7,8},
    {7,4,5,3,9,6,8,1,2},
    {8,9,6,4,1,2,7,3,5},
    {1,3,2,7,5,8,4,6,9}
};

for (int x=0 ; x<sudoku.GetLength(0) ; x++) {
    bool[] noSameValueX = new bool[9];
    bool[] noSameValueY = new bool[9];
    for (int y=0 ; y<sudoku.GetLength(0) ; y++) {
        if (sudoku[y,x] == 0) {
            Console.WriteLine("You're fucked at " + y + ", " + x + " missing value");
        } else {
            if (noSameValueX[sudoku[y,x]-1]) {
                Console.WriteLine("You're fucked at " + y + "," + x + ". " + sudoku[y,x] + " already present in row");
            } else {
                noSameValueX[sudoku[y,x]-1] = true; //for rækkerne
            }
        }

        if (sudoku[x,y] == 0) {
            Console.WriteLine("You're fucked at " + x + ", " + y + " missing value");
        } else {
            if (noSameValueY[sudoku[x,y]-1]) {
                Console.WriteLine("You're fucked at " + x + "," + y + ". " + sudoku[x,y] + " already present in column");
            } else {
                noSameValueY[sudoku[x,y]-1] = true; //for rækkerne
            }
        }
    }
    // for (int i=0 ; i<noSameValueX.Length ; i++) {
    //     if (!noSameValueX[i] || !noSameValueY[i]) {
    //     }
    // }
    //Console.WriteLine(string.Join(", ", noSameValueX));
    //Console.WriteLine(string.Join(", ", noSameValueY));
}

