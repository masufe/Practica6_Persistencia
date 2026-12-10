using System;

[Serializable]
public class DatosJugador
{
    public int nivel;
    public int experiencia;
    public int victorias;

    public DatosJugador()
    {
        nivel = 1;
        experiencia = 0;
        victorias = 0;
    }
}
