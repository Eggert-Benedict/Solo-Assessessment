using UnityEngine;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
/* This code was learned from and adapted from the following linked video tutorial, this is the code used alongside the maze cell prefab to generate the maze.
 * The main adaptations that have been made involve changing how the maze is generated, implementing the random function and ensuring that the different functions in the prefabs gets called.
 * Both the pieces of code learned from the tutorial and my own code have explanations in the comments.
 the random generation of the maze, */
// Link to source: https://www.youtube.com/watch?v=_aeYq5BmDMg
{
    [SerializeField]
    private MazeCell mazeCellPrefab;

    //For this maze, the width and height are 20, making 400 prefabs generated.
    [SerializeField]
    private int mazeWidth;

    [SerializeField]
    private int mazeDepth;

    //An array of the MazeCellPrefab
    private MazeCell[,] mazeGrid;

    void Start()
    {
        //The maze grid is a 2D array storing 400 entries.
        mazeGrid = new MazeCell[mazeWidth, mazeDepth];
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int z = 0; z < mazeDepth; z++)
            {
                //This instatiates each copy of the maze cell prefab to create the maze itself
                mazeGrid[x, z] = Instantiate(mazeCellPrefab, new Vector3(x, 0, z), Quaternion.identity);
            }
        }
        //0,19
        //        for (int i = 0; i < 1; i += 4)
        //      {
        //An array of ints called randX and randY are set to 5 different random numbers between 0 and 19, these are used to choose 5 squares to have the collectable assigned to them (what the player needs to collect).
        int[] randX = new int[5];
        int[] randY = new int[5];
        for (int counter = 0; counter < 5; counter++)
        {
            randX[counter] = Random.Range(0, 19);
            randY[counter] = Random.Range(0, 19);
        }
            
            for (int NX = 0; NX < 20; NX ++)
            {
                for (int NY = 0; NY < 20; NY ++)
                {
                //This if statement ensures that, if a collectable is present in the prefab it is set to active and every other piece of random set dressing is set to false to avoid objects spawning ontop of each other.
                if ((NX == randX[0] && NY == randY[0]) || (NX == randX[1] && NY == randY[1]) || (NX == randX[2] && NY == randY[2]) || (NX == randX[3] && NY == randY[3]) || (NX == randX[4] && NY == randY[4]))
                    {
                    mazeGrid[NX, NY].randomCollectable();
                    mazeGrid[NX, NY].Chairs();
                    mazeGrid[NX, NY].Signs();
                    mazeGrid[NX, NY].Wire();
                    mazeGrid[NX, NY].Pillar();
                } else
                {
                    //The prefab is set to false if the statement returns false
                    mazeGrid[NX, NY].Collectable();
                }
                }
            }
 
         GenerateMaze(null, mazeGrid[0,0]);
    }

    private void GenerateMaze(MazeCell previousCell, MazeCell currentCell)
    {
        currentCell.Visit();
        //setDec (short for set Decider) is the variable that controls what random event happens to the prefab, if certain values are not hit, then objects in the prefab are set to false, essentially hiding them
        int setDec = Random.Range(0, 140);

        //For example, if setDec is not equal to 19, then the Chairs object is hidden.
        if (setDec != 19)
        {
            currentCell.Chairs();
        } 
        if (setDec > 5)
        {
            currentCell.RidFront();
        } else
        {
            currentCell.randomGraffiti();
        }
        if (setDec <= 5 || setDec >= 10) {
            currentCell.RidBack();
        } else
        {
            currentCell.randomGraffiti2();
        }
        if (setDec <= 15 || setDec >= 20)
        {
            currentCell.RidLeft();
        } else
        {
            currentCell.randomGraffiti3();
        }
        if (setDec <= 25 || setDec >= 30)
        {
            currentCell.RidRight();
        } else
        {
            currentCell.randomGraffiti4();
        }
        if (setDec != 40)
        {
            currentCell.Signs();
        }
        else
        {
            currentCell.SignRotate();
            //currentCell.Collectable();
        }

        if (setDec >= 80 || setDec <= 85)
        {
            currentCell.RidVents();
        }

        if (setDec != 10)
        {
            currentCell.SecondChair();
        } else
        {
            currentCell.SecondRotate();
        }

        if (setDec != 90)
        {
            currentCell.Wire();
        }
        else
        {
            currentCell.WireRotate();
        }

        if (setDec >= 60 || setDec <= 50)
        {
            currentCell.Pillar();
            
        } else
        {
            currentCell.ClearLight();
        }
        if (setDec > 70)
        {
            currentCell.ClearLight();
        }

        //This function ensures that the last cell and the current cell have a connection between them through two wallls, to ensure the "maze" is created.
        ClearWalls(previousCell, currentCell);

        MazeCell nextCell;

        do
        {
            //nextCell is set to a randomCell around the currentCell, and loops while nextCell is null, if it isnt null the GenerateMaze function is called again.
            nextCell = GetNextUnvistitedCell(currentCell);


            if (nextCell != null)
            {
                 GenerateMaze(currentCell, nextCell);
            }
        } while (nextCell != null);
    }

    private MazeCell GetNextUnvistitedCell(MazeCell currentCell)
    {
        var unvisitedCells = GetUnvisitsedCells(currentCell);
        return unvisitedCells.OrderBy(_=> Random.Range(1, 10)).FirstOrDefault();
    }

    //This will check what cells around the currentCell are "visited" (already instantiated) by the program and what ones are yet to be.
    private IEnumerable<MazeCell> GetUnvisitsedCells(MazeCell currentCell)
    {
        int x = (int)currentCell.transform.position.x;
        int z = (int)currentCell.transform.position.z;

        if (x + 1 < mazeWidth)
        {
            var cellToRight = mazeGrid[x + 1, z];
            if (cellToRight.IsVisited == false)
            {
                yield return cellToRight;
            }
        }

        if (x - 1 >= 0)
        {
            var cellToLeft = mazeGrid[x - 1, z];
            if (cellToLeft.IsVisited == false)
            {
                yield return cellToLeft;
            }
        }

        if (z + 1 < mazeDepth)
        {
            var cellToFront = mazeGrid[x, z + 1];
            if (cellToFront.IsVisited == false)
            {
                yield return cellToFront;
            }
        }

        if (z - 1 >= 0)
        {
            var cellToBack = mazeGrid[x, z - 1];
            if (cellToBack.IsVisited == false)
            {
                yield return cellToBack;
            }
        }
    }


    //The ClearWalls function is the largest function in the script, it is used to both disable any impossible objects but also destroy the wallls to create the maze itself
    private void ClearWalls(MazeCell previousCell, MazeCell currentCell)
    {
        if (previousCell == null)
        {
            return;
        }
       //The function will check where the previous cell is in refrence to the current cell, and will knock down the specified walls in response
        if (previousCell.transform.position.x < currentCell.transform.position.x)
            {
                //ClearRight and RidRight are seperate functions, ClearRight clears the wall while RidRight clears the potential graphitti that can spawn
                previousCell.ClearRight();
                previousCell.RidRight();
                currentCell.ClearLeft();
                currentCell.RidLeft();

            //To create the map desired, more random checks are done for each currentCell to determine what other walls are randomly removed.
            for (int x = 0; x < 2; x ++)
            {
                int choice = Random.Range(0, 8);
                //This uses a switch case for each possible integer.

                //Case 0 and 1 do nothing, and keep the cell at it is.
                switch (choice)
                {
                    case 0:
                        {
                            break;
                        }
                    case 1:
                        {
                            break;
                        }

                     //Case 2 checks if the Right wall leads to something and if it does, removes it.
                    case 2:
                        {
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            break;
                        }
                    //Case 3 does the same as 2 but for the front wall.
                    case 3:
                        {
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            break;
                        }
                    //Case 4 the same but with the back.
                    case 4:
                        {
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            break;
                        }
                    //Cases 5 and 6 will get rid of every wall and graffiti
                    case 5:
                    case 6:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            return;
                        }
                    //And finally cases 7 and 9 will do nothing but remove the light from the cell.
                    case 7:
                    case 8:
                        {
                         
                            currentCell.ClearLight();
                            break;
                        }
                }
            }
             
                return;
            }


             /*This repeats for every possibility of every side, the switch cases are slightly different depending on the position of the previous cell and the current cell, hence why they are duplicated*/
            if (previousCell.transform.position.x > currentCell.transform.position.x)
            {
                previousCell.ClearLeft();
                previousCell.RidLeft();
                currentCell.ClearRight();
                currentCell.RidRight();
            for (int x = 0; x < 2; x++)
            {
                int choice = Random.Range(0, 8);
                switch (choice)
                {
                    case 0:
                        {
                            break;
                        }
                    case 1:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                   
                            break;
                        }
                    case 2:
                        {
                            break;
                        }
                    case 3:
                        {
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            break;
                        }
                    case 4:
                        {
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            break;
                        }
                    case 5:
                    case 6:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            return;
                        }
                    case 7:
                    case 8:
                        {
                          
                            currentCell.ClearLight();
                            break;
                        }
                }
            }
                return;
            }

            if (previousCell.transform.position.z < currentCell.transform.position.z)
            {
                previousCell.ClearFront();
                previousCell.RidFront();
                currentCell.ClearBack();
                currentCell.RidBack();
            for (int x = 0; x < 2; x++)
            {
                int choice = Random.Range(0, 8);
                switch (choice)
                {
                    case 0:
                        {
                            break;
                        }
                    case 1:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            break;
                        }
                    case 2:
                        {
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            break;
                        }
                    case 3:
                        {
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            break;
                        }
                    case 4:
                        {
                            break;
                        }
                    case 5:
                    case 6:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            return;
                        }
                    case 7:
                    case 8:
                        
                        {
                            currentCell.ClearLight();
                            break;
                        }
                }
            }
                return;
            }

        if (previousCell.transform.position.z > currentCell.transform.position.z)
        {
            previousCell.ClearBack();
            previousCell.RidBack();
            currentCell.ClearFront();
            currentCell.RidFront();
            for (int x = 0; x < 2; x++)
            {
                int choice = Random.Range(0, 8);
                switch (choice)
                {
                    case 0:
                        {
                            break;
                        }
                    case 1:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            break;
                        }
                    case 2:
                        {
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            break;
                        }
                    case 3:
                        {

                            break;
                        }
                    case 4:
                        {
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                            break;
                        }
                    case 5:
                    case 6:
                        {
                            if (currentCell.transform.position.x != 0.0f)
                            {
                                currentCell.ClearLeft();
                                currentCell.RidLeft();
                            }
                            if (currentCell.transform.position.x != 19.0f)
                            {
                                currentCell.ClearRight();
                                currentCell.RidRight();

                            }
                            if (currentCell.transform.position.z != 19.0f)
                            {
                                currentCell.ClearFront();
                                currentCell.RidFront();
                            }
                            if (currentCell.transform.position.z != 0.0f)
                            {
                                currentCell.ClearBack();
                                currentCell.RidBack();
                            }
                           
                            return;
                        }
                    case 7:
                    case 8:
                        {
                            currentCell.ClearLight();
                            break;
                        }
                }
            }
        }
            return;
        
    }

}
