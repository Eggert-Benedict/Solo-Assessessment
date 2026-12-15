using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//https://www.bing.com/videos/riverview/relatedvideo?q=procedural+generated+maze+3d+unity+for+scratch&&mid=DB9FAC1A5233433B8150DB9FAC1A5233433B8150&churl=https%3a%2f%2fwww.youtube.com%2fchannel%2fUC_t8wVOpvTIxQvmDiEgbniQ&FORM=VRDGAR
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

    [SerializeField]
    private GameObject lightBlock;

    [SerializeField]
    private GameObject chairs;

    [SerializeField]
    private GameObject signs;

    [SerializeField]
    private GameObject pillar;

    public bool IsVisited { get; private set; }



    public void Chairs()
    {
        chairs.SetActive(false);
    }

    public void Pillar()
    {
        pillar.SetActive(false);
    }

    public void Signs()
    {
        signs.SetActive(false);
    }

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

    public void ClearLight()
    {
        lightBlock.SetActive(false);
    }
}
