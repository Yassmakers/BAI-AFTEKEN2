namespace BAI
{
    public class PixelFuncs
    {
        // Retourneert de originele pixel ongewijzigd.
        public static uint FilterNiks(uint pixel)
        {
            return pixel;
        }

        public static uint FilterRood(uint pixel)
        {
            // Zet rood (bits 23–16) op 0, behoud alpha, groen en blauw .
            // Masker: 11111111 00000000 11111111 11111111 = 0xFF00FFFF.
            // => Alpha, groen en blauw blijven behouden, rood wordt 0.
            return pixel & 0xFF00FFFF;
        }

        public static uint FilterGroen(uint pixel)
        {
            // Verwijdert het groene kanaal (bits 15–8).
            // Masker: 11111111 11111111 00000000 11111111 = 0xFFFF00FF.
            return pixel & 0xFFFF00FF;
        }

        public static uint FilterBlauw(uint pixel)
        {
            // Verwijdert het blauwe kanaal (bits 7–0).
            // Masker: 11111111 11111111 11111111 00000000 = 0xFFFFFF00.
            return pixel & 0xFFFFFF00;
        }

        public static byte RoodWaarde(uint pixelvalue)
        {
            // Leest de waarde van het rode kanaal (bits 23–16).
            // Stap 1: Masker 0x00FF0000 haalt alleen de rode bits eruit.
            // Stap 2: >> 16 schuift die bits naar rechts tot ze in de onderste 8 bits staan.
            // Stap 3: cast naar byte om de 0–255 waarde te krijgen.
            return (byte)((pixelvalue & 0x00FF0000) >> 16);
        }

        // Leest de waarde van het groene kanaal (bits 15–8).
        // Masker 0x0000FF00 en daarna >> 8 om het kanaal naar de onderste bits te schuiven.
        public static byte GroenWaarde(uint pixelvalue)
        {
            return (byte)((pixelvalue & 0x0000FF00) >> 8);
        }

        // Leest de waarde van het blauwe kanaal (bits 7–0).
        // Masker 0x000000FF hier geen shift nodig, want blauw zit al onderaan.
        public static byte BlauwWaarde(uint pixelvalue)
        {
            return (byte)(pixelvalue & 0x000000FF);
        }

        // Toont een verborgen zwart-witbeeld dat in de rode bits is verstopt.
        // Bit 16 (de minst significante bit van rood) bepaalt de kleur:
        // - Bit16 = 1 → wit (0xFFFFFFFF)
        // - Bit16 = 0 → zwart (0xFF000000)
        // Hiermee maak je het verborgen plaatje zichtbaar.
        public static uint Steganografie(uint pixelvalue)
        {
            // Masker 0x00010000 => haalt alleen bit16 eruit.
            uint bit16 = pixelvalue & 0x00010000;

            if (bit16 != 0)
            {
                // Als bit16 != 0 dan is dit een '1' => maak pixel wit (0xFFFFFFFF).
                return 0xFFFFFFFF;
            }
            else
            {
                // Als bit16 == 0 dan is dit een '0' => maak pixel zwart (0xFF000000).
                return 0xFF000000;
            }
        }

        // ***** Voor de liefhebbers - deze hoef je NIET te maken om een voldoende te krijgen! ***** //
        public static uint Steganografie2(uint pixelvalue)
        {
            // In het originele plaatje zit nog een tweede plaatje verstopt, maar dan op
            // een *nog* ingewikkelder manier.
            // Laat zien dat je echt een expert bent, en decodeer hier het tweede plaatje.
            // (Hint: kijk naar de eerste 4 bytes van de gedecodeerde data.)

            // *** IMPLEMENTATION HERE *** //
            return 0;
        }
    }
}
