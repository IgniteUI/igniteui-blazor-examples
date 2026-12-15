using System;
using System.Collections.Generic;

namespace Infragistics.Samples
{
    public class JazzSong
    {
        public int ID { get; set; }
        /// <summary>The track number on the album.</summary>
        public int Number { get; set; }
        public string Title { get; set; }
        public string Composer { get; set; }
        public string Type { get; set; }
        /// <summary>In seconds.</summary>
        public int Duration { get; set; }
        public DateTime Recorded { get; set; }
        /// <summary>Plays as a percent of the most played song of the album, 0 to 100.</summary>
        public int Popularity { get; set; }
        public int Plays { get; set; }
        public double Rating { get; set; }
        public int Likes { get; set; }
    }

    public class JazzAlbum
    {
        public int ID { get; set; }
        public string Album { get; set; }
        public string Label { get; set; }
        /// <summary>The cover image, or null when there is none.</summary>
        public string Cover { get; set; }
        public DateTime Released { get; set; }
        public string Award { get; set; }
        /// <summary>In minutes.</summary>
        public int Duration { get; set; }
        public int Tracks { get; set; }
        public double Rating { get; set; }
        /// <summary>The formats it is sold in, for example "LP, CD, Digital".</summary>
        public string Format { get; set; }
        /// <summary>The lowest price, in euros.</summary>
        public double Price { get; set; }
        public int Sold { get; set; }
        public bool Favorite { get; set; }
        public List<JazzSong> Songs { get; set; }
    }

    public class JazzArtist
    {
        public int ID { get; set; }
        public string Artist { get; set; }
        public string Instrument { get; set; }
        /// <summary>The photo, or null when there is none.</summary>
        public string Photo { get; set; }
        public string Style { get; set; }
        public string Origin { get; set; }
        public int Debut { get; set; }
        public string Status { get; set; }
        public DateTime? TourStart { get; set; }
        public DateTime? TourEnd { get; set; }
        public int AlbumCount { get; set; }
        public int GrammyWins { get; set; }
        public int GrammyNominations { get; set; }
        public int MonthlyListeners { get; set; }
        /// <summary>The change of the monthly listeners, in percent.</summary>
        public double ListenersChange { get; set; }
        public double Rating { get; set; }
        public bool Favorite { get; set; }
        public List<JazzAlbum> Albums { get; set; }
    }

