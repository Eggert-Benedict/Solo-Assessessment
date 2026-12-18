using UnityEngine;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
//https://www.bing.com/videos/riverview/relatedvideo?q=procedural+generated+maze+3d+unity+for+scratch&&mid=DB9FAC1A5233433B8150DB9FAC1A5233433B8150&churl=https%3a%2f%2fwww.youtube.com%2fchannel%2fUC_t8wVOpvTIxQvmDiEgbniQ&FORM=VRDGAR
{
    [SerializeField]
    private MazeCell mazeCellPrefab;

    [SerializeField]
    private int mazeWidth;

    [SerializeField]
    private int mazeDepth;

    private MazeCell[,] mazeGrid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mazeGrid = new MazeCell[mazeWidth, mazeDepth];
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int z = 0; z < mazeDepth; z++)
            {
                mazeGrid[x, z] = Instantiate(mazeCellPrefab, new Vector3(x, 0, z), Quaternion.identity);
            }
        }
        //0,19
        //        for (int i = 0; i < 1; i += 4)
        //      {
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
                if ((NX == randX[0] && NY == randY[0]) || (NX == randX[1] && NY == randY[1]) || (NX == randX[2] && NY == randY[2]) || (NX == randX[3] && NY == randY[3]) || (NX == randX[4] && NY == randY[4]))
                    {
                    mazeGrid[NX, NY].randomCollectable();
                    mazeGrid[NX, NY].Chairs();
                    mazeGrid[NX, NY].Signs();
                    mazeGrid[NX, NY].Wire();
                    mazeGrid[NX, NY].Pillar();
                } else
                {
                    mazeGrid[NX, NY].Collectable();
                }
                }
            }
      //  }
         GenerateMaze(null, mazeGrid[0,0]);
    }

    private void GenerateMaze(MazeCell previousCell, MazeCell currentCell)
    {
        currentCell.Visit();
        int setDec = Random.Range(0, 140);
        if (setDec != 19)
        {
            currentCell.Chairs();
        } else
        {
            //currentCell.ChairRotate();
            //currentCell.Collectable();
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
        ClearWalls(previousCell, currentCell);

        MazeCell nextCell;

        do
        {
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



    private void ClearWalls(MazeCell previousCell, MazeCell currentCell)
    {
        if (previousCell == null)
        {
            return;
        }
       
        if (previousCell.transform.position.x < currentCell.transform.position.x)
            {
                previousCell.ClearRight();
                previousCell.RidRight();
                currentCell.ClearLeft();
                currentCell.RidLeft();
            for (int x = 0; x < 2; x ++)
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
