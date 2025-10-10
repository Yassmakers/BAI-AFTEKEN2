using System;
using System.Collections.Generic;

// Doel van deze opdracht: werken met verzamelingen (sets) van ARGB-kleuren (uint).
// - We gebruiken HashSet<uint> zodat elke kleur maximaal 1x voorkomt.
// - We bepalen subsets op basis van kanaalwaarden (B>R & B>G, of R+G+B<192).
// - In deel (b) van de opdracht combineren we sets ZONDER loops: alleen set-operatoren bijvoorbeeld ExceptWith (A-B) en IntersectWith (A∩B).

namespace BAI
{
    public class SetFuncs
    {
        private static void ValidatePixelData(uint[] pixeldata)
        {
            if (pixeldata == null)
                throw new ArgumentNullException(nameof(pixeldata), "Pixeldata mag niet null zijn.");

            if (pixeldata.Length == 0)
                throw new ArgumentException("Pixeldata mag niet leeg zijn.", nameof(pixeldata));
        }

        // Maak een verzameling van ALLE unieke kleuren in het plaatje.
        // HashSet zorgt automatisch dat dubbele pixels niet dubbel worden opgeslagen (duplicates worden verwijderd).
        public static HashSet<uint> AlleKleuren(uint[] pixeldata)
        {
            ValidatePixelData(pixeldata);

            // Impliciet O(n): de HashSet-ctor loopt intern door de array en voegt toe.
            // We schrijven hier zelf geen loop.
            return new HashSet<uint>(pixeldata);
        }

        public static HashSet<uint> BlauwTinten(uint[] pixeldata)
        {
            ValidatePixelData(pixeldata);

            // Selecteer alle kleuren waar blauw (B) groter is dan rood (R) én groen (G).
            // Maak een set voor alle pixels die meer blauw bevatten.
            // dan rood én groen. Dit noemen we blauwtinten.
            HashSet<uint> result = new HashSet<uint>();

            foreach (uint pixel in pixeldata)
            {
                // Haal R, G, B (0 - 255) op via de bitwise uitleesfuncties.
                byte r = PixelFuncs.RoodWaarde(pixel);
                byte g = PixelFuncs.GroenWaarde(pixel);
                byte b = PixelFuncs.BlauwWaarde(pixel);

                // Voorwaarde: blauw moet groter zijn dan rood én groter dan groen.
                if (b > r && b > g)
                {
                    result.Add(pixel); // HashSet = kleur komt max 1x voor.
                }
            }

            return result;
        }

        // Selecteer alle "donkere" kleuren: totale helderheid laag -> R+G+B < 192.
        public static HashSet<uint> DonkereKleuren(uint[] pixeldata)
        {
            ValidatePixelData(pixeldata);

            // Maak een set voor alle "donkere" kleuren.
            // Een kleur is donker als rood + groen + blauw < 192.
            // Dit betekent dat de totale helderheid laag is.
            HashSet<uint> result = new HashSet<uint>();

            foreach (uint pixel in pixeldata)
            {
                int r = PixelFuncs.RoodWaarde(pixel);
                int g = PixelFuncs.GroenWaarde(pixel);
                int b = PixelFuncs.BlauwWaarde(pixel);

                // Hier: r+g+b past in int; als byte opgeteld kan het tot 765 gaan.
                if (r + g + b < 192)
                {
                    result.Add(pixel);
                }
            }

            return result;
        }

        // Doel hier: alle NIET-blauwtinten.
        // Definitie: AlleKleuren MIN BlauwTinten => set-verschil (A - B).
        // van de opdracht mogen we GEEN loop/LINQ gebruiken, alleen set-operatoren gebruiken
        public static HashSet<uint> NietBlauwTinten(uint[] pixeldata)
        {
            ValidatePixelData(pixeldata);

            // Start met alle unieke kleuren uit het plaatje.
            HashSet<uint> alle = AlleKleuren(pixeldata);
            
            // Bereken de deelverzameling met blauwtinten.
            // Maak een aparte set met de blauwtinten.
            HashSet<uint> blauw = BlauwTinten(pixeldata);

            // Verwijder alle blauwtinten uit de set 'alle'.
            // Wat overblijft zijn alle niet-blauwtinten.
            alle.ExceptWith(blauw); // alle = alle - blauw


            return alle;
        }

        // Doel: kleuren die zowel donker als een blauwtint zijn.
        // Definitie: DonkereKleuren ∩ BlauwTinten => set-doorsnede (A n B).
        public static HashSet<uint> DonkerBlauwTinten(uint[] pixeldata)
        {
            ValidatePixelData(pixeldata);

            // Haal de twee deelverzamelingen op met de logica uit deel a.
            // Haal eerst de set met blauwtinten op. (BlauwTinten(pixeldata): B > R && B > G)
            HashSet<uint> blauw = BlauwTinten(pixeldata);
            // Haal de set met donkere kleuren op. * DonkereKleuren(pixeldata): R+G+B < 192
            HashSet<uint> donker = DonkereKleuren(pixeldata);

            // Neem de doorsnede (∩) van beide sets bewaar alleen elementen die in beide sets zitten.
            // IntersectWith werkt IN-PLACE op de linkerset:
            //   blauw := blauw ∩ donker
            // Concreet: uit 'blauw' wordt alles verwijderd wat niet in 'donker' zit.
            // 'donker' blijft ongewijzigd.
            blauw.IntersectWith(donker);

            // Nu bevat 'blauw' exact alle kleuren die in beide sets voorkomen:
            // Resultaat: alle kleuren die zowel donker als blauwtint zijn.
            return blauw;
        }
    }
}
