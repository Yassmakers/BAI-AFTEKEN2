namespace BAI
{
    public class PixelFuncs
    {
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
            // Zet groen (bits 15–8) op 0.
            return pixel & 0xFFFF00FF;
        }

        public static uint FilterBlauw(uint pixel)
        {
            // Zet blauw (bits 7–0) op 0.
            return pixel & 0xFFFFFF00;
        }

        public static byte RoodWaarde(uint pixelvalue)
        {
            // Haal rood (bits 23–16) eruit en schuif naar rechts.
            // Masker 0x00FF0000 => haalt alleen rood over.
            // Shift 16 bits naar rechts => zodat rood in de laagste 8 bits staat.
            // Cast naar byte => rood past altijd in 0–255.
            return (byte)((pixelvalue & 0x00FF0000) >> 16);
        }

        public static byte GroenWaarde(uint pixelvalue)
        {
            return (byte)((pixelvalue & 0x0000FF00) >> 8);
        }

        public static byte BlauwWaarde(uint pixelvalue)
        {
            return (byte)((pixelvalue & 0x000000FF) >> 0);
        }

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
