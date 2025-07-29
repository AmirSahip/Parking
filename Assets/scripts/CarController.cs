using System;
using UnityEngine;
using UnityEngine.UI;

public class CarController : MonoBehaviour
{
    
    private Rigidbody _rb;
    public bool isClicked;
    public float speed = 5f;
    public float Fspeed = 750f;
    public float mc = 90f;
    [NonSerialized] public Vector3 FinalPos;
    private float mouseX, mouseY;

    private enum Direction
    {
        Right, 
        Left, 
        Up,
        Down, 
        None
    }

    public enum Axis
    {
        Vertical, 
        Horizontal
    }
    
    public Axis AxisC;
    
    private Direction CarDirectionX = Direction.None;
    private Direction CarDirectionY = Direction.None;
    
    public Text CountMoves, CountMoney;
    public GameObject StartGame;

    private static int CountCars = 0;

    private AudioSource _audio;
    public AudioClip AudioStart, AudioCrash;
    void Awake()
    {
        CountCars++;
        _rb = GetComponent<Rigidbody>();
        _audio = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        if (!Start.isGameStarted) return;
        
        mouseX  = Input.mousePosition.x;
        mouseY = Input.mousePosition.y;
    }

    void OnMouseUp()
    {
        if (!Start.isGameStarted) return;
        
        if (Input.mousePosition.x - mouseX > 0)
        {
            CarDirectionX = Direction.Right;
        }
        else
        {
            CarDirectionX = Direction.Left;
        }

        if (Input.mousePosition.y - mouseY > 0)
        {
            CarDirectionY = Direction.Up;
        }
        else
        {
            CarDirectionY = Direction.Down;
        }
        isClicked = true;

        CountMoves.text = Convert.ToString(Convert.ToInt32(CountMoves.text) - 1);
        
        _audio.Stop();
        _audio.clip = AudioStart;
        _audio.Play();
        

    }

    void Update()
    {
        if (CountMoves.text == "0" && CountCars > 0 && !isClicked)
        {
            StartGame.GetComponent<Start>().GameOff();
        }
        if (FinalPos.x != 0)
        {
            transform.position = Vector3.MoveTowards(transform.position, FinalPos, Fspeed * Time.deltaTime);
            Vector3 direction = FinalPos - transform.position;
            direction.y = 0;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), mc * Time.deltaTime);
        }

        if (transform.position == FinalPos)
        {
			PlayerPrefs.SetInt("CarCoins", PlayerPrefs.GetInt("CarCoins") + 1);
            CountMoney.text = Convert.ToString(Convert.ToInt32(CountMoney.text) + 1);

            CountCars--;

            if (CountCars == 0)
            {
                StartGame.GetComponent<Start>().GameWin();
            }
            
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (isClicked && FinalPos.x == 0)
        {
            Vector3 dir = AxisC == Axis.Horizontal ? Vector3.forward : Vector3.left;
            
            speed = Mathf.Abs(speed);
            if (CarDirectionX == Direction.Right)
            {
                speed *= 1;
            }
            else if (CarDirectionX == Direction.Left && AxisC == Axis.Horizontal)
            {
                speed *= -1;
            } else if (CarDirectionY == Direction.Down && AxisC == Axis.Vertical)
            {
                speed *= -1;
            }
            
            _rb.MovePosition(transform.position + transform.forward * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("CAR") || collision.CompareTag("Barrier"))
        {

            if (_audio.clip != AudioCrash && _audio.isPlaying)
            {
                _audio.Stop();
                _audio.clip = AudioCrash;
                _audio.Play();
            }

            if (AxisC == Axis.Horizontal && isClicked)
            {
                float add = CarDirectionX == Direction.Left ? -0.5f : 0.5f;
                transform.position = new Vector3(transform.position.x  + add, 0, transform.position.z);
                
            }
            else if (AxisC == Axis.Vertical && isClicked)
            {
                float add = CarDirectionY == Direction.Down ? -0.5f : 0.5f;
                transform.position = new Vector3(transform.position.x, 0, transform.position.z  + add);
                
            }
            isClicked = false;
        }
    }
    
}
