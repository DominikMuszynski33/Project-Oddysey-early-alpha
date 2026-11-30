using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private float prendkosc;
    private float AktPozycjaX;

    private Vector3 velocity = Vector3.zero;
    [SerializeField] private Transform Square;
    [SerializeField] private float dystansDoPrzodu;
    [SerializeField] private float prendkoscKamery;
    private float patrzDoProdu;

    private void Update()
    {
        
        transform.position = Vector3.SmoothDamp(transform.position, new Vector3(Square.position.x, transform.position.y, transform.position.z), 
        ref velocity, prendkosc);

        
        patrzDoProdu = Mathf.Lerp(patrzDoProdu, dystansDoPrzodu * Square.localScale.x, Time.deltaTime * prendkoscKamery);
    }

    public void dopomieszczenia(Transform _plansza)
    {
        AktPozycjaX = _plansza.position.x;
    }
}