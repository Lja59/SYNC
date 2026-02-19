using UnityEngine;

namespace LevelSystem
{
    /// <summary>
    /// Base class for every object that can be placed in a level.
    /// Subclasses must implement data import/export so the level editor
    /// and runtime loader can treat them uniformly.
    /// </summary>
    public abstract class LevelObject : MonoBehaviour
    {
        [Header("Level Object")]
        [SerializeField] protected Vector2Int gridPosition;

        /// <summary>
        /// Grid position of this object.
        /// Setting this property also moves the transform to the matching world position.
        /// </summary>
        public Vector2Int GridPosition
        {
            get => gridPosition;
            set
            {
                gridPosition = value;
                transform.position = new Vector3(value.x, value.y, 0f);
            }
        }

        /// <summary>Initialises the object from serialised <paramref name="data"/>.</summary>
        public abstract void Initialize(object data);

        /// <summary>Exports the current state of this object as serialisable data.</summary>
        public abstract object ExportData();

        /// <summary>Called immediately after this object is placed into the level.</summary>
        public virtual void OnPlaced() { }

        /// <summary>Called immediately before this object is removed from the level.</summary>
        public virtual void OnRemoved() { }

#if UNITY_EDITOR
        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.9f);
        }
#endif
    }
}