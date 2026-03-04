using UnityEngine;

public class NewEmptyCSharpScript : MonoBehaviour
{
    void Start()
    {
        Debug.Log("HelloWorld");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Нажата клавиша ПРОБЕЛ");
        }
    }
}