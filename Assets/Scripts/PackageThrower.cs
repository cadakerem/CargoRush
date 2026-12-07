using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PackageThrower : MonoBehaviour
{
    public GameObject packagePrefab;
    public float throwForce = 15f;
    public int packageCount = 5;
    public float upForce = 20.0f;
    public TextMeshProUGUI packageText;

    void Start()
    {
       
    }

    void Update()
    {
        packageText.text = "Package: " + packageCount;

        if (packageCount <= 0)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Throw(-2f);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Throw(2f);
        }
    }

    void Throw(float dir)
    {
        packageCount--;
        

        Vector3 spawnPos = transform.position + new Vector3(dir, 0, 0);
        GameObject box = Instantiate(packagePrefab, spawnPos, Quaternion.identity);

        Rigidbody rb = box.GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(dir * throwForce, upForce, 0), ForceMode.Impulse);
        rb.AddTorque(new Vector3(Random.Range(-10f, 10f), Random.Range(-10f, 10f), Random.Range(-10f, 10f)), ForceMode.Impulse);
        Destroy(box, 3f);

        
        Invoke("CheckGameOver", 3.5f);
        
    }

    public void AddPackage()
    {
        packageCount += 1;
    }

    void CheckGameOver()
    {
        if (packageCount <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}