    public class JazzCatalogueData : List<JazzArtist>
    {
        public JazzCatalogueData()
        {
            Add(new JazzArtist()
            {
                ID = 1,
                Artist = "Lena Marlowe",
                Instrument = "Vocals",
                Photo = JazzCatalogueImages.LenaMarlowe,
                Style = "Vocal Jazz",
                Origin = "New Orleans, USA",
                Debut = 2009,
                Status = "On Tour",
                TourStart = new DateTime(2026, 11, 5),
                TourEnd = new DateTime(2026, 12, 19),
                AlbumCount = 1,
                GrammyWins = 3,
                GrammyNominations = 8,
                MonthlyListeners = 2410000,
                ListenersChange = 6.3,
                Rating = 4.5,
                Favorite = true,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 1,
                        Album = "Moonlight on Delancey",
                        Label = "Nightjar Records",
                        Cover = JazzCatalogueImages.MoonlightOnDelancey,
                        Released = new DateTime(2025, 2, 14),
                        Award = "Grammy winner",
                        Duration = 26,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 96500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 1, Number = 1, Title = "Lilac Skyline", Composer = "Lena Marlowe", Type = "Vocal", Duration = 348, Recorded = new DateTime(2024, 9, 16), Popularity = 92, Plays = 9214570, Rating = 5, Likes = 27600 },
                            new JazzSong() { ID = 2, Number = 2, Title = "Fire Escape Lullaby", Composer = "L. Marlowe, J. Abbott", Type = "Vocal", Duration = 276, Recorded = new DateTime(2024, 9, 16), Popularity = 75, Plays = 7468902, Rating = 4.5, Likes = 20900 },
                            new JazzSong() { ID = 3, Number = 3, Title = "Half Past Blue", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 232, Recorded = new DateTime(2024, 9, 17), Popularity = 50, Plays = 5126347, Rating = 4, Likes = 12800 },
                            new JazzSong() { ID = 4, Number = 4, Title = "Last Streetcar Home", Composer = "L. Marlowe, J. Abbott", Type = "Vocal", Duration = 374, Recorded = new DateTime(2024, 9, 17), Popularity = 66, Plays = 6037815, Rating = 4.5, Likes = 16300 },
                            new JazzSong() { ID = 5, Number = 5, Title = "Paper Lantern Waltz", Composer = "Lena Marlowe", Type = "Vocal", Duration = 330, Recorded = new DateTime(2024, 9, 18), Popularity = 33, Plays = 3104286, Rating = 4.5, Likes = 7400 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 2,
                Artist = "Amara Okafor",
                Instrument = "Tenor saxophone",
                Photo = JazzCatalogueImages.AmaraOkafor,
                Style = "Afro Jazz",
                Origin = "Lagos, Nigeria",
                Debut = 2016,
                Status = "In Studio",
                TourStart = new DateTime(2027, 3, 12),
                TourEnd = new DateTime(2027, 4, 24),
                AlbumCount = 3,
                GrammyWins = 1,
                GrammyNominations = 4,
                MonthlyListeners = 1870000,
                ListenersChange = 9.8,
                Rating = 5,
                Favorite = true,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 2,
                        Album = "Harbor Lights at Dawn",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.CirclesAtBlueHour,
                        Released = new DateTime(2024, 3, 8),
                        Award = "Nominated",
                        Duration = 41,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 18400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 6, Number = 1, Title = "Hollow Serenade", Composer = "Amara Okafor", Type = "Instrumental", Duration = 493, Recorded = new DateTime(2023, 7, 12), Popularity = 100, Plays = 1987363, Rating = 3, Likes = 5900 },
                            new JazzSong() { ID = 7, Number = 2, Title = "Sleepless Rain", Composer = "Amara Okafor", Type = "Instrumental", Duration = 613, Recorded = new DateTime(2023, 7, 12), Popularity = 35, Plays = 695861, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 8, Number = 3, Title = "Second Ferry", Composer = "Amara Okafor", Type = "Instrumental", Duration = 753, Recorded = new DateTime(2023, 7, 13), Popularity = 60, Plays = 1198005, Rating = 3.5, Likes = 2900 },
                            new JazzSong() { ID = 9, Number = 4, Title = "Rain at Sundown", Composer = "Amara Okafor", Type = "Instrumental", Duration = 621, Recorded = new DateTime(2023, 7, 13), Popularity = 95, Plays = 1889905, Rating = 4.5, Likes = 5200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 3,
                        Album = "The Quiet Hours",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.QuietArithmetic,
                        Released = new DateTime(2016, 5, 13),
                        Award = "Grammy winner",
                        Duration = 47,
                        Tracks = 7,
                        Rating = 5,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 64200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 10, Number = 1, Title = "Gentle Garden", Composer = "Amara Okafor", Type = "Instrumental", Duration = 488, Recorded = new DateTime(2015, 9, 16), Popularity = 100, Plays = 10555762, Rating = 4.5, Likes = 27400 },
                            new JazzSong() { ID = 11, Number = 2, Title = "The Easy Window", Composer = "Amara Okafor", Type = "Instrumental", Duration = 292, Recorded = new DateTime(2015, 9, 16), Popularity = 59, Plays = 6239392, Rating = 3, Likes = 11900 },
                            new JazzSong() { ID = 12, Number = 3, Title = "Garden for Ines", Composer = "Amara Okafor", Type = "Instrumental", Duration = 294, Recorded = new DateTime(2015, 9, 17), Popularity = 67, Plays = 7049028, Rating = 4.5, Likes = 13300 },
                            new JazzSong() { ID = 13, Number = 4, Title = "Silver Groove", Composer = "A. Okafor, M. Laurent", Type = "Instrumental", Duration = 351, Recorded = new DateTime(2015, 9, 17), Popularity = 39, Plays = 4065727, Rating = 4, Likes = 12600 },
                            new JazzSong() { ID = 14, Number = 5, Title = "Dusty Footprints", Composer = "Amara Okafor", Type = "Instrumental", Duration = 621, Recorded = new DateTime(2015, 9, 18), Popularity = 38, Plays = 3976769, Rating = 5, Likes = 8200 },
                            new JazzSong() { ID = 15, Number = 6, Title = "The Crimson Avenue", Composer = "A. Okafor, M. Laurent", Type = "Vocal", Duration = 323, Recorded = new DateTime(2015, 9, 18), Popularity = 25, Plays = 2659049, Rating = 5, Likes = 5800 },
                            new JazzSong() { ID = 16, Number = 7, Title = "Morning at Twilight", Composer = "Amara Okafor", Type = "Vocal", Duration = 475, Recorded = new DateTime(2015, 9, 19), Popularity = 24, Plays = 2484614, Rating = 4, Likes = 6600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 4,
                        Album = "Second Line Sketches",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.LateSetLullabies,
                        Released = new DateTime(2020, 10, 22),
                        Award = "Nominated",
                        Duration = 52,
                        Tracks = 8,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 8.99,
                        Sold = 27900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 17, Number = 1, Title = "Parade Rest", Composer = "Amara Okafor", Type = "Instrumental", Duration = 372, Recorded = new DateTime(2020, 2, 10), Popularity = 66, Plays = 3845210, Rating = 4, Likes = 9600 },
                            new JazzSong() { ID = 18, Number = 2, Title = "Second Line Sketches", Composer = "Amara Okafor", Type = "Instrumental", Duration = 465, Recorded = new DateTime(2020, 2, 10), Popularity = 100, Plays = 5902664, Rating = 5, Likes = 18200 },
                            new JazzSong() { ID = 19, Number = 3, Title = "Lagos to Tremé", Composer = "A. Okafor, D. Reyes", Type = "Vocal", Duration = 338, Recorded = new DateTime(2020, 2, 11), Popularity = 50, Plays = 2764918, Rating = 4.5, Likes = 8400 },
                            new JazzSong() { ID = 20, Number = 4, Title = "Umbrella Dance", Composer = "Amara Okafor", Type = "Instrumental", Duration = 484, Recorded = new DateTime(2020, 2, 11), Popularity = 66, Plays = 3874318, Rating = 4, Likes = 10100 },
                            new JazzSong() { ID = 21, Number = 5, Title = "Handkerchief Waltz", Composer = "A. Okafor, D. Reyes", Type = "Vocal", Duration = 291, Recorded = new DateTime(2020, 2, 12), Popularity = 33, Plays = 2106733, Rating = 3.5, Likes = 5300 },
                            new JazzSong() { ID = 22, Number = 6, Title = "Rampart Street Rain", Composer = "Amara Okafor", Type = "Instrumental", Duration = 387, Recorded = new DateTime(2020, 2, 12), Popularity = 33, Plays = 1962507, Rating = 4, Likes = 4700 },
                            new JazzSong() { ID = 23, Number = 7, Title = "Brass at Midnight", Composer = "Traditional, arr. A. Okafor", Type = "Instrumental", Duration = 439, Recorded = new DateTime(2020, 2, 13), Popularity = 50, Plays = 2935871, Rating = 4, Likes = 7900 },
                            new JazzSong() { ID = 24, Number = 8, Title = "Last Call, First Light", Composer = "Amara Okafor", Type = "Vocal", Duration = 344, Recorded = new DateTime(2020, 2, 13), Popularity = 25, Plays = 1254380, Rating = 3, Likes = 2600 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 3,
                Artist = "Julien Moreau",
                Instrument = "Piano",
                Photo = JazzCatalogueImages.JulienMoreau,
                Style = "Cool Jazz",
                Origin = "Paris, France",
                Debut = 1998,
                Status = "On Break",
                TourStart = null,
                TourEnd = null,
                AlbumCount = 5,
                GrammyWins = 4,
                GrammyNominations = 11,
                MonthlyListeners = 1260000,
                ListenersChange = -1.4,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 5,
                        Album = "Side B Stories",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.SideBStories,
                        Released = new DateTime(2025, 3, 21),
                        Award = "Nominated",
                        Duration = 30,
                        Tracks = 5,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 21600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 25, Number = 1, Title = "Porch Light", Composer = "Julien Moreau", Type = "Instrumental", Duration = 342, Recorded = new DateTime(2024, 11, 18), Popularity = 66, Plays = 1284560, Rating = 4, Likes = 3400 },
                            new JazzSong() { ID = 26, Number = 2, Title = "The Long Way", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 378, Recorded = new DateTime(2024, 11, 18), Popularity = 92, Plays = 1937204, Rating = 4.5, Likes = 5600 },
                            new JazzSong() { ID = 27, Number = 3, Title = "Tuesday Letters", Composer = "Julien Moreau", Type = "Vocal", Duration = 295, Recorded = new DateTime(2024, 11, 19), Popularity = 75, Plays = 1512877, Rating = 4, Likes = 4200 },
                            new JazzSong() { ID = 28, Number = 4, Title = "Encore for Ida", Composer = "Julien Moreau", Type = "Instrumental", Duration = 441, Recorded = new DateTime(2024, 11, 19), Popularity = 50, Plays = 968415, Rating = 3.5, Likes = 2500 },
                            new JazzSong() { ID = 29, Number = 5, Title = "Needle Drop", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 344, Recorded = new DateTime(2024, 11, 20), Popularity = 50, Plays = 1105932, Rating = 4, Likes = 2900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 6,
                        Album = "Cocktails at Eight",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.CocktailsAtEight,
                        Released = new DateTime(2021, 10, 15),
                        Award = "Nominated",
                        Duration = 34,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 48300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 30, Number = 1, Title = "Cocktails at Eight", Composer = "Julien Moreau", Type = "Instrumental", Duration = 336, Recorded = new DateTime(2021, 5, 10), Popularity = 92, Plays = 2846310, Rating = 4.5, Likes = 8100 },
                            new JazzSong() { ID = 31, Number = 2, Title = "Olive and Twist", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 288, Recorded = new DateTime(2021, 5, 10), Popularity = 66, Plays = 1703452, Rating = 4, Likes = 4600 },
                            new JazzSong() { ID = 32, Number = 3, Title = "Velvet Rope", Composer = "Julien Moreau", Type = "Vocal", Duration = 372, Recorded = new DateTime(2021, 5, 11), Popularity = 75, Plays = 2214069, Rating = 4, Likes = 6300 },
                            new JazzSong() { ID = 33, Number = 4, Title = "The Vesper Hour", Composer = "Julien Moreau", Type = "Instrumental", Duration = 354, Recorded = new DateTime(2021, 5, 11), Popularity = 50, Plays = 1398725, Rating = 3.5, Likes = 3600 },
                            new JazzSong() { ID = 34, Number = 5, Title = "Last Round", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 400, Recorded = new DateTime(2021, 5, 12), Popularity = 33, Plays = 1126840, Rating = 4, Likes = 2900 },
                            new JazzSong() { ID = 35, Number = 6, Title = "Coat Check Blues", Composer = "Julien Moreau", Type = "Instrumental", Duration = 290, Recorded = new DateTime(2021, 5, 12), Popularity = 50, Plays = 1561973, Rating = 4, Likes = 4100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 7,
                        Album = "Ivory & Lilac",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.IvoryAndLilac,
                        Released = new DateTime(2018, 4, 20),
                        Award = "Grammy winner",
                        Duration = 27,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 87500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 36, Number = 1, Title = "Ivory & Lilac", Composer = "Julien Moreau", Type = "Instrumental", Duration = 365, Recorded = new DateTime(2017, 11, 14), Popularity = 92, Plays = 3912640, Rating = 5, Likes = 11800 },
                            new JazzSong() { ID = 37, Number = 2, Title = "Rue des Lilas", Composer = "Julien Moreau", Type = "Instrumental", Duration = 287, Recorded = new DateTime(2017, 11, 14), Popularity = 66, Plays = 2605318, Rating = 4.5, Likes = 7200 },
                            new JazzSong() { ID = 38, Number = 3, Title = "Eighty-Eight Keys", Composer = "Julien Moreau", Type = "Instrumental", Duration = 328, Recorded = new DateTime(2017, 11, 14), Popularity = 75, Plays = 2987455, Rating = 4.5, Likes = 8500 },
                            new JazzSong() { ID = 39, Number = 4, Title = "Pedal Tone", Composer = "Julien Moreau", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2017, 11, 14), Popularity = 50, Plays = 1874209, Rating = 4, Likes = 4900 },
                            new JazzSong() { ID = 40, Number = 5, Title = "One Take Waltz", Composer = "Julien Moreau", Type = "Instrumental", Duration = 328, Recorded = new DateTime(2017, 11, 14), Popularity = 50, Plays = 2236781, Rating = 4.5, Likes = 6100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 8,
                        Album = "Brass & Blossoms",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.BrassAndBlossoms,
                        Released = new DateTime(2013, 6, 14),
                        Award = "Nominated",
                        Duration = 41,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 6.99,
                        Sold = 35200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 41, Number = 1, Title = "Brass & Blossoms", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 384, Recorded = new DateTime(2013, 1, 21), Popularity = 92, Plays = 1684330, Rating = 4, Likes = 4400 },
                            new JazzSong() { ID = 42, Number = 2, Title = "Larkspur", Composer = "Julien Moreau", Type = "Instrumental", Duration = 310, Recorded = new DateTime(2013, 1, 21), Popularity = 66, Plays = 1092517, Rating = 3.5, Likes = 2700 },
                            new JazzSong() { ID = 43, Number = 3, Title = "Petal Fall", Composer = "Julien Moreau", Type = "Vocal", Duration = 298, Recorded = new DateTime(2013, 1, 22), Popularity = 75, Plays = 1356208, Rating = 3.5, Likes = 3500 },
                            new JazzSong() { ID = 44, Number = 4, Title = "Trumpet Vine", Composer = "J. Moreau, C. Lambert", Type = "Instrumental", Duration = 406, Recorded = new DateTime(2013, 1, 22), Popularity = 50, Plays = 874961, Rating = 3, Likes = 2100 },
                            new JazzSong() { ID = 45, Number = 5, Title = "April in the Marais", Composer = "Julien Moreau", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2013, 1, 23), Popularity = 75, Plays = 1221745, Rating = 3.5, Likes = 3100 },
                            new JazzSong() { ID = 46, Number = 6, Title = "Second Bloom", Composer = "Traditional, arr. J. Moreau", Type = "Instrumental", Duration = 398, Recorded = new DateTime(2013, 1, 23), Popularity = 92, Plays = 1508694, Rating = 4, Likes = 3900 },
                            new JazzSong() { ID = 47, Number = 7, Title = "Greenhouse Blues", Composer = "Julien Moreau", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2013, 1, 24), Popularity = 50, Plays = 702836, Rating = 3, Likes = 1600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 9,
                        Album = "Northern Études",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.NorthernEtudes,
                        Released = new DateTime(2007, 2, 9),
                        Award = "Grammy winner",
                        Duration = 25,
                        Tracks = 5,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 73900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 48, Number = 1, Title = "Étude in Grey", Composer = "Julien Moreau", Type = "Instrumental", Duration = 276, Recorded = new DateTime(2006, 9, 18), Popularity = 92, Plays = 2418705, Rating = 4.5, Likes = 6800 },
                            new JazzSong() { ID = 49, Number = 2, Title = "First Snow", Composer = "Julien Moreau", Type = "Instrumental", Duration = 314, Recorded = new DateTime(2006, 9, 18), Popularity = 75, Plays = 1835460, Rating = 4, Likes = 4900 },
                            new JazzSong() { ID = 50, Number = 3, Title = "Harbour Fog", Composer = "Julien Moreau", Type = "Instrumental", Duration = 302, Recorded = new DateTime(2006, 9, 19), Popularity = 50, Plays = 1297318, Rating = 3.5, Likes = 3300 },
                            new JazzSong() { ID = 51, Number = 4, Title = "Long Blue Dusk", Composer = "J. Moreau, C. Lambert", Type = "Vocal", Duration = 288, Recorded = new DateTime(2006, 9, 19), Popularity = 66, Plays = 1604927, Rating = 4, Likes = 4300 },
                            new JazzSong() { ID = 52, Number = 5, Title = "Étude for Ana", Composer = "Julien Moreau", Type = "Instrumental", Duration = 320, Recorded = new DateTime(2006, 9, 20), Popularity = 66, Plays = 1462039, Rating = 4, Likes = 3800 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 4,
                Artist = "Sofia Almeida",
                Instrument = "Guitar",
                Photo = JazzCatalogueImages.SofiaAlmeida,
                Style = "Latin Jazz",
                Origin = "São Paulo, Brazil",
                Debut = 2015,
                Status = "On Tour",
                TourStart = new DateTime(2026, 10, 22),
                TourEnd = new DateTime(2026, 12, 6),
                AlbumCount = 2,
                GrammyWins = 0,
                GrammyNominations = 2,
                MonthlyListeners = 984000,
                ListenersChange = 4,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 10,
                        Album = "Verão Suave",
                        Label = "Maré Discos",
                        Cover = JazzCatalogueImages.VeraoSuave,
                        Released = new DateTime(2026, 6, 12),
                        Award = "Nominated",
                        Duration = 28,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 14800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 53, Number = 1, Title = "Verão Suave", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 282, Recorded = new DateTime(2026, 2, 16), Popularity = 92, Plays = 1846205, Rating = 4.5, Likes = 5200 },
                            new JazzSong() { ID = 54, Number = 2, Title = "Maré Baixa", Composer = "S. Almeida, R. Duarte", Type = "Vocal", Duration = 318, Recorded = new DateTime(2026, 2, 16), Popularity = 75, Plays = 1402718, Rating = 4, Likes = 3800 },
                            new JazzSong() { ID = 55, Number = 3, Title = "Janela Aberta", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 246, Recorded = new DateTime(2026, 2, 17), Popularity = 50, Plays = 973540, Rating = 4, Likes = 2500 },
                            new JazzSong() { ID = 56, Number = 4, Title = "Balanço Lento", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 334, Recorded = new DateTime(2026, 2, 17), Popularity = 66, Plays = 1128364, Rating = 3.5, Likes = 3000 },
                            new JazzSong() { ID = 57, Number = 5, Title = "Água de Coco", Composer = "S. Almeida, R. Duarte", Type = "Vocal", Duration = 232, Recorded = new DateTime(2026, 2, 18), Popularity = 92, Plays = 1587932, Rating = 4, Likes = 4400 },
                            new JazzSong() { ID = 58, Number = 6, Title = "Samba for Lia", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 268, Recorded = new DateTime(2026, 2, 18), Popularity = 33, Plays = 764281, Rating = 4, Likes = 1900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 11,
                        Album = "Circles at Blue Hour",
                        Label = "Maré Discos",
                        Cover = JazzCatalogueImages.CirclesAtBlueHour,
                        Released = new DateTime(2019, 9, 20),
                        Award = "Nominated",
                        Duration = 19,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 6.99,
                        Sold = 22400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 59, Number = 1, Title = "Blue Hour", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 308, Recorded = new DateTime(2019, 3, 11), Popularity = 92, Plays = 1215470, Rating = 4.5, Likes = 3300 },
                            new JazzSong() { ID = 60, Number = 2, Title = "Nylon and Rain", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 276, Recorded = new DateTime(2019, 3, 11), Popularity = 66, Plays = 842916, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 61, Number = 3, Title = "Vila Madalena", Composer = "S. Almeida, R. Duarte", Type = "Vocal", Duration = 292, Recorded = new DateTime(2019, 3, 12), Popularity = 75, Plays = 1004385, Rating = 4, Likes = 2700 },
                            new JazzSong() { ID = 62, Number = 4, Title = "Paper Kites", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 264, Recorded = new DateTime(2019, 3, 12), Popularity = 50, Plays = 618702, Rating = 3.5, Likes = 1500 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 5,
                Artist = "Kenji Morita",
                Instrument = "Double bass",
                Photo = JazzCatalogueImages.KenjiMorita,
                Style = "Jazz Fusion",
                Origin = "Osaka, Japan",
                Debut = 2007,
                Status = "In Studio",
                TourStart = new DateTime(2027, 2, 6),
                TourEnd = new DateTime(2027, 3, 14),
                AlbumCount = 1,
                GrammyWins = 1,
                GrammyNominations = 3,
                MonthlyListeners = 731000,
                ListenersChange = 0.8,
                Rating = 3.5,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 12,
                        Album = "Late Set Lullabies",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.LateSetLullabies,
                        Released = new DateTime(2019, 10, 11),
                        Award = "Grammy winner",
                        Duration = 43,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 44600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 63, Number = 1, Title = "Late Set", Composer = "Kenji Morita", Type = "Instrumental", Duration = 378, Recorded = new DateTime(2019, 6, 10), Popularity = 92, Plays = 1532480, Rating = 4, Likes = 4100 },
                            new JazzSong() { ID = 64, Number = 2, Title = "Two A.M. Lullaby", Composer = "Kenji Morita", Type = "Instrumental", Duration = 344, Recorded = new DateTime(2019, 6, 10), Popularity = 75, Plays = 1186915, Rating = 3.5, Likes = 3100 },
                            new JazzSong() { ID = 65, Number = 3, Title = "Osaka Loop Line", Composer = "K. Morita, H. Sato", Type = "Instrumental", Duration = 412, Recorded = new DateTime(2019, 6, 11), Popularity = 66, Plays = 1047362, Rating = 3.5, Likes = 2700 },
                            new JazzSong() { ID = 66, Number = 4, Title = "Walking the Low E", Composer = "Kenji Morita", Type = "Instrumental", Duration = 326, Recorded = new DateTime(2019, 6, 11), Popularity = 50, Plays = 873204, Rating = 3, Likes = 2200 },
                            new JazzSong() { ID = 67, Number = 5, Title = "Train to Namba", Composer = "K. Morita, H. Sato", Type = "Vocal", Duration = 368, Recorded = new DateTime(2019, 6, 12), Popularity = 92, Plays = 1418739, Rating = 4, Likes = 3800 },
                            new JazzSong() { ID = 68, Number = 6, Title = "Stool and Lamp", Composer = "Kenji Morita", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2019, 6, 12), Popularity = 50, Plays = 695128, Rating = 3, Likes = 1700 },
                            new JazzSong() { ID = 69, Number = 7, Title = "Closing Time Waltz", Composer = "Kenji Morita", Type = "Instrumental", Duration = 440, Recorded = new DateTime(2019, 6, 13), Popularity = 66, Plays = 962573, Rating = 3.5, Likes = 2500 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 6,
                Artist = "Nadia Rahimi",
                Instrument = "Drums",
                Photo = JazzCatalogueImages.NadiaRahimi,
                Style = "Afro Jazz",
                Origin = "Rotterdam, Netherlands",
                Debut = 2018,
                Status = "On Tour",
                TourStart = new DateTime(2026, 11, 14),
                TourEnd = new DateTime(2026, 12, 12),
                AlbumCount = 3,
                GrammyWins = 0,
                GrammyNominations = 1,
                MonthlyListeners = 612000,
                ListenersChange = 12.5,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 13,
                        Album = "Quiet Arithmetic",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.QuietArithmetic,
                        Released = new DateTime(2026, 4, 17),
                        Award = "Nominated",
                        Duration = 44,
                        Tracks = 8,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 31700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 70, Number = 1, Title = "Long Division", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 336, Recorded = new DateTime(2025, 10, 13), Popularity = 92, Plays = 2104870, Rating = 4.5, Likes = 5900 },
                            new JazzSong() { ID = 71, Number = 2, Title = "Prime Numbers", Composer = "N. Rahimi, K. Osei", Type = "Instrumental", Duration = 372, Recorded = new DateTime(2025, 10, 13), Popularity = 75, Plays = 1652340, Rating = 4, Likes = 4500 },
                            new JazzSong() { ID = 72, Number = 3, Title = "Remainder Blues", Composer = "Nadia Rahimi", Type = "Vocal", Duration = 288, Recorded = new DateTime(2025, 10, 14), Popularity = 66, Plays = 1438915, Rating = 4, Likes = 3800 },
                            new JazzSong() { ID = 73, Number = 4, Title = "Zero Sum", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 354, Recorded = new DateTime(2025, 10, 14), Popularity = 50, Plays = 1187206, Rating = 3.5, Likes = 3100 },
                            new JazzSong() { ID = 74, Number = 5, Title = "Carry the One", Composer = "N. Rahimi, K. Osei", Type = "Vocal", Duration = 266, Recorded = new DateTime(2025, 10, 15), Popularity = 92, Plays = 1875432, Rating = 4.5, Likes = 5200 },
                            new JazzSong() { ID = 75, Number = 6, Title = "Odd Meter", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 400, Recorded = new DateTime(2025, 10, 15), Popularity = 50, Plays = 962718, Rating = 3.5, Likes = 2400 },
                            new JazzSong() { ID = 76, Number = 7, Title = "Common Time", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 308, Recorded = new DateTime(2025, 10, 16), Popularity = 66, Plays = 1321594, Rating = 4, Likes = 3500 },
                            new JazzSong() { ID = 77, Number = 8, Title = "Square Root", Composer = "N. Rahimi, K. Osei", Type = "Instrumental", Duration = 316, Recorded = new DateTime(2025, 10, 16), Popularity = 50, Plays = 1046283, Rating = 4, Likes = 2700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 14,
                        Album = "Bridge Lights",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.MoonlightOnDelancey,
                        Released = new DateTime(2022, 9, 23),
                        Award = null,
                        Duration = 27,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 8.99,
                        Sold = 19300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 78, Number = 1, Title = "Bridge Lights", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 342, Recorded = new DateTime(2022, 3, 14), Popularity = 92, Plays = 1742609, Rating = 5, Likes = 5000 },
                            new JazzSong() { ID = 79, Number = 2, Title = "Night Ferry", Composer = "N. Rahimi, K. Osei", Type = "Vocal", Duration = 294, Recorded = new DateTime(2022, 3, 14), Popularity = 75, Plays = 1398172, Rating = 4.5, Likes = 3900 },
                            new JazzSong() { ID = 80, Number = 3, Title = "Maas at Midnight", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 366, Recorded = new DateTime(2022, 3, 15), Popularity = 66, Plays = 1105846, Rating = 4.5, Likes = 3000 },
                            new JazzSong() { ID = 81, Number = 4, Title = "Harbour Cranes", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 318, Recorded = new DateTime(2022, 3, 15), Popularity = 50, Plays = 874530, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 82, Number = 5, Title = "Tram Line 7", Composer = "N. Rahimi, K. Osei", Type = "Instrumental", Duration = 300, Recorded = new DateTime(2022, 3, 16), Popularity = 75, Plays = 1236417, Rating = 4.5, Likes = 3400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 15,
                        Album = "First Rotation",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.SideBStories,
                        Released = new DateTime(2019, 3, 15),
                        Award = null,
                        Duration = 24,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 6.99,
                        Sold = 9800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 83, Number = 1, Title = "First Rotation", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 288, Recorded = new DateTime(2018, 10, 15), Popularity = 92, Plays = 986240, Rating = 4, Likes = 2600 },
                            new JazzSong() { ID = 84, Number = 2, Title = "Kick, Snare, Home", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2018, 10, 15), Popularity = 75, Plays = 742518, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 85, Number = 3, Title = "Brushes and Rain", Composer = "N. Rahimi, K. Osei", Type = "Vocal", Duration = 276, Recorded = new DateTime(2018, 10, 16), Popularity = 66, Plays = 648903, Rating = 3.5, Likes = 1700 },
                            new JazzSong() { ID = 86, Number = 4, Title = "Paradiddle", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 294, Recorded = new DateTime(2018, 10, 16), Popularity = 50, Plays = 531276, Rating = 3, Likes = 1300 },
                            new JazzSong() { ID = 87, Number = 5, Title = "Count Me In", Composer = "N. Rahimi, K. Osei", Type = "Vocal", Duration = 270, Recorded = new DateTime(2018, 10, 17), Popularity = 66, Plays = 598455, Rating = 3.5, Likes = 1500 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 7,
                Artist = "Elias Brandt",
                Instrument = "Vibraphone",
                Photo = JazzCatalogueImages.EliasBrandt,
                Style = "Vocal Jazz",
                Origin = "Stockholm, Sweden",
                Debut = 2001,
                Status = "On Break",
                TourStart = null,
                TourEnd = null,
                AlbumCount = 1,
                GrammyWins = 2,
                GrammyNominations = 5,
                MonthlyListeners = 548000,
                ListenersChange = -0.6,
                Rating = 3.5,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 16,
                        Album = "Slow Thaw",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.NorthernEtudes,
                        Released = new DateTime(2019, 11, 8),
                        Award = "Grammy winner",
                        Duration = 26,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 38400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 88, Number = 1, Title = "Slow Thaw", Composer = "Elias Brandt", Type = "Vocal", Duration = 324, Recorded = new DateTime(2019, 5, 13), Popularity = 92, Plays = 1124680, Rating = 4, Likes = 3000 },
                            new JazzSong() { ID = 89, Number = 2, Title = "Four Mallets", Composer = "Elias Brandt", Type = "Instrumental", Duration = 286, Recorded = new DateTime(2019, 5, 13), Popularity = 66, Plays = 742180, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 90, Number = 3, Title = "Skerry Song", Composer = "E. Brandt, L. Nyström", Type = "Vocal", Duration = 338, Recorded = new DateTime(2019, 5, 14), Popularity = 75, Plays = 912304, Rating = 3.5, Likes = 2400 },
                            new JazzSong() { ID = 91, Number = 4, Title = "Ice on Mälaren", Composer = "Elias Brandt", Type = "Instrumental", Duration = 302, Recorded = new DateTime(2019, 5, 14), Popularity = 50, Plays = 562739, Rating = 3, Likes = 1400 },
                            new JazzSong() { ID = 92, Number = 5, Title = "Lantern in June", Composer = "E. Brandt, L. Nyström", Type = "Vocal", Duration = 310, Recorded = new DateTime(2019, 5, 15), Popularity = 33, Plays = 398461, Rating = 3.5, Likes = 1000 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 8,
                Artist = "Thandi Mokoena",
                Instrument = "Trombone",
                Photo = JazzCatalogueImages.ThandiMokoena,
                Style = "Cool Jazz",
                Origin = "Cape Town, South Africa",
                Debut = 2011,
                Status = "In Studio",
                TourStart = new DateTime(2027, 5, 8),
                TourEnd = new DateTime(2027, 6, 20),
                AlbumCount = 4,
                GrammyWins = 1,
                GrammyNominations = 2,
                MonthlyListeners = 471000,
                ListenersChange = 3.2,
                Rating = 4.5,
                Favorite = true,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 17,
                        Album = "Cape Doctor",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.VeraoSuave,
                        Released = new DateTime(2025, 2, 21),
                        Award = "Nominated",
                        Duration = 40,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 26400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 93, Number = 1, Title = "Cape Doctor", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 370, Recorded = new DateTime(2024, 8, 12), Popularity = 92, Plays = 1318450, Rating = 5, Likes = 3700 },
                            new JazzSong() { ID = 94, Number = 2, Title = "Southeaster", Composer = "T. Mokoena, S. Dlamini", Type = "Instrumental", Duration = 324, Recorded = new DateTime(2024, 8, 12), Popularity = 75, Plays = 1042780, Rating = 4.5, Likes = 2900 },
                            new JazzSong() { ID = 95, Number = 3, Title = "Signal Hill", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 348, Recorded = new DateTime(2024, 8, 13), Popularity = 66, Plays = 876215, Rating = 4.5, Likes = 2400 },
                            new JazzSong() { ID = 96, Number = 4, Title = "Kalk Bay Harbour", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 296, Recorded = new DateTime(2024, 8, 13), Popularity = 92, Plays = 1185630, Rating = 4, Likes = 3200 },
                            new JazzSong() { ID = 97, Number = 5, Title = "Windward", Composer = "T. Mokoena, S. Dlamini", Type = "Instrumental", Duration = 382, Recorded = new DateTime(2024, 8, 14), Popularity = 50, Plays = 694308, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 98, Number = 6, Title = "Lion's Head", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 340, Recorded = new DateTime(2024, 8, 14), Popularity = 75, Plays = 958472, Rating = 5, Likes = 2700 },
                            new JazzSong() { ID = 99, Number = 7, Title = "Lee Side", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 340, Recorded = new DateTime(2024, 8, 15), Popularity = 33, Plays = 512960, Rating = 4, Likes = 1400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 18,
                        Album = "Seven Positions",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.BrassAndBlossoms,
                        Released = new DateTime(2021, 9, 17),
                        Award = "Grammy winner",
                        Duration = 38,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 52800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 100, Number = 1, Title = "First Position", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2021, 3, 15), Popularity = 92, Plays = 1764920, Rating = 5, Likes = 5100 },
                            new JazzSong() { ID = 101, Number = 2, Title = "Slide Home", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 288, Recorded = new DateTime(2021, 3, 15), Popularity = 66, Plays = 1236415, Rating = 4.5, Likes = 3400 },
                            new JazzSong() { ID = 102, Number = 3, Title = "Brass Tacks", Composer = "T. Mokoena, S. Dlamini", Type = "Instrumental", Duration = 336, Recorded = new DateTime(2021, 3, 16), Popularity = 92, Plays = 1487302, Rating = 4.5, Likes = 4200 },
                            new JazzSong() { ID = 103, Number = 4, Title = "Third Partial", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 364, Recorded = new DateTime(2021, 3, 16), Popularity = 50, Plays = 842176, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 104, Number = 5, Title = "Long Tones", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 320, Recorded = new DateTime(2021, 3, 17), Popularity = 66, Plays = 1093548, Rating = 4.5, Likes = 3000 },
                            new JazzSong() { ID = 105, Number = 6, Title = "Water Key Blues", Composer = "T. Mokoena, S. Dlamini", Type = "Instrumental", Duration = 344, Recorded = new DateTime(2021, 3, 17), Popularity = 92, Plays = 1528690, Rating = 5, Likes = 4300 },
                            new JazzSong() { ID = 106, Number = 7, Title = "Seventh Position", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 316, Recorded = new DateTime(2021, 3, 18), Popularity = 50, Plays = 968733, Rating = 4, Likes = 2600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 19,
                        Album = "Bo-Kaap Mornings",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.CocktailsAtEight,
                        Released = new DateTime(2018, 5, 11),
                        Award = null,
                        Duration = 24,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 18600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 107, Number = 1, Title = "Bo-Kaap Mornings", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 306, Recorded = new DateTime(2017, 11, 13), Popularity = 92, Plays = 912640, Rating = 5, Likes = 2600 },
                            new JazzSong() { ID = 108, Number = 2, Title = "Rooibos", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 258, Recorded = new DateTime(2017, 11, 13), Popularity = 75, Plays = 684275, Rating = 4.5, Likes = 1800 },
                            new JazzSong() { ID = 109, Number = 3, Title = "Painted Houses", Composer = "T. Mokoena, S. Dlamini", Type = "Vocal", Duration = 292, Recorded = new DateTime(2017, 11, 14), Popularity = 75, Plays = 758930, Rating = 4.5, Likes = 2000 },
                            new JazzSong() { ID = 110, Number = 4, Title = "Wale Street", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 280, Recorded = new DateTime(2017, 11, 14), Popularity = 50, Plays = 496812, Rating = 4, Likes = 1300 },
                            new JazzSong() { ID = 111, Number = 5, Title = "Noon Gun", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 304, Recorded = new DateTime(2017, 11, 15), Popularity = 66, Plays = 573406, Rating = 4.5, Likes = 1500 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 20,
                        Album = "Slide Rule",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.IvoryAndLilac,
                        Released = new DateTime(2014, 10, 9),
                        Award = null,
                        Duration = 23,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "CD, Digital",
                        Price = 6.99,
                        Sold = 12300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 112, Number = 1, Title = "Slide Rule", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 284, Recorded = new DateTime(2014, 4, 14), Popularity = 92, Plays = 648315, Rating = 4.5, Likes = 1700 },
                            new JazzSong() { ID = 113, Number = 2, Title = "First Draft", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 266, Recorded = new DateTime(2014, 4, 14), Popularity = 66, Plays = 512780, Rating = 4.5, Likes = 1300 },
                            new JazzSong() { ID = 114, Number = 3, Title = "District Six", Composer = "T. Mokoena, S. Dlamini", Type = "Vocal", Duration = 302, Recorded = new DateTime(2014, 4, 15), Popularity = 92, Plays = 734206, Rating = 5, Likes = 2000 },
                            new JazzSong() { ID = 115, Number = 4, Title = "Margin Notes", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 252, Recorded = new DateTime(2014, 4, 15), Popularity = 50, Plays = 391548, Rating = 4, Likes = 1000 },
                            new JazzSong() { ID = 116, Number = 5, Title = "Graduation Day", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 276, Recorded = new DateTime(2014, 4, 16), Popularity = 66, Plays = 456937, Rating = 4.5, Likes = 1200 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 9,
                Artist = "Mateo Vargas",
                Instrument = "Trumpet",
                Photo = JazzCatalogueImages.MateoVargas,
                Style = "Jazz Fusion",
                Origin = "Havana, Cuba",
                Debut = 2004,
                Status = "On Tour",
                TourStart = new DateTime(2026, 11, 20),
                TourEnd = new DateTime(2026, 12, 30),
                AlbumCount = 2,
                GrammyWins = 2,
                GrammyNominations = 6,
                MonthlyListeners = 395000,
                ListenersChange = 1.9,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 21,
                        Album = "Clave and Chrome",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.MoonlightOnDelancey,
                        Released = new DateTime(2025, 5, 16),
                        Award = "Grammy winner",
                        Duration = 33,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 29100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 117, Number = 1, Title = "Clave and Chrome", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 348, Recorded = new DateTime(2024, 11, 11), Popularity = 92, Plays = 1096420, Rating = 4.5, Likes = 3000 },
                            new JazzSong() { ID = 118, Number = 2, Title = "Malecón at Dawn", Composer = "M. Vargas, I. Fuentes", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2024, 11, 11), Popularity = 75, Plays = 842715, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 119, Number = 3, Title = "Guaguancó Circuit", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 380, Recorded = new DateTime(2024, 11, 12), Popularity = 66, Plays = 687304, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 120, Number = 4, Title = "Paper Fan", Composer = "M. Vargas, I. Fuentes", Type = "Vocal", Duration = 286, Recorded = new DateTime(2024, 11, 12), Popularity = 92, Plays = 968152, Rating = 4, Likes = 2600 },
                            new JazzSong() { ID = 121, Number = 5, Title = "Valve Oil", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 324, Recorded = new DateTime(2024, 11, 13), Popularity = 50, Plays = 524890, Rating = 3.5, Likes = 1300 },
                            new JazzSong() { ID = 122, Number = 6, Title = "Old Havana Static", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 330, Recorded = new DateTime(2024, 11, 13), Popularity = 66, Plays = 756238, Rating = 4, Likes = 2000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 22,
                        Album = "Vedado Nights",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.QuietArithmetic,
                        Released = new DateTime(2016, 8, 19),
                        Award = "Nominated",
                        Duration = 21,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 16700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 123, Number = 1, Title = "Vedado Nights", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 336, Recorded = new DateTime(2016, 2, 15), Popularity = 92, Plays = 734560, Rating = 4.5, Likes = 2000 },
                            new JazzSong() { ID = 124, Number = 2, Title = "Corner of 23rd", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 294, Recorded = new DateTime(2016, 2, 15), Popularity = 66, Plays = 512348, Rating = 4, Likes = 1300 },
                            new JazzSong() { ID = 125, Number = 3, Title = "Abuela's Radio", Composer = "M. Vargas, I. Fuentes", Type = "Vocal", Duration = 318, Recorded = new DateTime(2016, 2, 16), Popularity = 92, Plays = 618925, Rating = 4, Likes = 1600 },
                            new JazzSong() { ID = 126, Number = 4, Title = "Bus to Marianao", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2016, 2, 16), Popularity = 50, Plays = 403176, Rating = 3.5, Likes = 1000 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 10,
                Artist = "Clara Whitfield",
                Instrument = "Clarinet",
                Photo = JazzCatalogueImages.ClaraWhitfield,
                Style = "Latin Jazz",
                Origin = "Chicago, USA",
                Debut = 1995,
                Status = "On Break",
                TourStart = null,
                TourEnd = null,
                AlbumCount = 3,
                GrammyWins = 3,
                GrammyNominations = 7,
                MonthlyListeners = 268000,
                ListenersChange = -2.3,
                Rating = 3,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 23,
                        Album = "Lake Effect",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.LateSetLullabies,
                        Released = new DateTime(2012, 10, 12),
                        Award = "Grammy winner",
                        Duration = 39,
                        Tracks = 7,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 41500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 127, Number = 1, Title = "Lake Effect", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 350, Recorded = new DateTime(2012, 4, 16), Popularity = 92, Plays = 642180, Rating = 3.5, Likes = 1700 },
                            new JazzSong() { ID = 128, Number = 2, Title = "Lower Wacker", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2012, 4, 16), Popularity = 66, Plays = 418735, Rating = 3, Likes = 1100 },
                            new JazzSong() { ID = 129, Number = 3, Title = "Elevated", Composer = "C. Whitfield, R. Ortiz", Type = "Instrumental", Duration = 364, Recorded = new DateTime(2012, 4, 17), Popularity = 75, Plays = 524906, Rating = 3, Likes = 1400 },
                            new JazzSong() { ID = 130, Number = 4, Title = "Off the Water", Composer = "Clara Whitfield", Type = "Vocal", Duration = 326, Recorded = new DateTime(2012, 4, 17), Popularity = 92, Plays = 587412, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 131, Number = 5, Title = "Blue Line North", Composer = "C. Whitfield, R. Ortiz", Type = "Instrumental", Duration = 340, Recorded = new DateTime(2012, 4, 18), Popularity = 66, Plays = 396208, Rating = 2.5, Likes = 1000 },
                            new JazzSong() { ID = 132, Number = 6, Title = "Snow Day Mambo", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 318, Recorded = new DateTime(2012, 4, 18), Popularity = 75, Plays = 471563, Rating = 3, Likes = 1200 },
                            new JazzSong() { ID = 133, Number = 7, Title = "Closing Set", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 330, Recorded = new DateTime(2012, 4, 19), Popularity = 66, Plays = 388640, Rating = 2.5, Likes = 1000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 24,
                        Album = "Reed and Rumba",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.CirclesAtBlueHour,
                        Released = new DateTime(2004, 3, 19),
                        Award = "Grammy winner",
                        Duration = 26,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 6.99,
                        Sold = 57200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 134, Number = 1, Title = "Reed and Rumba", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 324, Recorded = new DateTime(2003, 10, 13), Popularity = 92, Plays = 812460, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 135, Number = 2, Title = "Clarinet Mambo", Composer = "C. Whitfield, R. Ortiz", Type = "Instrumental", Duration = 292, Recorded = new DateTime(2003, 10, 13), Popularity = 75, Plays = 596318, Rating = 3.5, Likes = 1600 },
                            new JazzSong() { ID = 136, Number = 3, Title = "Humboldt Park", Composer = "Clara Whitfield", Type = "Vocal", Duration = 336, Recorded = new DateTime(2003, 10, 14), Popularity = 92, Plays = 684902, Rating = 3.5, Likes = 1800 },
                            new JazzSong() { ID = 137, Number = 4, Title = "Licorice Stick", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 288, Recorded = new DateTime(2003, 10, 14), Popularity = 50, Plays = 437255, Rating = 3, Likes = 1100 },
                            new JazzSong() { ID = 138, Number = 5, Title = "Second City Son", Composer = "C. Whitfield, R. Ortiz", Type = "Instrumental", Duration = 320, Recorded = new DateTime(2003, 10, 15), Popularity = 66, Plays = 521730, Rating = 3.5, Likes = 1400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 25,
                        Album = "Pilsen Sketches",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.SideBStories,
                        Released = new DateTime(1997, 9, 26),
                        Award = "Nominated",
                        Duration = 24,
                        Tracks = 5,
                        Rating = 2.5,
                        Format = "CD, Digital",
                        Price = 5.99,
                        Sold = 23800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 139, Number = 1, Title = "Pilsen Sketches", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 298, Recorded = new DateTime(1997, 3, 10), Popularity = 92, Plays = 384615, Rating = 3, Likes = 1000 },
                            new JazzSong() { ID = 140, Number = 2, Title = "18th Street", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 276, Recorded = new DateTime(1997, 3, 10), Popularity = 75, Plays = 271408, Rating = 2.5, Likes = 712 },
                            new JazzSong() { ID = 141, Number = 3, Title = "Murals", Composer = "C. Whitfield, R. Ortiz", Type = "Vocal", Duration = 302, Recorded = new DateTime(1997, 3, 11), Popularity = 92, Plays = 326950, Rating = 2.5, Likes = 864 },
                            new JazzSong() { ID = 142, Number = 4, Title = "Paletas in July", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 280, Recorded = new DateTime(1997, 3, 11), Popularity = 50, Plays = 198372, Rating = 2, Likes = 503 },
                            new JazzSong() { ID = 143, Number = 5, Title = "Blue Island Ave", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 284, Recorded = new DateTime(1997, 3, 12), Popularity = 66, Plays = 243186, Rating = 2.5, Likes = 628 }
                        }
                    }
                }
            });
        }
    }
}
