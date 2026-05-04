using UnityEngine;

public class Settings_Background : MonoBehaviour
{
    [System.Serializable]
    public class BackgroundLayer
    {
        [SerializeField] Material material;
        [SerializeField] float speed;
        float offset;

        public void UpdateOffset()
        {
            offset += speed * Time.deltaTime;

            if (material != null)
                material.mainTextureOffset = new Vector2(offset, 0);
        }

        public void ResetOffset()
        {
            if (material != null)
                material.mainTextureOffset = Vector2.zero;
        }
    }
    
    [SerializeField] BackgroundLayer galaxy;
    [SerializeField] BackgroundLayer stars;

    void Update()
    {
        galaxy.UpdateOffset();
        stars.UpdateOffset();   
    }
    private void OnDisable()
    {
        galaxy.ResetOffset();
        stars.ResetOffset();
    }
}