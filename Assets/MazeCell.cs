using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MazeCell : MonoBehaviour
{
    [SerializeField]
    private GameObject leftWall;

    [SerializeField]
    private GameObject rightWall;

    [SerializeField]
    private GameObject frontWall;

    [SerializeField]
    private GameObject backWall;

    [SerializeField]
    private GameObject unvisitedBlock;

    public bool IsVisited { get; private set; }

    public void Visit()
    {
        IsVisited = true;
        unvisitedBlock.SetActive(false);
    }

    public void ClearLeft()
    {
        leftWall.SetActive(false);
    }

    public void ClearRight()
    {
        rightWall.SetActive(false);
    }

    public void ClearFront()
    {
        frontWall.SetActive(false);
    }

    public void ClearBack()
    {
        backWall.SetActive(false);
    }
}
