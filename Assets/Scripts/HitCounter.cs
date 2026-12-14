using UnityEngine;

public class HitCounter : MonoBehaviour
{
    public int Shots { get; private set; }
    public int Hits { get; private set; }

    public void RegisterShot() => Shots++;
    public void RegisterHit() => Hits++;

    private void OnGUI()
    {
        GUI.Label(new Rect(15, 15, 260, 30), $"Выстрелы: {Shots}");
        GUI.Label(new Rect(15, 40, 260, 30), $"Попадания: {Hits}");
        GUI.Label(new Rect(15, 65, 260, 30),
            $"Точность: {(Shots > 0 ? 100f * Hits / Shots : 0f):F1}%");
    }
}
