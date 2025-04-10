using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public int zvoleno = -1;
    public int seminka = 0;
    public int voda = 1;
    public int tvor = 2;
    public int guma = 3;
    public int zeme = 4;
    public int clovek = 5;

    public void Klik(int c){
        zvoleno = c;
    }
}
