using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 5, 10);

    // Start is called before the first frame update
    void Start()
    {

    }
      //  O LateUpdate() é chamado depois que todos os Update() dos outros objetos foram executados, garantindo que a câmera siga a posição final e estável do carro naquele frame.
    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}


