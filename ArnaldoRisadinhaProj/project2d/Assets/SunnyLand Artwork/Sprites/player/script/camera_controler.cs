using UnityEngine;

public class camera_controler : MonoBehaviour
{

    public float offsetX = 3f;
    public float smooth = 0.1f;

    //limites da camera
    public float limitedUp = 2;
    public float limitedDown = 0f;
    public float limitedLeft = 0;
    public float limitedRight = 100f;

    //Posição do jogador
    private Transform player;
    private float playerX;
    private float playerY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<player_comtroller>().transform;
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            playerX = Mathf.Clamp(player.position.x, limitedLeft, limitedRight);
            playerX = Mathf.Clamp(player.position.y, limitedDown, limitedUp);

            // faz interação das posições para movimentar a camera
            transform.position = Vector3.Lerp(transform.position, new Vector3(playerX, playerY, transform.position.z), smooth);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
