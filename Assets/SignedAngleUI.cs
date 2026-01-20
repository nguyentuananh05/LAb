using UnityEngine;
using TMPro;

public class SignedAngleUI : MonoBehaviour
{
    public SignedAngleRotate rotateScript;
    public TextMeshProUGUI angleText;

    void Update()
    {
        Vector2 dir = rotateScript.target.position - rotateScript.transform.position;
        float angle = Vector2.SignedAngle(Vector2.up, dir);
        angleText.text = "Angle: " + angle.ToString("F1");
    }
}
