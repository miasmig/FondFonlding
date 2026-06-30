using UnityEngine;

public class realtest : MonoBehaviour
{
    string namee = "Gin" ;
    float examScore = 5.3f;
    float projectScore = 20f;
    float finalScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        finalScore = (examScore + projectScore) / 2;
        Debug.Log("Name : "+namee);
        Debug.Log("Exam Score : "+ examScore);
        Debug.Log("Project Score :" +projectScore);
        Debug.Log("Final Score :" + finalScore);
        checkGrade(80);
        checkGrade(finalScore);
        checkGrade(50);
        checkGrade(70);

    }

    void checkGrade(float studentFinalScore)

    {
        if(studentFinalScore >= 80)
        {
            Debug.Log("Grade A");
        }
        else if(studentFinalScore >=70)
        {
            Debug.Log("Grade B");
        }
        else if(studentFinalScore >=60)
        {
            Debug.Log("grade C");
        }
        else if(studentFinalScore >=50)
        {
            Debug.Log("grade D");
        }
        else
        {
            Debug.Log("You're kicked outtttt");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
