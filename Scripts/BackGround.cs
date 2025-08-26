using UnityEngine;

public class BackGround : MonoBehaviour
{
    [Header("Tham chiếu nền")]
    [SerializeField] private Transform mainCam;  // Camera chính
    [SerializeField] private Transform[] backGrounds;
    [SerializeField] private float width; // Chiều dài một tấm nền
    private void Start()
    {
        
        width = GetComponentInChildren<SpriteRenderer>().bounds.size.x;
    }
    private void Update()
    {
        foreach (Transform t in backGrounds)
        {
            if(mainCam.position.x - t.position.x >= width)
            {
                t.position += new Vector3(width * backGrounds.Length, mainCam.position.y, 0);
            }
            if(mainCam.position.x - t.position.x < width)
            {
                t.position -= new Vector3(width*backGrounds.Length, mainCam.position.y, 0);
            }
        }

    }

    //private void UpdateBgPosition(Vector3 direction)
    //{
    //    // Dịch sideFG về trước hoặc sau midBG
    //    sideFG.position = midBG.position + direction * length;

    //    // Hoán đổi vai trò giữa midBG và sideFG
    //    Transform temp = midBG;
    //    midBG = sideFG;
    //    sideFG = temp;
    //}
}
