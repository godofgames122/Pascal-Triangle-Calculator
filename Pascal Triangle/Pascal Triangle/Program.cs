using System;

namespace Pascal_Triangle
{
    static class Program
    { 
        static void Main()
        {
            //Creating infinite loop in order to enter multiple values until user chooses to exit program.
            while (true) 
            {
                //Menu
                Console.Write("\nEnter a row number (n) for the numbers in the row: n=");
                //Input row number (n).
                int row;
                double roundedValue;
                String rowInput = Console.ReadLine();
                Int32.TryParse(rowInput, out row);

                try
                {
                    //Initializing array for the cells, ratios for cells to the previous cell, ratios for cells to the previous cell minus 1, values of ratios plus
                    //ratios minus 1, and for the line itself that the ratio begins on.
                    double[] half1CellsArray = new double[row + 1];
                    double[] half2CellsArray = new double[row + 1];
                    double[] diagRatiosArray = new double[row + 1];
                    double[] diagRatioArray = new double[row + 1];
                    double[] vertRatiosArray = new double[row + 1];
                    int[] ratioLineArray = new int[row];

                    //Getting all of the ratios of a cell to its previous cell starting at cell #4 and the ratio-1 in order to add to the ratio.
                    for (int diagRowRatio = 4; diagRowRatio <= row; diagRowRatio += 2)
                    {
                        diagRatiosArray[(diagRowRatio / 2) - 1] = (1f / (diagRowRatio / 2f)) + 1;
                        diagRatioArray[(diagRowRatio / 2) - 1] = (1f / (diagRowRatio / 2f));
                        ratioLineArray[(diagRowRatio / 2) - 1] = diagRowRatio;
                    }

                    //Adding all of the ratios minus 1 to the ratio once with each succeeding line after the ratio begins.
                    for (int vertRowRatio = 4; vertRowRatio <= row; vertRowRatio++)
                        vertRatiosArray[(vertRowRatio - 3)] = diagRatiosArray[(vertRowRatio - 3)] + (diagRatioArray[(vertRowRatio - 3)]) * (row - ratioLineArray[vertRowRatio - 3]);

                    //If the remainder of row/2 is 0 (even number of cells), then go here.
                    if (row % 2 == 0)
                    {
                        for (int irow = 0; irow <= (row / 2); irow++)
                        {
                            //Getting Cell #1, #2, final cell# and next to last final cell#.
                            if (row < 4 || irow < 2 || irow > (row - 2))
                            {
                                if (irow == 0)
                                    half1CellsArray[0] = 1;
                                if (irow == 1)
                                    half1CellsArray[1] = row;
                            }

                            //Gets first half of the cells in between #1, #2, final cell# and next to last final cell#.
                            if (row >= 4 && irow >= 2 && irow <= (row / 2))
                                half1CellsArray[irow] = half1CellsArray[irow - 1] * (vertRatiosArray[(irow - 1)]);

                            //Copies first half of cells to output second half of cells.
                            if (irow <= (row / 2) - 1)
                                half2CellsArray[irow] = half1CellsArray[irow];
                            roundedValue = Math.Round(half1CellsArray[irow], 0);
                            if (row != 0)
                                Console.Write(roundedValue + " | ");
                            if (row == 0)
                                Console.Write(roundedValue);
                        }

                        //Gets second half of the cells in between #1, #2, final cell# and next to last final cell#.
                        for (int rowi = (row / 2) - 1; rowi >= 0; rowi--)
                        {
                            roundedValue = Math.Round(half2CellsArray[rowi], 0);
                            if (rowi != 0)
                                Console.Write(roundedValue + " | ");

                            if (rowi == 0)
                                Console.Write(roundedValue);
                        }
                    }



                    //If the remainder of row/2 is not 0 (even number of cells), go here.
                    if (row % 2 != 0)
                    {
                        for (int irow = 0; irow <= (row / 2); irow++)
                        {
                            //Gets Cell #1, #2, final cell# and next to last final cell#.
                            if (row < 4 || irow < 2 || irow > (row - 2))
                            {
                                if (irow == 0)
                                    half1CellsArray[0] = 1;
                                if (irow == 1)
                                    half1CellsArray[1] = row;
                            }

                            //Gets first half of the cells in between #1, #2, final cell# and next to last final cell#.
                            if (row >= 4 && irow >= 2 && irow <= (row / 2))
                                half1CellsArray[irow] = half1CellsArray[irow - 1] * (vertRatiosArray[(irow - 1)]);

                            //Writes the numbers to the window. 
                            half2CellsArray[irow] = half1CellsArray[irow];
                            roundedValue = Math.Round(half1CellsArray[irow], 0);
                            if (row != 0)
                                Console.Write(roundedValue + " | ");
                            if (row == 0)
                                Console.Write(roundedValue);
                        }

                        //Gets second half of the cells in between #1, #2, final cell# and next to last final cell#.
                        for (int rowi = (row / 2); rowi >= 0; rowi--)
                        {
                            roundedValue = Math.Round(half2CellsArray[rowi], 0);
                            if (rowi != 0)
                                Console.Write(roundedValue + " | ");

                            if (rowi == 0)
                                Console.Write(roundedValue);
                        }
                    }
                    Console.WriteLine();
                }
                catch 
                {
                    Console.WriteLine("Overflow detected");
                }  
            }            
        }
    }
}