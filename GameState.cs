namespace YMH219_FlappyBird
{
    public class GameState
    {
        public int YerCekimi { get; set; } = 5;
        public int BoruHizi { get; set; } = 6;
        public int Skor { get; set; } = 0;
        public int EnYuksekSkor { get; set; } = 0;
        public bool OyunBasladi { get; set; } = false;
        public bool OyunBitti { get; set; } = false;
        public bool Boru1PuanVerdi { get; set; } = false;
        public bool Boru2PuanVerdi { get; set; } = false;

        public void Sifirla()
        {
            Skor = 0;
            YerCekimi = 5;
            BoruHizi = 6;
            OyunBasladi = false;
            OyunBitti = false;
            Boru1PuanVerdi = false;
            Boru2PuanVerdi = false;
        }
    }
}