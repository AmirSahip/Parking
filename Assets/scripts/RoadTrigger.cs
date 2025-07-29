using UnityEngine;

public class RoadTrigger : MonoBehaviour
{
   public Vector3 FinalPos;
   void OnTriggerEnter(Collider car)
   {
      if(car.CompareTag("CAR"))
         car.GetComponent<CarController>().FinalPos = FinalPos;
   }
    
    
}
