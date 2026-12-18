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
    private GameObject secondChair;

    [SerializeField]
    private GameObject signs;

    [SerializeField]
    private GameObject pillar;

    [SerializeField]
    private GameObject collectable;

    [SerializeField]
    private GameObject wire;

    [SerializeField]
    private GameObject frontGraffiti;

    [SerializeField]
    private GameObject graffiti;

    [SerializeField]
    private GameObject graffiti2;

    [SerializeField]
    private GameObject graffiti3;

    [SerializeField]
    private GameObject graffiti4;

    [SerializeField]
    private GameObject graffiti5;

    [SerializeField]
    private GameObject graffiti6;
    //BACKBACKBACKBACKBACK
    [SerializeField]
    private GameObject backGraffiti;

    [SerializeField]
    private GameObject graffiti7;

    [SerializeField]
    private GameObject graffiti8;

    [SerializeField]
    private GameObject graffiti9;

    [SerializeField]
    private GameObject graffiti10;

    [SerializeField]
    private GameObject graffiti11;

    [SerializeField]
    private GameObject graffiti12;


    //LEFTLEFTLEFTLEFTLEFT
    [SerializeField]
    private GameObject leftGraffiti;

    [SerializeField]
    private GameObject graffiti13;

    [SerializeField]
    private GameObject graffiti14;

    [SerializeField]
    private GameObject graffiti15;

    [SerializeField]
    private GameObject graffiti16;

    [SerializeField]
    private GameObject graffiti17;

    [SerializeField]
    private GameObject graffiti18;


    //RIGHTRIGHTRIGHTRIGHTRIGHT
    [SerializeField]
    private GameObject rightGraffiti;

    [SerializeField]
    private GameObject graffiti19;

    [SerializeField]
    private GameObject graffiti20;

    [SerializeField]
    private GameObject graffiti21;

    [SerializeField]
    private GameObject graffiti22;

    [SerializeField]
    private GameObject graffiti23;

    [SerializeField]
    private GameObject graffiti24;

    [SerializeField]
    private GameObject collectable1;

    [SerializeField]
    private GameObject collectable2;

    [SerializeField]
    private GameObject collectable3;

    [SerializeField]
    private GameObject collectable4;

    //----------------------
    [SerializeField]
    private GameObject airDuctsFront;

    [SerializeField]
    private GameObject airDuctsBack;

    [SerializeField]
    private GameObject airDuctsLeft;

    [SerializeField]
    private GameObject airDuctsRight;

    public bool IsVisited { get; private set; }

    public void RidVents()
    {
        airDuctsFront.SetActive(false);
        airDuctsBack.SetActive(false);
        airDuctsLeft.SetActive(false);
        airDuctsRight.SetActive(false);

    }
    public void RidFront()
    {
        frontGraffiti.SetActive(false);
        airDuctsFront.SetActive(false);
    }

    public void RidBack()
    {
        backGraffiti.SetActive(false);
        airDuctsBack.SetActive(false);
    }

    public void RidLeft()
    {
        leftGraffiti.SetActive(false);
        airDuctsLeft.SetActive(false);

    }

    public void RidRight()
    {
        rightGraffiti.SetActive(false);
        airDuctsRight.SetActive(false);

    }

    public void randomCollectable()
    {
        int randomGaf = Random.Range(0, 3);
        if (randomGaf != 0)
        {
            collectable1.SetActive(false);
           
        }
        if (randomGaf != 1)
        {
            collectable2.SetActive(false);
        }
        if (randomGaf != 2)
        {
            collectable3.SetActive(false);
        }
        if (randomGaf != 3)
        {
            collectable4.SetActive(false);
        }
    }

    public void randomGraffiti()
    {
        int randomGaf = Random.Range(0, 5);
        if (randomGaf != 0)
        {
            graffiti.SetActive(false);
        }
        if (randomGaf != 1)
        {
            graffiti2.SetActive(false);
        }
        if (randomGaf != 2)
        {
            graffiti3.SetActive(false);
        }
        if (randomGaf != 3)
        {
            graffiti4.SetActive(false);
        }
        if (randomGaf != 4)
        {
            graffiti5.SetActive(false);
        }
        if (randomGaf != 5)
        {
            graffiti6.SetActive(false);
        }
    }

    public void randomGraffiti2()
    {
        int randomGaf = Random.Range(0, 5);
        if (randomGaf != 0)
        {
            graffiti7.SetActive(false);
        }
        if (randomGaf != 1)
        {
            graffiti8.SetActive(false);
        }
        if (randomGaf != 2)
        {
            graffiti9.SetActive(false);
        }
        if (randomGaf != 3)
        {
            graffiti10.SetActive(false);
        }
        if (randomGaf != 4)
        {
            graffiti11.SetActive(false);
        }
        if (randomGaf != 5)
        {
            graffiti12.SetActive(false);
        }
    }

    public void randomGraffiti3()
    {
        int randomGaf = Random.Range(0, 5);
        if (randomGaf != 0)
        {
            graffiti13.SetActive(false);
        }
        if (randomGaf != 1)
        {
            graffiti14.SetActive(false);
        }
        if (randomGaf != 2)
        {
            graffiti15.SetActive(false);
        }
        if (randomGaf != 3)
        {
            graffiti16.SetActive(false);
        }
        if (randomGaf != 4)
        {
            graffiti17.SetActive(false);
        }
        if (randomGaf != 5)
        {
            graffiti18.SetActive(false);
        }
    }

    public void randomGraffiti4()
    {
        int randomGaf = Random.Range(0, 5);
        if (randomGaf != 0)
        {
            graffiti19.SetActive(false);
        }
        if (randomGaf != 1)
        {
            graffiti20.SetActive(false);
        }
        if (randomGaf != 2)
        {
            graffiti21.SetActive(false);
        }
        if (randomGaf != 3)
        {
            graffiti22.SetActive(false);
        }
        if (randomGaf != 4)
        {
            graffiti23.SetActive(false);
        }
        if (randomGaf != 5)
        {
            graffiti24.SetActive(false);
        }
    }


    public void Collectable()
    {
        collectable.SetActive(false);
    }

    public void Chairs()
    {
        chairs.SetActive(false);
    }

    public void ChairRotate()
    {
        float randomPos = Random.Range(-180, 180);
        Quaternion newPos = Quaternion.Euler(0.0f, randomPos, 0.0f);
        chairs.transform.rotation = newPos;
        
    }

    public void SecondChair()
    {
        secondChair.SetActive(false);
    }

    public void SecondRotate()
    {
        float randomPos = Random.Range(-180, 180);
        Quaternion newPos = Quaternion.Euler(0.0f, randomPos, 0.0f);
        secondChair.transform.rotation = newPos;
    }

    public void Wire()
    {
        wire.SetActive(false);
    }

    public void WireRotate()
    {
        float randomPos = Random.Range(-180, 180);
        Quaternion newPos = Quaternion.Euler(0.0f, randomPos, 0.0f);
        wire.transform.rotation = newPos;
    }

    public void Pillar()
    {
        pillar.SetActive(false);
    }

    public void Signs()
    {
        signs.SetActive(false);
    }

    public void SignRotate()
    {
        float randomPos = Random.Range(-180, 180);
        Quaternion newPos = Quaternion.Euler(0.0f, randomPos, 0.0f);
        signs.transform.rotation = newPos;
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
