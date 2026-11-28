using System;

namespace YMH219_FlappyBird
{
    public class GameState
    {
        public int Skor { get; private set; }
        public int BoruHizi { get; set; }
        public int YerCekimi { get; set; }
        public bool OyunBasladiMi { get; set; }
        public bool OyunBittiMi { get; set; }

        public GameState()
        {
            Sifirla();
        }

        public void Sifirla()
        {
            Skor = 0;
            BoruHizi = 6;
            YerCekimi = 6;
            OyunBasladiMi = false;
            OyunBittiMi = false;
        }

        public void SkorArtir()
        {
            Skor++;
            if (Skor % 7 == 0)
            {
                BoruHizi++;
            }
        }
    }
}