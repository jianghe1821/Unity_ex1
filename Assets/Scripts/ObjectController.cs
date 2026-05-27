using UnityEngine;

public class ObjectController : MonoBehaviour
{
    public Transform obj1;
    public Transform obj2;
    public Transform obj3;
    public Transform obj4;

    void Update()
    {
        Debug.Log("Update running");
        float v = 0;

        if (Input.GetKey(KeyCode.UpArrow)) v = 1;
        if (Input.GetKey(KeyCode.DownArrow)) v = -1;

        Debug.Log("v = " + v);

        // ===== MOVE OBJECTS =====
        MoveObject(obj1, 1, 1, v);
        MoveObject(obj2, -1, 1, v);
        MoveObject(obj3, 1, -1, v);
        MoveObject(obj4, -1, -1, v);

        // ===== SCALE OBJECTS =====
        ScaleObject(obj1, v);
        ScaleObject(obj2, v);
        ScaleObject(obj3, v);
        ScaleObject(obj4, v);

        // ===== QUIT =====
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Application.Quit();
        }
    }

    void MoveObject(Transform obj, int dirX, int dirY, float v)
    {
        Vector3 pos = obj.position;

        pos.x += dirX * v * Time.deltaTime * 10f;
        pos.y += dirY * v * Time.deltaTime * 10f;

        // Clamp positions
        pos.x = Mathf.Clamp(pos.x, -50f, 50f);
        pos.y = Mathf.Clamp(pos.y, -50f, 50f);

        // Prevent crossing origin
        if (dirX > 0)
            pos.x = Mathf.Max(pos.x, 1f);
        else
            pos.x = Mathf.Min(pos.x, -1f);

        if (dirY > 0)
            pos.y = Mathf.Max(pos.y, 1f);
        else
            pos.y = Mathf.Min(pos.y, -1f);

        obj.position = pos;
    }

    void ScaleObject(Transform obj, float v)
    {
        float s = v * 0.1f;

        Vector3 sizeChange = new Vector3(s, s, s);

        obj.localScale += sizeChange;

        // Clamp scale
        float clamped = Mathf.Clamp(obj.localScale.x, 1f, 6f);

        obj.localScale = new Vector3(clamped, clamped, clamped);
    }
}