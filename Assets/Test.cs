using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    [SerializeField] private Text text;

    public void Start()
    {
        text.text = $"Start";
    }
}
