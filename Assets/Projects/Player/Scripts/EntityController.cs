using UnityEngine;
namespace Projects.Player.Scripts
{
    public class EntityController : MonoBehaviour
    {
        public Rigidbody Rb;
        public Animator Anim;

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody>();
            Anim = GetComponent<Animator>();
        }
    }
}

