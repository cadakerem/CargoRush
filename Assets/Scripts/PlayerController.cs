using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float sideSpeed = 150f;
    public int health = 3;
    public TextMeshProUGUI healthText;

    // Zıplama
    public float jumpHeight = 12f;
    public float jumpSpeed = 15f;
    bool isJumping = false;
    bool goingUp = false;
    float startY;

    // Kalkan
    public GameObject dome;
    bool hasShield = false;

    void Update()
    {
        healthText.text = "Health = " + health;

        if (health <= 0)
        {
            Camera.main.transform.parent = null;
            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        float horizontal = 0f;

        if (Keyboard.current.aKey.isPressed && transform.position.x > -13f && !Keyboard.current.dKey.isPressed)
        {
            horizontal = -1f;
        }
        if (Keyboard.current.dKey.isPressed && transform.position.x < 13f && !Keyboard.current.aKey.isPressed)
        {
            horizontal = 1f;
        }

        float vertical = 0f;

        if (isJumping)
        {
            if (goingUp)
            {
                vertical = jumpSpeed;

                if (transform.position.y >= startY + jumpHeight)
                {
                    goingUp = false;
                }
            }
            else
            {
                vertical = -jumpSpeed;

                if (transform.position.y <= startY)
                {
                    isJumping = false;
                    vertical = 0f;
                    transform.position = new Vector3(transform.position.x, startY, transform.position.z);
                }
            }
        }

        Vector3 move = new Vector3(horizontal * sideSpeed, vertical, forwardSpeed) * Time.deltaTime;
        transform.Translate(move);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            if (!hasShield)
            {
                health--;
            }
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Health"))
        {
            if (health < 3)
            {
                health++;
                Destroy(other.gameObject);
            }
        }

        if (other.CompareTag("Jump") && !isJumping)
        {
            isJumping = true;
            goingUp = true;
            startY = transform.position.y;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Shield"))
        {
            hasShield = true;
            dome.SetActive(true);
            Destroy(other.gameObject);

            CancelInvoke("CloseShield");
            Invoke("CloseShield", 5f);
        }
    }

    void CloseShield()
    {
        hasShield = false;
        dome.SetActive(false);
    }
}
