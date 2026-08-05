using UnityEngine;
public class PlayerRenderer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    public void FlipPlayer(float input)
    {
        if (input < 0f)
            sprite.flipX = true;
        if (input > 0f)
            sprite.flipX = false;
    }
}