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
                AlbumCount = 7,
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
                        Album = "Slow Burn",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2026, 8, 16),
                        Award = "Grammy winner",
                        Duration = 39,
                        Tracks = 6,
                        Rating = 5,
                        Format = "CD, Digital",
                        Price = 11.99,
                        Sold = 41700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 32, Number = 1, Title = "Hollow Blues", Composer = "Lena Marlowe", Type = "Vocal", Duration = 338, Recorded = new DateTime(2026, 2, 2), Popularity = 27, Plays = 2249024, Rating = 4, Likes = 5600 },
                            new JazzSong() { ID = 33, Number = 2, Title = "Harbor at Noon", Composer = "L. Marlowe, P. Ortiz", Type = "Vocal", Duration = 414, Recorded = new DateTime(2026, 2, 2), Popularity = 73, Plays = 5989190, Rating = 4, Likes = 14000 },
                            new JazzSong() { ID = 34, Number = 3, Title = "Daydream at Noon", Composer = "Lena Marlowe", Type = "Vocal", Duration = 404, Recorded = new DateTime(2026, 2, 3), Popularity = 84, Plays = 6944130, Rating = 5, Likes = 19100 },
                            new JazzSong() { ID = 35, Number = 4, Title = "Crimson Alley", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 307, Recorded = new DateTime(2026, 2, 3), Popularity = 97, Plays = 7986672, Rating = 5, Likes = 25100 },
                            new JazzSong() { ID = 36, Number = 5, Title = "Morning at Daybreak", Composer = "Traditional, arr. L. Marlowe", Type = "Instrumental", Duration = 487, Recorded = new DateTime(2026, 2, 4), Popularity = 28, Plays = 2297724, Rating = 3, Likes = 4600 },
                            new JazzSong() { ID = 37, Number = 6, Title = "Blue Promenade", Composer = "Lena Marlowe", Type = "Vocal", Duration = 393, Recorded = new DateTime(2026, 2, 4), Popularity = 100, Plays = 8256439, Rating = 5, Likes = 26100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 2,
                        Album = "Paper Boats",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2023, 2, 2),
                        Award = "Grammy winner",
                        Duration = 42,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 6.99,
                        Sold = 29900,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 26, Number = 1, Title = "Smoky Rooftops", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 298, Recorded = new DateTime(2022, 6, 25), Popularity = 92, Plays = 2486931, Rating = 4, Likes = 4900 },
                            new JazzSong() { ID = 27, Number = 2, Title = "Crimson Rain", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 301, Recorded = new DateTime(2022, 6, 25), Popularity = 41, Plays = 1105907, Rating = 5, Likes = 2800 },
                            new JazzSong() { ID = 28, Number = 3, Title = "The Crooked Waltz", Composer = "L. Marlowe, K. Sato", Type = "Vocal", Duration = 475, Recorded = new DateTime(2022, 6, 26), Popularity = 66, Plays = 1778109, Rating = 4.5, Likes = 4500 },
                            new JazzSong() { ID = 29, Number = 4, Title = "Hollow Harbor", Composer = "Traditional, arr. L. Marlowe", Type = "Vocal", Duration = 475, Recorded = new DateTime(2022, 6, 26), Popularity = 100, Plays = 2704696, Rating = 4.5, Likes = 7700 },
                            new JazzSong() { ID = 30, Number = 5, Title = "Amber Lighthouse", Composer = "Lena Marlowe", Type = "Vocal", Duration = 497, Recorded = new DateTime(2022, 6, 27), Popularity = 28, Plays = 764301, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 31, Number = 6, Title = "The Faded Morning", Composer = "Lena Marlowe", Type = "Vocal", Duration = 473, Recorded = new DateTime(2022, 6, 27), Popularity = 76, Plays = 2066336, Rating = 3.5, Likes = 4800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 3,
                        Album = "Homeward Lanes",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2020, 11, 16),
                        Award = "Nominated",
                        Duration = 32,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 81500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 20, Number = 1, Title = "Weightless Avenue", Composer = "Lena Marlowe", Type = "Vocal", Duration = 242, Recorded = new DateTime(2020, 5, 7), Popularity = 90, Plays = 13590421, Rating = 4.5, Likes = 34200 },
                            new JazzSong() { ID = 21, Number = 2, Title = "The Velvet Streetcar", Composer = "Lena Marlowe", Type = "Vocal", Duration = 233, Recorded = new DateTime(2020, 5, 7), Popularity = 100, Plays = 15107762, Rating = 3.5, Likes = 35200 },
                            new JazzSong() { ID = 22, Number = 3, Title = "Mirrors at Dusk", Composer = "Lena Marlowe", Type = "Vocal", Duration = 221, Recorded = new DateTime(2020, 5, 8), Popularity = 58, Plays = 8725471, Rating = 3.5, Likes = 18200 },
                            new JazzSong() { ID = 23, Number = 4, Title = "Restless Detour", Composer = "Lena Marlowe", Type = "Vocal", Duration = 344, Recorded = new DateTime(2020, 5, 8), Popularity = 78, Plays = 11747742, Rating = 4.5, Likes = 33300 },
                            new JazzSong() { ID = 24, Number = 5, Title = "Hollow Garden", Composer = "Lena Marlowe", Type = "Vocal", Duration = 431, Recorded = new DateTime(2020, 5, 9), Popularity = 60, Plays = 9094260, Rating = 3.5, Likes = 22300 },
                            new JazzSong() { ID = 25, Number = 6, Title = "The Rusty Avenue", Composer = "Traditional, arr. L. Marlowe", Type = "Vocal", Duration = 454, Recorded = new DateTime(2020, 5, 9), Popularity = 77, Plays = 11663493, Rating = 4.5, Likes = 26900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 4,
                        Album = "Lanterns and Rain",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2018, 10, 20),
                        Award = "Nominated",
                        Duration = 28,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 30000,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 15, Number = 1, Title = "The Hollow Sunrise", Composer = "L. Marlowe, K. Sato", Type = "Vocal", Duration = 296, Recorded = new DateTime(2018, 1, 29), Popularity = 100, Plays = 3668079, Rating = 4, Likes = 11500 },
                            new JazzSong() { ID = 16, Number = 2, Title = "Lanterns at Last Call", Composer = "Lena Marlowe", Type = "Vocal", Duration = 270, Recorded = new DateTime(2018, 1, 29), Popularity = 54, Plays = 1963864, Rating = 4, Likes = 4600 },
                            new JazzSong() { ID = 17, Number = 3, Title = "Velvet Interlude", Composer = "Lena Marlowe", Type = "Vocal", Duration = 354, Recorded = new DateTime(2018, 1, 30), Popularity = 75, Plays = 2743117, Rating = 3, Likes = 6500 },
                            new JazzSong() { ID = 18, Number = 4, Title = "Painted Ferry", Composer = "L. Marlowe, R. Silva", Type = "Instrumental", Duration = 397, Recorded = new DateTime(2018, 1, 30), Popularity = 36, Plays = 1333321, Rating = 5, Likes = 4300 },
                            new JazzSong() { ID = 19, Number = 5, Title = "Smoky Streetcar", Composer = "Lena Marlowe", Type = "Vocal", Duration = 379, Recorded = new DateTime(2018, 1, 31), Popularity = 64, Plays = 2354076, Rating = 3, Likes = 5000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 5,
                        Album = "Blue Hour Letters",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2015, 3, 28),
                        Award = "Nominated",
                        Duration = 34,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 12.99,
                        Sold = 88800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 10, Number = 1, Title = "Lazy Carousel", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 493, Recorded = new DateTime(2014, 9, 3), Popularity = 26, Plays = 3644788, Rating = 3.5, Likes = 10600 },
                            new JazzSong() { ID = 11, Number = 2, Title = "Echoes at Noon", Composer = "Lena Marlowe", Type = "Vocal", Duration = 238, Recorded = new DateTime(2014, 9, 3), Popularity = 34, Plays = 4882761, Rating = 5, Likes = 13300 },
                            new JazzSong() { ID = 12, Number = 3, Title = "Interlude at Dawn", Composer = "Lena Marlowe", Type = "Vocal", Duration = 472, Recorded = new DateTime(2014, 9, 4), Popularity = 69, Plays = 9894150, Rating = 4.5, Likes = 21000 },
                            new JazzSong() { ID = 13, Number = 4, Title = "Riverside for Lucia", Composer = "Lena Marlowe", Type = "Instrumental", Duration = 473, Recorded = new DateTime(2014, 9, 4), Popularity = 100, Plays = 14236518, Rating = 4.5, Likes = 35300 },
                            new JazzSong() { ID = 14, Number = 5, Title = "Crimson Tide", Composer = "Lena Marlowe", Type = "Vocal", Duration = 352, Recorded = new DateTime(2014, 9, 5), Popularity = 57, Plays = 8091421, Rating = 4.5, Likes = 15600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 6,
                        Album = "Velvet Harbor",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2012, 10, 8),
                        Award = "Grammy winner",
                        Duration = 25,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 10.99,
                        Sold = 76700,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 6, Number = 1, Title = "Dusty Tide", Composer = "Lena Marlowe", Type = "Vocal", Duration = 223, Recorded = new DateTime(2012, 2, 10), Popularity = 33, Plays = 2579861, Rating = 3.5, Likes = 5700 },
                            new JazzSong() { ID = 7, Number = 2, Title = "Easy Lullaby", Composer = "Lena Marlowe", Type = "Vocal", Duration = 427, Recorded = new DateTime(2012, 2, 10), Popularity = 100, Plays = 7766898, Rating = 3, Likes = 22400 },
                            new JazzSong() { ID = 8, Number = 3, Title = "Mirrors for Mabel", Composer = "L. Marlowe, M. Laurent", Type = "Instrumental", Duration = 411, Recorded = new DateTime(2012, 2, 11), Popularity = 96, Plays = 7419098, Rating = 4, Likes = 19000 },
                            new JazzSong() { ID = 9, Number = 4, Title = "Interlude for Kofi", Composer = "Lena Marlowe", Type = "Vocal", Duration = 466, Recorded = new DateTime(2012, 2, 11), Popularity = 90, Plays = 6986197, Rating = 4.5, Likes = 17900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 7,
                        Album = "Midnight on Frenchmen Street",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2009, 6, 18),
                        Award = "Nominated",
                        Duration = 28,
                        Tracks = 5,
                        Rating = 4,
                        Format = "Digital",
                        Price = 6.99,
                        Sold = 22300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 1, Number = 1, Title = "Mirrors for Hana", Composer = "Traditional, arr. L. Marlowe", Type = "Instrumental", Duration = 341, Recorded = new DateTime(2008, 11, 24), Popularity = 69, Plays = 1781882, Rating = 4, Likes = 4800 },
                            new JazzSong() { ID = 2, Number = 2, Title = "The Restless Alley", Composer = "Lena Marlowe", Type = "Vocal", Duration = 263, Recorded = new DateTime(2008, 11, 24), Popularity = 54, Plays = 1391252, Rating = 4, Likes = 4000 },
                            new JazzSong() { ID = 3, Number = 3, Title = "Interlude for Ama", Composer = "Lena Marlowe", Type = "Vocal", Duration = 295, Recorded = new DateTime(2008, 11, 25), Popularity = 65, Plays = 1683713, Rating = 5, Likes = 3200 },
                            new JazzSong() { ID = 4, Number = 4, Title = "Crooked Sunrise", Composer = "Lena Marlowe", Type = "Vocal", Duration = 331, Recorded = new DateTime(2008, 11, 25), Popularity = 100, Plays = 2578347, Rating = 4.5, Likes = 6200 },
                            new JazzSong() { ID = 5, Number = 5, Title = "Painted Promenade", Composer = "Lena Marlowe", Type = "Vocal", Duration = 469, Recorded = new DateTime(2008, 11, 26), Popularity = 94, Plays = 2432250, Rating = 4, Likes = 7200 }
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
                        ID = 8,
                        Album = "Harbor Lights at Dawn",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.HarborLightsAtDawn,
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
                            new JazzSong() { ID = 38, Number = 1, Title = "Hollow Serenade", Composer = "Amara Okafor", Type = "Instrumental", Duration = 493, Recorded = new DateTime(2023, 7, 12), Popularity = 100, Plays = 1987363, Rating = 3, Likes = 5900 },
                            new JazzSong() { ID = 39, Number = 2, Title = "Sleepless Rain", Composer = "Amara Okafor", Type = "Instrumental", Duration = 613, Recorded = new DateTime(2023, 7, 12), Popularity = 35, Plays = 695861, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 40, Number = 3, Title = "Second Ferry", Composer = "Amara Okafor", Type = "Instrumental", Duration = 753, Recorded = new DateTime(2023, 7, 13), Popularity = 60, Plays = 1198005, Rating = 3.5, Likes = 2900 },
                            new JazzSong() { ID = 41, Number = 4, Title = "Rain at Sundown", Composer = "Amara Okafor", Type = "Instrumental", Duration = 621, Recorded = new DateTime(2023, 7, 13), Popularity = 95, Plays = 1889905, Rating = 4.5, Likes = 5200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 9,
                        Album = "The Quiet Hours",
                        Label = "Northlight Jazz",
                        Cover = JazzCatalogueImages.TheQuietHours,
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
                            new JazzSong() { ID = 42, Number = 1, Title = "Gentle Garden", Composer = "Amara Okafor", Type = "Instrumental", Duration = 488, Recorded = new DateTime(2015, 9, 16), Popularity = 100, Plays = 10555762, Rating = 4.5, Likes = 27400 },
                            new JazzSong() { ID = 43, Number = 2, Title = "The Easy Window", Composer = "Amara Okafor", Type = "Instrumental", Duration = 292, Recorded = new DateTime(2015, 9, 16), Popularity = 59, Plays = 6239392, Rating = 3, Likes = 11900 },
                            new JazzSong() { ID = 44, Number = 3, Title = "Garden for Ines", Composer = "Amara Okafor", Type = "Instrumental", Duration = 294, Recorded = new DateTime(2015, 9, 17), Popularity = 67, Plays = 7049028, Rating = 4.5, Likes = 13300 },
                            new JazzSong() { ID = 45, Number = 4, Title = "Silver Groove", Composer = "A. Okafor, M. Laurent", Type = "Instrumental", Duration = 351, Recorded = new DateTime(2015, 9, 17), Popularity = 39, Plays = 4065727, Rating = 4, Likes = 12600 },
                            new JazzSong() { ID = 46, Number = 5, Title = "Dusty Footprints", Composer = "Amara Okafor", Type = "Instrumental", Duration = 621, Recorded = new DateTime(2015, 9, 18), Popularity = 38, Plays = 3976769, Rating = 5, Likes = 8200 },
                            new JazzSong() { ID = 47, Number = 6, Title = "The Crimson Avenue", Composer = "A. Okafor, M. Laurent", Type = "Vocal", Duration = 323, Recorded = new DateTime(2015, 9, 18), Popularity = 25, Plays = 2659049, Rating = 5, Likes = 5800 },
                            new JazzSong() { ID = 48, Number = 7, Title = "Morning at Twilight", Composer = "Amara Okafor", Type = "Vocal", Duration = 475, Recorded = new DateTime(2015, 9, 19), Popularity = 24, Plays = 2484614, Rating = 4, Likes = 6600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 10,
                        Album = "Second Line Sketches",
                        Label = "Lantern Street Records",
                        Cover = JazzCatalogueImages.SecondLineSketches,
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
                            new JazzSong() { ID = 49, Number = 1, Title = "Parade Rest", Composer = "Amara Okafor", Type = "Instrumental", Duration = 372, Recorded = new DateTime(2020, 2, 10), Popularity = 65, Plays = 3845210, Rating = 4, Likes = 9600 },
                            new JazzSong() { ID = 50, Number = 2, Title = "Second Line Sketches", Composer = "Amara Okafor", Type = "Instrumental", Duration = 465, Recorded = new DateTime(2020, 2, 10), Popularity = 100, Plays = 5902664, Rating = 5, Likes = 18200 },
                            new JazzSong() { ID = 51, Number = 3, Title = "Lagos to Tremé", Composer = "A. Okafor, D. Reyes", Type = "Vocal", Duration = 338, Recorded = new DateTime(2020, 2, 11), Popularity = 47, Plays = 2764918, Rating = 4.5, Likes = 8400 },
                            new JazzSong() { ID = 52, Number = 4, Title = "Umbrella Dance", Composer = "Amara Okafor", Type = "Instrumental", Duration = 484, Recorded = new DateTime(2020, 2, 11), Popularity = 66, Plays = 3874318, Rating = 4, Likes = 10100 },
                            new JazzSong() { ID = 53, Number = 5, Title = "Handkerchief Waltz", Composer = "A. Okafor, D. Reyes", Type = "Vocal", Duration = 291, Recorded = new DateTime(2020, 2, 12), Popularity = 36, Plays = 2106733, Rating = 3.5, Likes = 5300 },
                            new JazzSong() { ID = 54, Number = 6, Title = "Rampart Street Rain", Composer = "Amara Okafor", Type = "Instrumental", Duration = 387, Recorded = new DateTime(2020, 2, 12), Popularity = 33, Plays = 1962507, Rating = 4, Likes = 4700 },
                            new JazzSong() { ID = 55, Number = 7, Title = "Brass at Midnight", Composer = "Traditional, arr. A. Okafor", Type = "Instrumental", Duration = 439, Recorded = new DateTime(2020, 2, 13), Popularity = 50, Plays = 2935871, Rating = 4, Likes = 7900 },
                            new JazzSong() { ID = 56, Number = 8, Title = "Last Call, First Light", Composer = "Amara Okafor", Type = "Vocal", Duration = 344, Recorded = new DateTime(2020, 2, 13), Popularity = 21, Plays = 1254380, Rating = 3, Likes = 2600 }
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
                AlbumCount = 12,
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
                        ID = 11,
                        Album = "Rooftop Serenades",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2026, 1, 12),
                        Award = "Grammy winner",
                        Duration = 29,
                        Tracks = 5,
                        Rating = 5,
                        Format = "LP, Digital",
                        Price = 5.99,
                        Sold = 32200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 122, Number = 1, Title = "Lazy Letters", Composer = "J. Moreau, D. Reyes", Type = "Instrumental", Duration = 323, Recorded = new DateTime(2025, 7, 9), Popularity = 59, Plays = 1634831, Rating = 4.5, Likes = 4900 },
                            new JazzSong() { ID = 123, Number = 2, Title = "Signal for Marigold", Composer = "J. Moreau, R. Silva", Type = "Instrumental", Duration = 433, Recorded = new DateTime(2025, 7, 9), Popularity = 78, Plays = 2157226, Rating = 3.5, Likes = 4500 },
                            new JazzSong() { ID = 124, Number = 3, Title = "Lazy Tide", Composer = "Julien Moreau", Type = "Instrumental", Duration = 405, Recorded = new DateTime(2025, 7, 10), Popularity = 79, Plays = 2204083, Rating = 3.5, Likes = 4100 },
                            new JazzSong() { ID = 125, Number = 4, Title = "The Amber Lanterns", Composer = "Julien Moreau", Type = "Instrumental", Duration = 321, Recorded = new DateTime(2025, 7, 10), Popularity = 100, Plays = 2774109, Rating = 5, Likes = 7600 },
                            new JazzSong() { ID = 126, Number = 5, Title = "The Hollow Sunrise", Composer = "J. Moreau, K. Sato", Type = "Instrumental", Duration = 247, Recorded = new DateTime(2025, 7, 11), Popularity = 67, Plays = 1870880, Rating = 5, Likes = 4300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 12,
                        Album = "Pastel Skies",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2023, 6, 19),
                        Award = "Nominated",
                        Duration = 32,
                        Tracks = 6,
                        Rating = 4,
                        Format = "Digital",
                        Price = 8.99,
                        Sold = 46800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 116, Number = 1, Title = "Crimson Stroll", Composer = "J. Moreau, P. Ortiz", Type = "Instrumental", Duration = 242, Recorded = new DateTime(2022, 11, 11), Popularity = 39, Plays = 2874675, Rating = 4.5, Likes = 7200 },
                            new JazzSong() { ID = 117, Number = 2, Title = "Amber Reverie", Composer = "Julien Moreau", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2022, 11, 11), Popularity = 100, Plays = 7323998, Rating = 4, Likes = 20700 },
                            new JazzSong() { ID = 118, Number = 3, Title = "Quiet Window", Composer = "J. Moreau, E. Lund", Type = "Instrumental", Duration = 305, Recorded = new DateTime(2022, 11, 12), Popularity = 38, Plays = 2806634, Rating = 4.5, Likes = 6600 },
                            new JazzSong() { ID = 119, Number = 4, Title = "Blues for Hana", Composer = "Julien Moreau", Type = "Instrumental", Duration = 478, Recorded = new DateTime(2022, 11, 12), Popularity = 42, Plays = 3079756, Rating = 3.5, Likes = 6500 },
                            new JazzSong() { ID = 120, Number = 5, Title = "Distant Streetcar", Composer = "Julien Moreau", Type = "Instrumental", Duration = 249, Recorded = new DateTime(2022, 11, 13), Popularity = 82, Plays = 5999577, Rating = 4.5, Likes = 16700 },
                            new JazzSong() { ID = 121, Number = 6, Title = "Riverside for Lucia", Composer = "Julien Moreau", Type = "Instrumental", Duration = 301, Recorded = new DateTime(2022, 11, 13), Popularity = 66, Plays = 4817429, Rating = 5, Likes = 10600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 13,
                        Album = "Open Windows",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2021, 7, 27),
                        Award = "Grammy winner",
                        Duration = 25,
                        Tracks = 4,
                        Rating = 5,
                        Format = "CD, Digital",
                        Price = 11.99,
                        Sold = 7500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 112, Number = 1, Title = "Harbor for Lucia", Composer = "Traditional, arr. J. Moreau", Type = "Instrumental", Duration = 447, Recorded = new DateTime(2020, 11, 6), Popularity = 76, Plays = 937140, Rating = 4, Likes = 2400 },
                            new JazzSong() { ID = 113, Number = 2, Title = "Shadows for Lucia", Composer = "Julien Moreau", Type = "Instrumental", Duration = 461, Recorded = new DateTime(2020, 11, 6), Popularity = 100, Plays = 1225735, Rating = 3.5, Likes = 3800 },
                            new JazzSong() { ID = 114, Number = 3, Title = "Alley at Dawn", Composer = "Julien Moreau", Type = "Instrumental", Duration = 338, Recorded = new DateTime(2020, 11, 7), Popularity = 36, Plays = 439348, Rating = 4, Likes = 1100 },
                            new JazzSong() { ID = 115, Number = 4, Title = "Rusty Corners", Composer = "Julien Moreau", Type = "Instrumental", Duration = 241, Recorded = new DateTime(2020, 11, 7), Popularity = 63, Plays = 769608, Rating = 4.5, Likes = 1900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 14,
                        Album = "Silk Corridors",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2018, 12, 23),
                        Award = "Nominated",
                        Duration = 39,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "LP, Digital",
                        Price = 5.99,
                        Sold = 40600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 105, Number = 1, Title = "Crossing for Rosa", Composer = "Julien Moreau", Type = "Instrumental", Duration = 278, Recorded = new DateTime(2018, 6, 18), Popularity = 39, Plays = 1488817, Rating = 4, Likes = 2900 },
                            new JazzSong() { ID = 106, Number = 2, Title = "Hollow Serenade", Composer = "J. Moreau, N. Haddad", Type = "Instrumental", Duration = 334, Recorded = new DateTime(2018, 6, 18), Popularity = 68, Plays = 2616657, Rating = 5, Likes = 6900 },
                            new JazzSong() { ID = 107, Number = 3, Title = "Serenade at Twilight", Composer = "Julien Moreau", Type = "Instrumental", Duration = 311, Recorded = new DateTime(2018, 6, 19), Popularity = 100, Plays = 3828570, Rating = 3, Likes = 8500 },
                            new JazzSong() { ID = 108, Number = 4, Title = "Tide for Mabel", Composer = "Julien Moreau", Type = "Instrumental", Duration = 235, Recorded = new DateTime(2018, 6, 19), Popularity = 96, Plays = 3683832, Rating = 3.5, Likes = 10600 },
                            new JazzSong() { ID = 109, Number = 5, Title = "Restless Blues", Composer = "Julien Moreau", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2018, 6, 20), Popularity = 26, Plays = 1005053, Rating = 4, Likes = 2400 },
                            new JazzSong() { ID = 110, Number = 6, Title = "Silver Mirrors", Composer = "Julien Moreau", Type = "Instrumental", Duration = 406, Recorded = new DateTime(2018, 6, 20), Popularity = 53, Plays = 2021062, Rating = 3.5, Likes = 4300 },
                            new JazzSong() { ID = 111, Number = 7, Title = "Silver Sunrise", Composer = "Julien Moreau", Type = "Instrumental", Duration = 464, Recorded = new DateTime(2018, 6, 21), Popularity = 51, Plays = 1970902, Rating = 4.5, Likes = 4500 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 15,
                        Album = "Winter Trio",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2016, 12, 8),
                        Award = "Nominated",
                        Duration = 37,
                        Tracks = 6,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 20200,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 99, Number = 1, Title = "Interlude at Sundown", Composer = "J. Moreau, J. Banda", Type = "Instrumental", Duration = 441, Recorded = new DateTime(2016, 6, 4), Popularity = 43, Plays = 661317, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 100, Number = 2, Title = "Mirrors for Hana", Composer = "Traditional, arr. J. Moreau", Type = "Instrumental", Duration = 451, Recorded = new DateTime(2016, 6, 4), Popularity = 95, Plays = 1450522, Rating = 3.5, Likes = 4500 },
                            new JazzSong() { ID = 101, Number = 3, Title = "Alley at Noon", Composer = "Traditional, arr. J. Moreau", Type = "Instrumental", Duration = 374, Recorded = new DateTime(2016, 6, 5), Popularity = 87, Plays = 1332446, Rating = 4.5, Likes = 3200 },
                            new JazzSong() { ID = 102, Number = 4, Title = "Indigo Detour", Composer = "Julien Moreau", Type = "Instrumental", Duration = 212, Recorded = new DateTime(2016, 6, 5), Popularity = 31, Plays = 472585, Rating = 4.5, Likes = 990 },
                            new JazzSong() { ID = 103, Number = 5, Title = "Embers for Rosa", Composer = "Julien Moreau", Type = "Instrumental", Duration = 266, Recorded = new DateTime(2016, 6, 6), Popularity = 100, Plays = 1534598, Rating = 4.5, Likes = 3100 },
                            new JazzSong() { ID = 104, Number = 6, Title = "Crossing at Last Call", Composer = "Julien Moreau", Type = "Vocal", Duration = 490, Recorded = new DateTime(2016, 6, 6), Popularity = 92, Plays = 1408470, Rating = 3, Likes = 2800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 16,
                        Album = "Monochrome",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2013, 2, 4),
                        Award = "Grammy winner",
                        Duration = 46,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 6.99,
                        Sold = 41600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 92, Number = 1, Title = "Garden at Dawn", Composer = "Julien Moreau", Type = "Vocal", Duration = 479, Recorded = new DateTime(2012, 5, 17), Popularity = 34, Plays = 1535210, Rating = 5, Likes = 3400 },
                            new JazzSong() { ID = 93, Number = 2, Title = "Promenade for Kofi", Composer = "Julien Moreau", Type = "Vocal", Duration = 443, Recorded = new DateTime(2012, 5, 17), Popularity = 87, Plays = 3907167, Rating = 4.5, Likes = 11100 },
                            new JazzSong() { ID = 94, Number = 3, Title = "Second Echoes", Composer = "Julien Moreau", Type = "Instrumental", Duration = 264, Recorded = new DateTime(2012, 5, 18), Popularity = 30, Plays = 1366770, Rating = 4, Likes = 4100 },
                            new JazzSong() { ID = 95, Number = 4, Title = "The Restless Riverside", Composer = "Julien Moreau", Type = "Instrumental", Duration = 451, Recorded = new DateTime(2012, 5, 18), Popularity = 35, Plays = 1555332, Rating = 3.5, Likes = 4400 },
                            new JazzSong() { ID = 96, Number = 5, Title = "Rooftops at Noon", Composer = "Julien Moreau", Type = "Instrumental", Duration = 456, Recorded = new DateTime(2012, 5, 19), Popularity = 77, Plays = 3474926, Rating = 5, Likes = 10300 },
                            new JazzSong() { ID = 97, Number = 6, Title = "Bright Streetcar", Composer = "Traditional, arr. J. Moreau", Type = "Instrumental", Duration = 460, Recorded = new DateTime(2012, 5, 19), Popularity = 100, Plays = 4488290, Rating = 4, Likes = 8900 },
                            new JazzSong() { ID = 98, Number = 7, Title = "Serenade at Dawn", Composer = "Julien Moreau", Type = "Instrumental", Duration = 236, Recorded = new DateTime(2012, 5, 20), Popularity = 39, Plays = 1742350, Rating = 4, Likes = 3800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 17,
                        Album = "Seine at Dusk",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2011, 7, 11),
                        Award = "Nominated",
                        Duration = 53,
                        Tracks = 7,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 25600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 85, Number = 1, Title = "Bright Footprints", Composer = "J. Moreau, L. Novak", Type = "Instrumental", Duration = 443, Recorded = new DateTime(2010, 11, 6), Popularity = 26, Plays = 817498, Rating = 5, Likes = 1700 },
                            new JazzSong() { ID = 86, Number = 2, Title = "Signal at Midnight", Composer = "Julien Moreau", Type = "Instrumental", Duration = 415, Recorded = new DateTime(2010, 11, 6), Popularity = 29, Plays = 905167, Rating = 3.5, Likes = 2700 },
                            new JazzSong() { ID = 87, Number = 3, Title = "Window at Midnight", Composer = "Julien Moreau", Type = "Instrumental", Duration = 496, Recorded = new DateTime(2010, 11, 7), Popularity = 100, Plays = 3164353, Rating = 4, Likes = 7300 },
                            new JazzSong() { ID = 88, Number = 4, Title = "Easy Rooftops", Composer = "Julien Moreau", Type = "Instrumental", Duration = 508, Recorded = new DateTime(2010, 11, 7), Popularity = 45, Plays = 1418020, Rating = 4.5, Likes = 4200 },
                            new JazzSong() { ID = 89, Number = 5, Title = "Dusty Riverside", Composer = "J. Moreau, K. Sato", Type = "Instrumental", Duration = 503, Recorded = new DateTime(2010, 11, 8), Popularity = 40, Plays = 1266880, Rating = 5, Likes = 3200 },
                            new JazzSong() { ID = 90, Number = 6, Title = "Weightless Streetcar", Composer = "Julien Moreau", Type = "Instrumental", Duration = 382, Recorded = new DateTime(2010, 11, 8), Popularity = 78, Plays = 2459882, Rating = 4, Likes = 7100 },
                            new JazzSong() { ID = 91, Number = 7, Title = "Restless Mirrors", Composer = "Julien Moreau", Type = "Vocal", Duration = 413, Recorded = new DateTime(2010, 11, 9), Popularity = 91, Plays = 2879353, Rating = 4.5, Likes = 8400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 18,
                        Album = "Ink and Ivory",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2008, 10, 3),
                        Award = "Nominated",
                        Duration = 27,
                        Tracks = 5,
                        Rating = 4,
                        Format = "Digital",
                        Price = 10.99,
                        Sold = 42000,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 80, Number = 1, Title = "The Hollow Corners", Composer = "Julien Moreau", Type = "Vocal", Duration = 261, Recorded = new DateTime(2008, 1, 28), Popularity = 100, Plays = 8069315, Rating = 4.5, Likes = 15900 },
                            new JazzSong() { ID = 81, Number = 2, Title = "Rusty Garden", Composer = "Julien Moreau", Type = "Vocal", Duration = 389, Recorded = new DateTime(2008, 1, 28), Popularity = 25, Plays = 2023250, Rating = 4.5, Likes = 5300 },
                            new JazzSong() { ID = 82, Number = 3, Title = "Sleepless Streetcar", Composer = "Traditional, arr. J. Moreau", Type = "Vocal", Duration = 245, Recorded = new DateTime(2008, 1, 29), Popularity = 31, Plays = 2503968, Rating = 5, Likes = 7300 },
                            new JazzSong() { ID = 83, Number = 4, Title = "Smoky Streetcar", Composer = "Julien Moreau", Type = "Instrumental", Duration = 495, Recorded = new DateTime(2008, 1, 29), Popularity = 38, Plays = 3084381, Rating = 3, Likes = 8500 },
                            new JazzSong() { ID = 84, Number = 5, Title = "Indigo Bridge", Composer = "Julien Moreau", Type = "Instrumental", Duration = 236, Recorded = new DateTime(2008, 1, 30), Popularity = 76, Plays = 6125913, Rating = 4, Likes = 16400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 19,
                        Album = "Café Lumière",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2006, 8, 10),
                        Award = "Nominated",
                        Duration = 40,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 27900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 73, Number = 1, Title = "Little Waltz", Composer = "Julien Moreau", Type = "Instrumental", Duration = 222, Recorded = new DateTime(2005, 12, 7), Popularity = 54, Plays = 2739018, Rating = 3.5, Likes = 6900 },
                            new JazzSong() { ID = 74, Number = 2, Title = "Easy Rooftops", Composer = "J. Moreau, N. Haddad", Type = "Instrumental", Duration = 258, Recorded = new DateTime(2005, 12, 7), Popularity = 100, Plays = 5065723, Rating = 3.5, Likes = 9700 },
                            new JazzSong() { ID = 75, Number = 3, Title = "Midnight Alley", Composer = "Julien Moreau", Type = "Instrumental", Duration = 297, Recorded = new DateTime(2005, 12, 8), Popularity = 49, Plays = 2492327, Rating = 4.5, Likes = 5600 },
                            new JazzSong() { ID = 76, Number = 4, Title = "Midnight Avenue", Composer = "J. Moreau, D. Reyes", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2005, 12, 8), Popularity = 22, Plays = 1111327, Rating = 3, Likes = 3100 },
                            new JazzSong() { ID = 77, Number = 5, Title = "Dusty Bridge", Composer = "Julien Moreau", Type = "Instrumental", Duration = 464, Recorded = new DateTime(2005, 12, 9), Popularity = 42, Plays = 2152828, Rating = 4.5, Likes = 6800 },
                            new JazzSong() { ID = 78, Number = 6, Title = "Alley at Dusk", Composer = "Julien Moreau", Type = "Vocal", Duration = 342, Recorded = new DateTime(2005, 12, 9), Popularity = 67, Plays = 3369264, Rating = 3, Likes = 6400 },
                            new JazzSong() { ID = 79, Number = 7, Title = "The Faded Riverside", Composer = "Julien Moreau", Type = "Instrumental", Duration = 500, Recorded = new DateTime(2005, 12, 10), Popularity = 21, Plays = 1072210, Rating = 5, Likes = 2600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 20,
                        Album = "Small Hours",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2003, 2, 28),
                        Award = "Grammy winner",
                        Duration = 44,
                        Tracks = 7,
                        Rating = 5,
                        Format = "Digital",
                        Price = 10.99,
                        Sold = 40200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 66, Number = 1, Title = "Midnight Window", Composer = "Julien Moreau", Type = "Instrumental", Duration = 261, Recorded = new DateTime(2002, 8, 5), Popularity = 49, Plays = 3034527, Rating = 4, Likes = 9300 },
                            new JazzSong() { ID = 67, Number = 2, Title = "Carousel at Dawn", Composer = "J. Moreau, L. Novak", Type = "Instrumental", Duration = 375, Recorded = new DateTime(2002, 8, 5), Popularity = 54, Plays = 3317241, Rating = 4.5, Likes = 6600 },
                            new JazzSong() { ID = 68, Number = 3, Title = "Tender Shadows", Composer = "Julien Moreau", Type = "Instrumental", Duration = 278, Recorded = new DateTime(2002, 8, 6), Popularity = 92, Plays = 5709698, Rating = 3.5, Likes = 15900 },
                            new JazzSong() { ID = 69, Number = 4, Title = "Smoky Interlude", Composer = "Julien Moreau", Type = "Instrumental", Duration = 404, Recorded = new DateTime(2002, 8, 6), Popularity = 69, Plays = 4241358, Rating = 4, Likes = 9700 },
                            new JazzSong() { ID = 70, Number = 5, Title = "Harbor at Sundown", Composer = "J. Moreau, J. Banda", Type = "Instrumental", Duration = 430, Recorded = new DateTime(2002, 8, 7), Popularity = 100, Plays = 6175031, Rating = 4, Likes = 19300 },
                            new JazzSong() { ID = 71, Number = 6, Title = "Restless Shadows", Composer = "Julien Moreau", Type = "Instrumental", Duration = 432, Recorded = new DateTime(2002, 8, 7), Popularity = 79, Plays = 4867347, Rating = 5, Likes = 11900 },
                            new JazzSong() { ID = 72, Number = 7, Title = "Hidden Lighthouse", Composer = "Julien Moreau", Type = "Instrumental", Duration = 465, Recorded = new DateTime(2002, 8, 8), Popularity = 84, Plays = 5215970, Rating = 4, Likes = 11500 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 21,
                        Album = "Blue Notebook",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2001, 12, 6),
                        Award = "Nominated",
                        Duration = 34,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, Digital",
                        Price = 7.99,
                        Sold = 27900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 61, Number = 1, Title = "Rain for Rosa", Composer = "Julien Moreau", Type = "Instrumental", Duration = 478, Recorded = new DateTime(2001, 4, 24), Popularity = 37, Plays = 1207728, Rating = 4, Likes = 3800 },
                            new JazzSong() { ID = 62, Number = 2, Title = "Hidden Lanterns", Composer = "Julien Moreau", Type = "Instrumental", Duration = 448, Recorded = new DateTime(2001, 4, 24), Popularity = 100, Plays = 3283091, Rating = 3.5, Likes = 6500 },
                            new JazzSong() { ID = 63, Number = 3, Title = "Gentle Streetcar", Composer = "Julien Moreau", Type = "Instrumental", Duration = 287, Recorded = new DateTime(2001, 4, 25), Popularity = 48, Plays = 1580723, Rating = 4, Likes = 4800 },
                            new JazzSong() { ID = 64, Number = 4, Title = "Tender Lanterns", Composer = "Traditional, arr. J. Moreau", Type = "Vocal", Duration = 504, Recorded = new DateTime(2001, 4, 25), Popularity = 46, Plays = 1525383, Rating = 4.5, Likes = 2700 },
                            new JazzSong() { ID = 65, Number = 5, Title = "Tide for Lucia", Composer = "Julien Moreau", Type = "Instrumental", Duration = 308, Recorded = new DateTime(2001, 4, 26), Popularity = 37, Plays = 1204402, Rating = 5, Likes = 2200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 22,
                        Album = "Rue Mouffetard",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(1998, 5, 6),
                        Award = null,
                        Duration = 25,
                        Tracks = 4,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 28200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 57, Number = 1, Title = "Crossing at Midnight", Composer = "Julien Moreau", Type = "Instrumental", Duration = 290, Recorded = new DateTime(1997, 8, 9), Popularity = 44, Plays = 2158752, Rating = 3.5, Likes = 6100 },
                            new JazzSong() { ID = 58, Number = 2, Title = "Detour at Midnight", Composer = "Julien Moreau", Type = "Vocal", Duration = 498, Recorded = new DateTime(1997, 8, 9), Popularity = 73, Plays = 3600274, Rating = 4.5, Likes = 7100 },
                            new JazzSong() { ID = 59, Number = 3, Title = "Bright Daydream", Composer = "Julien Moreau", Type = "Vocal", Duration = 413, Recorded = new DateTime(1997, 8, 10), Popularity = 28, Plays = 1397864, Rating = 3.5, Likes = 3900 },
                            new JazzSong() { ID = 60, Number = 4, Title = "Window at Last Call", Composer = "J. Moreau, P. Ortiz", Type = "Instrumental", Duration = 284, Recorded = new DateTime(1997, 8, 10), Popularity = 100, Plays = 4934118, Rating = 4, Likes = 15200 }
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
                AlbumCount = 4,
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
                        ID = 23,
                        Album = "Garden of Strings",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2026, 7, 27),
                        Award = null,
                        Duration = 32,
                        Tracks = 6,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 9.99,
                        Sold = 6300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 143, Number = 1, Title = "Dusty Daydream", Composer = "Sofia Almeida", Type = "Vocal", Duration = 259, Recorded = new DateTime(2025, 12, 21), Popularity = 79, Plays = 582285, Rating = 3.5, Likes = 1700 },
                            new JazzSong() { ID = 144, Number = 2, Title = "Wandering Lullaby", Composer = "Sofia Almeida", Type = "Vocal", Duration = 269, Recorded = new DateTime(2025, 12, 21), Popularity = 49, Plays = 360127, Rating = 3.5, Likes = 750 },
                            new JazzSong() { ID = 145, Number = 3, Title = "Golden Stroll", Composer = "S. Almeida, N. Haddad", Type = "Instrumental", Duration = 448, Recorded = new DateTime(2025, 12, 22), Popularity = 100, Plays = 740209, Rating = 3, Likes = 2300 },
                            new JazzSong() { ID = 146, Number = 4, Title = "Faded Waltz", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 330, Recorded = new DateTime(2025, 12, 22), Popularity = 33, Plays = 246548, Rating = 5, Likes = 520 },
                            new JazzSong() { ID = 147, Number = 5, Title = "Blue Groove", Composer = "Traditional, arr. S. Almeida", Type = "Instrumental", Duration = 265, Recorded = new DateTime(2025, 12, 23), Popularity = 83, Plays = 616818, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 148, Number = 6, Title = "Velvet Rain", Composer = "Sofia Almeida", Type = "Vocal", Duration = 354, Recorded = new DateTime(2025, 12, 23), Popularity = 61, Plays = 454161, Rating = 5, Likes = 1300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 24,
                        Album = "Coastal Road",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2022, 11, 7),
                        Award = null,
                        Duration = 45,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "Digital",
                        Price = 9.99,
                        Sold = 18300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 136, Number = 1, Title = "Little Tide", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 231, Recorded = new DateTime(2022, 3, 4), Popularity = 67, Plays = 1993036, Rating = 3, Likes = 6000 },
                            new JazzSong() { ID = 137, Number = 2, Title = "Midnight Crossing", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 489, Recorded = new DateTime(2022, 3, 4), Popularity = 77, Plays = 2287957, Rating = 4.5, Likes = 4300 },
                            new JazzSong() { ID = 138, Number = 3, Title = "Ferry at Sundown", Composer = "Traditional, arr. S. Almeida", Type = "Instrumental", Duration = 410, Recorded = new DateTime(2022, 3, 5), Popularity = 37, Plays = 1087302, Rating = 4.5, Likes = 2400 },
                            new JazzSong() { ID = 139, Number = 4, Title = "Easy Corners", Composer = "Sofia Almeida", Type = "Vocal", Duration = 485, Recorded = new DateTime(2022, 3, 5), Popularity = 100, Plays = 2958809, Rating = 3.5, Likes = 8000 },
                            new JazzSong() { ID = 140, Number = 5, Title = "Lanterns for Josephine", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 284, Recorded = new DateTime(2022, 3, 6), Popularity = 54, Plays = 1590712, Rating = 4, Likes = 3100 },
                            new JazzSong() { ID = 141, Number = 6, Title = "Midnight Carousel", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 446, Recorded = new DateTime(2022, 3, 6), Popularity = 81, Plays = 2385421, Rating = 4.5, Likes = 7500 },
                            new JazzSong() { ID = 142, Number = 7, Title = "Electric Lanterns", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 363, Recorded = new DateTime(2022, 3, 7), Popularity = 68, Plays = 2022509, Rating = 5, Likes = 4700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 25,
                        Album = "Bossa for Two",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2019, 11, 11),
                        Award = "Nominated",
                        Duration = 31,
                        Tracks = 5,
                        Rating = 5,
                        Format = "Digital",
                        Price = 11.99,
                        Sold = 28000,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 131, Number = 1, Title = "The Sleepless Lullaby", Composer = "S. Almeida, J. Banda", Type = "Instrumental", Duration = 356, Recorded = new DateTime(2019, 2, 23), Popularity = 24, Plays = 959660, Rating = 3.5, Likes = 2600 },
                            new JazzSong() { ID = 132, Number = 2, Title = "Embers at Daybreak", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 451, Recorded = new DateTime(2019, 2, 23), Popularity = 60, Plays = 2337372, Rating = 4.5, Likes = 6200 },
                            new JazzSong() { ID = 133, Number = 3, Title = "Sleepless Groove", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 379, Recorded = new DateTime(2019, 2, 24), Popularity = 75, Plays = 2950025, Rating = 3, Likes = 9000 },
                            new JazzSong() { ID = 134, Number = 4, Title = "Easy Promenade", Composer = "S. Almeida, L. Novak", Type = "Instrumental", Duration = 312, Recorded = new DateTime(2019, 2, 24), Popularity = 42, Plays = 1654047, Rating = 4, Likes = 4800 },
                            new JazzSong() { ID = 135, Number = 5, Title = "Tender Lighthouse", Composer = "Traditional, arr. S. Almeida", Type = "Instrumental", Duration = 359, Recorded = new DateTime(2019, 2, 25), Popularity = 100, Plays = 3927540, Rating = 3.5, Likes = 8100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 26,
                        Album = "Samba de Domingo",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2015, 6, 25),
                        Award = "Nominated",
                        Duration = 20,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 24500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 127, Number = 1, Title = "Easy Alley", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2014, 10, 22), Popularity = 100, Plays = 3148784, Rating = 5, Likes = 7200 },
                            new JazzSong() { ID = 128, Number = 2, Title = "Crooked Streetcar", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 399, Recorded = new DateTime(2014, 10, 22), Popularity = 87, Plays = 2749182, Rating = 4, Likes = 8100 },
                            new JazzSong() { ID = 129, Number = 3, Title = "Velvet Waltz", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 335, Recorded = new DateTime(2014, 10, 23), Popularity = 32, Plays = 1002980, Rating = 5, Likes = 3100 },
                            new JazzSong() { ID = 130, Number = 4, Title = "Smoky Morning", Composer = "Sofia Almeida", Type = "Instrumental", Duration = 238, Recorded = new DateTime(2014, 10, 23), Popularity = 87, Plays = 2723895, Rating = 3.5, Likes = 8700 }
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
                AlbumCount = 8,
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
                        ID = 27,
                        Album = "Fault Lines",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2026, 5, 23),
                        Award = null,
                        Duration = 45,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 12600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 189, Number = 1, Title = "Hidden Ferry", Composer = "Kenji Morita", Type = "Instrumental", Duration = 458, Recorded = new DateTime(2025, 9, 13), Popularity = 26, Plays = 335612, Rating = 3.5, Likes = 610 },
                            new JazzSong() { ID = 190, Number = 2, Title = "Waltz at Dawn", Composer = "Kenji Morita", Type = "Instrumental", Duration = 313, Recorded = new DateTime(2025, 9, 13), Popularity = 62, Plays = 813316, Rating = 3, Likes = 2600 },
                            new JazzSong() { ID = 191, Number = 3, Title = "Lazy Rooftops", Composer = "Kenji Morita", Type = "Vocal", Duration = 304, Recorded = new DateTime(2025, 9, 14), Popularity = 78, Plays = 1020460, Rating = 3.5, Likes = 2200 },
                            new JazzSong() { ID = 192, Number = 4, Title = "Silver Shadows", Composer = "K. Morita, N. Haddad", Type = "Instrumental", Duration = 432, Recorded = new DateTime(2025, 9, 14), Popularity = 74, Plays = 970690, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 193, Number = 5, Title = "Lullaby for Ama", Composer = "Kenji Morita", Type = "Instrumental", Duration = 413, Recorded = new DateTime(2025, 9, 15), Popularity = 100, Plays = 1308120, Rating = 4, Likes = 2900 },
                            new JazzSong() { ID = 194, Number = 6, Title = "Little Garden", Composer = "Kenji Morita", Type = "Instrumental", Duration = 476, Recorded = new DateTime(2025, 9, 15), Popularity = 21, Plays = 280107, Rating = 4, Likes = 810 },
                            new JazzSong() { ID = 195, Number = 7, Title = "The Easy Sunrise", Composer = "Kenji Morita", Type = "Instrumental", Duration = 307, Recorded = new DateTime(2025, 9, 16), Popularity = 55, Plays = 723220, Rating = 4.5, Likes = 1800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 28,
                        Album = "Steel and Spruce",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2023, 9, 26),
                        Award = null,
                        Duration = 44,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 14100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 182, Number = 1, Title = "Gentle Reverie", Composer = "Kenji Morita", Type = "Instrumental", Duration = 398, Recorded = new DateTime(2023, 2, 17), Popularity = 28, Plays = 732942, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 183, Number = 2, Title = "Easy Echoes", Composer = "Kenji Morita", Type = "Instrumental", Duration = 355, Recorded = new DateTime(2023, 2, 17), Popularity = 54, Plays = 1404919, Rating = 4, Likes = 4200 },
                            new JazzSong() { ID = 184, Number = 3, Title = "The Gentle Reverie", Composer = "Kenji Morita", Type = "Instrumental", Duration = 224, Recorded = new DateTime(2023, 2, 18), Popularity = 59, Plays = 1546734, Rating = 5, Likes = 4800 },
                            new JazzSong() { ID = 185, Number = 4, Title = "Easy Letters", Composer = "Kenji Morita", Type = "Instrumental", Duration = 394, Recorded = new DateTime(2023, 2, 18), Popularity = 100, Plays = 2620896, Rating = 4, Likes = 6800 },
                            new JazzSong() { ID = 186, Number = 5, Title = "Sleepless Steps", Composer = "Kenji Morita", Type = "Instrumental", Duration = 268, Recorded = new DateTime(2023, 2, 19), Popularity = 27, Plays = 708863, Rating = 4.5, Likes = 1700 },
                            new JazzSong() { ID = 187, Number = 6, Title = "Waltz at Dusk", Composer = "Kenji Morita", Type = "Vocal", Duration = 493, Recorded = new DateTime(2023, 2, 19), Popularity = 21, Plays = 553557, Rating = 4.5, Likes = 1600 },
                            new JazzSong() { ID = 188, Number = 7, Title = "Quiet Lullaby", Composer = "Kenji Morita", Type = "Vocal", Duration = 498, Recorded = new DateTime(2023, 2, 20), Popularity = 90, Plays = 2368222, Rating = 4, Likes = 5800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 29,
                        Album = "Cherry Rain",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2021, 4, 7),
                        Award = null,
                        Duration = 32,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 11.99,
                        Sold = 23400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 177, Number = 1, Title = "Dusty Bridge", Composer = "K. Morita, R. Silva", Type = "Instrumental", Duration = 484, Recorded = new DateTime(2020, 8, 24), Popularity = 87, Plays = 3270189, Rating = 4, Likes = 6800 },
                            new JazzSong() { ID = 178, Number = 2, Title = "Hidden Lullaby", Composer = "Kenji Morita", Type = "Vocal", Duration = 229, Recorded = new DateTime(2020, 8, 24), Popularity = 64, Plays = 2422941, Rating = 4, Likes = 6900 },
                            new JazzSong() { ID = 179, Number = 3, Title = "Painted Window", Composer = "Kenji Morita", Type = "Instrumental", Duration = 436, Recorded = new DateTime(2020, 8, 25), Popularity = 78, Plays = 2951173, Rating = 4.5, Likes = 7500 },
                            new JazzSong() { ID = 180, Number = 4, Title = "Rooftops at Twilight", Composer = "Kenji Morita", Type = "Instrumental", Duration = 357, Recorded = new DateTime(2020, 8, 25), Popularity = 26, Plays = 960622, Rating = 4.5, Likes = 2100 },
                            new JazzSong() { ID = 181, Number = 5, Title = "Lazy Stroll", Composer = "K. Morita, D. Reyes", Type = "Instrumental", Duration = 435, Recorded = new DateTime(2020, 8, 26), Popularity = 100, Plays = 3765714, Rating = 3.5, Likes = 7600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 30,
                        Album = "Pulse and Bow",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2018, 8, 7),
                        Award = null,
                        Duration = 29,
                        Tracks = 5,
                        Rating = 3,
                        Format = "LP, Digital",
                        Price = 5.99,
                        Sold = 7400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 172, Number = 1, Title = "Crooked Alley", Composer = "K. Morita, K. Sato", Type = "Instrumental", Duration = 439, Recorded = new DateTime(2018, 1, 22), Popularity = 89, Plays = 911249, Rating = 3.5, Likes = 2700 },
                            new JazzSong() { ID = 173, Number = 2, Title = "Embers for Theo", Composer = "K. Morita, E. Lund", Type = "Instrumental", Duration = 374, Recorded = new DateTime(2018, 1, 22), Popularity = 73, Plays = 745679, Rating = 4, Likes = 1400 },
                            new JazzSong() { ID = 174, Number = 3, Title = "Amber Embers", Composer = "K. Morita, K. Sato", Type = "Instrumental", Duration = 355, Recorded = new DateTime(2018, 1, 23), Popularity = 90, Plays = 926358, Rating = 5, Likes = 2700 },
                            new JazzSong() { ID = 175, Number = 4, Title = "Crossing at Last Call", Composer = "Kenji Morita", Type = "Instrumental", Duration = 279, Recorded = new DateTime(2018, 1, 23), Popularity = 63, Plays = 650651, Rating = 5, Likes = 1800 },
                            new JazzSong() { ID = 176, Number = 5, Title = "Painted Echoes", Composer = "K. Morita, J. Banda", Type = "Instrumental", Duration = 306, Recorded = new DateTime(2018, 1, 24), Popularity = 100, Plays = 1027195, Rating = 3.5, Likes = 3000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 31,
                        Album = "Spruce and Rosewood",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2015, 2, 24),
                        Award = "Nominated",
                        Duration = 47,
                        Tracks = 7,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 12.99,
                        Sold = 24800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 165, Number = 1, Title = "Mirrors at Twilight", Composer = "Kenji Morita", Type = "Instrumental", Duration = 400, Recorded = new DateTime(2014, 8, 18), Popularity = 100, Plays = 2496969, Rating = 4, Likes = 5600 },
                            new JazzSong() { ID = 166, Number = 2, Title = "The Midnight Alley", Composer = "K. Morita, K. Sato", Type = "Instrumental", Duration = 415, Recorded = new DateTime(2014, 8, 18), Popularity = 84, Plays = 2107616, Rating = 3.5, Likes = 5200 },
                            new JazzSong() { ID = 167, Number = 3, Title = "Second Ballad", Composer = "Kenji Morita", Type = "Instrumental", Duration = 243, Recorded = new DateTime(2014, 8, 19), Popularity = 78, Plays = 1951912, Rating = 4, Likes = 3700 },
                            new JazzSong() { ID = 168, Number = 4, Title = "Indigo Promenade", Composer = "Kenji Morita", Type = "Vocal", Duration = 418, Recorded = new DateTime(2014, 8, 19), Popularity = 46, Plays = 1158836, Rating = 4, Likes = 3400 },
                            new JazzSong() { ID = 169, Number = 5, Title = "Easy Lullaby", Composer = "Kenji Morita", Type = "Instrumental", Duration = 467, Recorded = new DateTime(2014, 8, 20), Popularity = 68, Plays = 1692421, Rating = 5, Likes = 5100 },
                            new JazzSong() { ID = 170, Number = 6, Title = "The Dusty Window", Composer = "Kenji Morita", Type = "Instrumental", Duration = 504, Recorded = new DateTime(2014, 8, 20), Popularity = 93, Plays = 2311390, Rating = 4.5, Likes = 5000 },
                            new JazzSong() { ID = 171, Number = 7, Title = "Interlude for Hana", Composer = "Kenji Morita", Type = "Instrumental", Duration = 358, Recorded = new DateTime(2014, 8, 21), Popularity = 97, Plays = 2415241, Rating = 4, Likes = 6700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 32,
                        Album = "Deep Low End",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2012, 8, 3),
                        Award = "Grammy winner",
                        Duration = 45,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 8.99,
                        Sold = 6700,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 158, Number = 1, Title = "Blue Shuffle", Composer = "Kenji Morita", Type = "Instrumental", Duration = 296, Recorded = new DateTime(2011, 12, 6), Popularity = 24, Plays = 271880, Rating = 4.5, Likes = 790 },
                            new JazzSong() { ID = 159, Number = 2, Title = "The Rusty Detour", Composer = "Kenji Morita", Type = "Instrumental", Duration = 417, Recorded = new DateTime(2011, 12, 6), Popularity = 33, Plays = 377033, Rating = 4.5, Likes = 770 },
                            new JazzSong() { ID = 160, Number = 3, Title = "Golden Garden", Composer = "Kenji Morita", Type = "Instrumental", Duration = 270, Recorded = new DateTime(2011, 12, 7), Popularity = 42, Plays = 479080, Rating = 3.5, Likes = 1000 },
                            new JazzSong() { ID = 161, Number = 4, Title = "Serenade at Sundown", Composer = "Kenji Morita", Type = "Instrumental", Duration = 405, Recorded = new DateTime(2011, 12, 7), Popularity = 79, Plays = 895449, Rating = 3, Likes = 1700 },
                            new JazzSong() { ID = 162, Number = 5, Title = "Mirrors for Josephine", Composer = "Kenji Morita", Type = "Vocal", Duration = 506, Recorded = new DateTime(2011, 12, 8), Popularity = 100, Plays = 1129268, Rating = 4, Likes = 3200 },
                            new JazzSong() { ID = 163, Number = 6, Title = "Shuffle at Noon", Composer = "K. Morita, P. Ortiz", Type = "Instrumental", Duration = 331, Recorded = new DateTime(2011, 12, 8), Popularity = 80, Plays = 902215, Rating = 3, Likes = 2400 },
                            new JazzSong() { ID = 164, Number = 7, Title = "Dusty Groove", Composer = "Kenji Morita", Type = "Instrumental", Duration = 470, Recorded = new DateTime(2011, 12, 9), Popularity = 75, Plays = 842579, Rating = 3, Likes = 1700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 33,
                        Album = "Kansai Blue",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2010, 11, 10),
                        Award = "Nominated",
                        Duration = 32,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "CD, Digital",
                        Price = 8.99,
                        Sold = 14300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 153, Number = 1, Title = "Second Window", Composer = "Kenji Morita", Type = "Instrumental", Duration = 274, Recorded = new DateTime(2010, 4, 4), Popularity = 81, Plays = 2186047, Rating = 3, Likes = 6900 },
                            new JazzSong() { ID = 154, Number = 2, Title = "Amber Harbor", Composer = "Traditional, arr. K. Morita", Type = "Instrumental", Duration = 223, Recorded = new DateTime(2010, 4, 4), Popularity = 73, Plays = 1990278, Rating = 3.5, Likes = 5600 },
                            new JazzSong() { ID = 155, Number = 3, Title = "Little Carousel", Composer = "Traditional, arr. K. Morita", Type = "Vocal", Duration = 500, Recorded = new DateTime(2010, 4, 5), Popularity = 93, Plays = 2521911, Rating = 4.5, Likes = 6500 },
                            new JazzSong() { ID = 156, Number = 4, Title = "Midnight Corners", Composer = "K. Morita, P. Ortiz", Type = "Instrumental", Duration = 453, Recorded = new DateTime(2010, 4, 5), Popularity = 41, Plays = 1109069, Rating = 3.5, Likes = 2800 },
                            new JazzSong() { ID = 157, Number = 5, Title = "Serenade for Mabel", Composer = "Kenji Morita", Type = "Instrumental", Duration = 478, Recorded = new DateTime(2010, 4, 6), Popularity = 100, Plays = 2707996, Rating = 3.5, Likes = 7300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 34,
                        Album = "Neon Tokyo Nights",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2007, 1, 13),
                        Award = null,
                        Duration = 20,
                        Tracks = 4,
                        Rating = 3,
                        Format = "Digital",
                        Price = 8.99,
                        Sold = 27300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 149, Number = 1, Title = "Quiet Stroll", Composer = "Traditional, arr. K. Morita", Type = "Instrumental", Duration = 344, Recorded = new DateTime(2006, 6, 15), Popularity = 51, Plays = 1346837, Rating = 4, Likes = 3200 },
                            new JazzSong() { ID = 150, Number = 2, Title = "The Quiet Groove", Composer = "Kenji Morita", Type = "Instrumental", Duration = 377, Recorded = new DateTime(2006, 6, 15), Popularity = 36, Plays = 938520, Rating = 4, Likes = 3000 },
                            new JazzSong() { ID = 151, Number = 3, Title = "Little Stroll", Composer = "Kenji Morita", Type = "Instrumental", Duration = 211, Recorded = new DateTime(2006, 6, 16), Popularity = 100, Plays = 2625474, Rating = 3.5, Likes = 5100 },
                            new JazzSong() { ID = 152, Number = 4, Title = "Little Lanterns", Composer = "Kenji Morita", Type = "Instrumental", Duration = 276, Recorded = new DateTime(2006, 6, 16), Popularity = 98, Plays = 2579055, Rating = 4, Likes = 6300 }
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
                        ID = 35,
                        Album = "Polder Groove",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2026, 2, 10),
                        Award = "Nominated",
                        Duration = 21,
                        Tracks = 4,
                        Rating = 5,
                        Format = "Digital",
                        Price = 9.99,
                        Sold = 17100,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 205, Number = 1, Title = "Daydream at Noon", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 261, Recorded = new DateTime(2025, 5, 31), Popularity = 37, Plays = 781688, Rating = 4.5, Likes = 1500 },
                            new JazzSong() { ID = 206, Number = 2, Title = "Crimson Lanterns", Composer = "N. Rahimi, S. Adeyemi", Type = "Instrumental", Duration = 372, Recorded = new DateTime(2025, 5, 31), Popularity = 25, Plays = 522445, Rating = 3.5, Likes = 1600 },
                            new JazzSong() { ID = 207, Number = 3, Title = "Lazy Footprints", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 406, Recorded = new DateTime(2025, 6, 1), Popularity = 38, Plays = 806792, Rating = 4, Likes = 2400 },
                            new JazzSong() { ID = 208, Number = 4, Title = "Alley at Dawn", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 216, Recorded = new DateTime(2025, 6, 1), Popularity = 100, Plays = 2099223, Rating = 3, Likes = 5200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 36,
                        Album = "Lowlands Rhythm",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2022, 6, 20),
                        Award = null,
                        Duration = 31,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 12500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 200, Number = 1, Title = "Weightless Reverie", Composer = "N. Rahimi, P. Ortiz", Type = "Instrumental", Duration = 244, Recorded = new DateTime(2021, 12, 1), Popularity = 67, Plays = 1164328, Rating = 4, Likes = 3200 },
                            new JazzSong() { ID = 201, Number = 2, Title = "The Second Waltz", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 361, Recorded = new DateTime(2021, 12, 1), Popularity = 80, Plays = 1397554, Rating = 3, Likes = 2800 },
                            new JazzSong() { ID = 202, Number = 3, Title = "The Little Ferry", Composer = "N. Rahimi, R. Silva", Type = "Vocal", Duration = 438, Recorded = new DateTime(2021, 12, 2), Popularity = 28, Plays = 478326, Rating = 3, Likes = 1100 },
                            new JazzSong() { ID = 203, Number = 4, Title = "Riverside for Rosa", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 361, Recorded = new DateTime(2021, 12, 2), Popularity = 40, Plays = 693365, Rating = 4.5, Likes = 2100 },
                            new JazzSong() { ID = 204, Number = 5, Title = "Hollow Detour", Composer = "Traditional, arr. N. Rahimi", Type = "Instrumental", Duration = 453, Recorded = new DateTime(2021, 12, 3), Popularity = 100, Plays = 1738921, Rating = 3.5, Likes = 4300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 37,
                        Album = "Harbor Drums",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2018, 12, 6),
                        Award = null,
                        Duration = 23,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 9600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 196, Number = 1, Title = "Midnight Signal", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 247, Recorded = new DateTime(2018, 3, 15), Popularity = 49, Plays = 429278, Rating = 4, Likes = 960 },
                            new JazzSong() { ID = 197, Number = 2, Title = "Rooftops at Last Call", Composer = "N. Rahimi, S. Adeyemi", Type = "Vocal", Duration = 485, Recorded = new DateTime(2018, 3, 15), Popularity = 100, Plays = 870143, Rating = 4, Likes = 2700 },
                            new JazzSong() { ID = 198, Number = 3, Title = "Letters for Theo", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 331, Recorded = new DateTime(2018, 3, 16), Popularity = 87, Plays = 759833, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 199, Number = 4, Title = "Easy Lanterns", Composer = "Nadia Rahimi", Type = "Instrumental", Duration = 330, Recorded = new DateTime(2018, 3, 16), Popularity = 53, Plays = 459052, Rating = 3.5, Likes = 1400 }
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
                AlbumCount = 10,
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
                        ID = 38,
                        Album = "Halcyon Mornings",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2026, 3, 23),
                        Award = null,
                        Duration = 20,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 15400,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 258, Number = 1, Title = "Stroll at Daybreak", Composer = "Elias Brandt", Type = "Vocal", Duration = 232, Recorded = new DateTime(2025, 9, 4), Popularity = 100, Plays = 1771754, Rating = 4, Likes = 3900 },
                            new JazzSong() { ID = 259, Number = 2, Title = "Groove at Daybreak", Composer = "Elias Brandt", Type = "Instrumental", Duration = 248, Recorded = new DateTime(2025, 9, 4), Popularity = 59, Plays = 1042748, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 260, Number = 3, Title = "Echoes at Midnight", Composer = "Elias Brandt", Type = "Instrumental", Duration = 237, Recorded = new DateTime(2025, 9, 5), Popularity = 28, Plays = 494551, Rating = 4.5, Likes = 1300 },
                            new JazzSong() { ID = 261, Number = 4, Title = "The Silver Mirrors", Composer = "E. Brandt, S. Adeyemi", Type = "Instrumental", Duration = 470, Recorded = new DateTime(2025, 9, 5), Popularity = 71, Plays = 1250106, Rating = 5, Likes = 2700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 39,
                        Album = "Long Shadows",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2023, 5, 28),
                        Award = "Grammy winner",
                        Duration = 30,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 8.99,
                        Sold = 13200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 253, Number = 1, Title = "Blue Daydream", Composer = "E. Brandt, L. Novak", Type = "Vocal", Duration = 351, Recorded = new DateTime(2022, 9, 13), Popularity = 87, Plays = 2389354, Rating = 4.5, Likes = 5700 },
                            new JazzSong() { ID = 254, Number = 2, Title = "Groove for Hana", Composer = "E. Brandt, N. Haddad", Type = "Instrumental", Duration = 377, Recorded = new DateTime(2022, 9, 13), Popularity = 26, Plays = 697577, Rating = 4, Likes = 2100 },
                            new JazzSong() { ID = 255, Number = 3, Title = "Hidden Footprints", Composer = "Elias Brandt", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2022, 9, 14), Popularity = 100, Plays = 2730725, Rating = 3, Likes = 7700 },
                            new JazzSong() { ID = 256, Number = 4, Title = "Golden Bridge", Composer = "Traditional, arr. E. Brandt", Type = "Instrumental", Duration = 419, Recorded = new DateTime(2022, 9, 14), Popularity = 52, Plays = 1433559, Rating = 5, Likes = 3200 },
                            new JazzSong() { ID = 257, Number = 5, Title = "The Indigo Riverside", Composer = "Elias Brandt", Type = "Instrumental", Duration = 423, Recorded = new DateTime(2022, 9, 15), Popularity = 97, Plays = 2643950, Rating = 4.5, Likes = 8000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 40,
                        Album = "Aurora Suite",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2020, 1, 24),
                        Award = "Nominated",
                        Duration = 28,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 10.99,
                        Sold = 12000,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 248, Number = 1, Title = "Lullaby at Noon", Composer = "Elias Brandt", Type = "Instrumental", Duration = 323, Recorded = new DateTime(2019, 6, 5), Popularity = 36, Plays = 425127, Rating = 3.5, Likes = 1000 },
                            new JazzSong() { ID = 249, Number = 2, Title = "Distant Lanterns", Composer = "Elias Brandt", Type = "Instrumental", Duration = 365, Recorded = new DateTime(2019, 6, 5), Popularity = 100, Plays = 1184894, Rating = 4.5, Likes = 3500 },
                            new JazzSong() { ID = 250, Number = 3, Title = "Velvet Tide", Composer = "Elias Brandt", Type = "Instrumental", Duration = 270, Recorded = new DateTime(2019, 6, 6), Popularity = 67, Plays = 795319, Rating = 5, Likes = 2300 },
                            new JazzSong() { ID = 251, Number = 4, Title = "Electric Alley", Composer = "Traditional, arr. E. Brandt", Type = "Instrumental", Duration = 465, Recorded = new DateTime(2019, 6, 6), Popularity = 78, Plays = 921556, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 252, Number = 5, Title = "Corners for Kofi", Composer = "Elias Brandt", Type = "Instrumental", Duration = 284, Recorded = new DateTime(2019, 6, 7), Popularity = 83, Plays = 981680, Rating = 4.5, Likes = 2900 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 41,
                        Album = "Glass Bells",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2018, 7, 14),
                        Award = null,
                        Duration = 38,
                        Tracks = 7,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 5500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 241, Number = 1, Title = "Rooftops at Dusk", Composer = "Elias Brandt", Type = "Instrumental", Duration = 228, Recorded = new DateTime(2018, 1, 5), Popularity = 97, Plays = 703468, Rating = 4, Likes = 1400 },
                            new JazzSong() { ID = 242, Number = 2, Title = "Faded Footprints", Composer = "Elias Brandt", Type = "Instrumental", Duration = 256, Recorded = new DateTime(2018, 1, 5), Popularity = 63, Plays = 459808, Rating = 4.5, Likes = 1400 },
                            new JazzSong() { ID = 243, Number = 3, Title = "Easy Letters", Composer = "E. Brandt, S. Adeyemi", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2018, 1, 6), Popularity = 28, Plays = 201511, Rating = 4, Likes = 610 },
                            new JazzSong() { ID = 244, Number = 4, Title = "Crimson Footprints", Composer = "Elias Brandt", Type = "Instrumental", Duration = 350, Recorded = new DateTime(2018, 1, 6), Popularity = 100, Plays = 724935, Rating = 3, Likes = 1600 },
                            new JazzSong() { ID = 245, Number = 5, Title = "Wandering Reverie", Composer = "Elias Brandt", Type = "Instrumental", Duration = 212, Recorded = new DateTime(2018, 1, 7), Popularity = 96, Plays = 694234, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 246, Number = 6, Title = "Shuffle for Rosa", Composer = "Elias Brandt", Type = "Instrumental", Duration = 448, Recorded = new DateTime(2018, 1, 7), Popularity = 67, Plays = 487792, Rating = 4, Likes = 1200 },
                            new JazzSong() { ID = 247, Number = 7, Title = "Streetcar for Ama", Composer = "Traditional, arr. E. Brandt", Type = "Instrumental", Duration = 448, Recorded = new DateTime(2018, 1, 8), Popularity = 71, Plays = 511476, Rating = 3, Likes = 1200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 42,
                        Album = "Silver Bars",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2015, 3, 3),
                        Award = "Nominated",
                        Duration = 27,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 6.99,
                        Sold = 12700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 237, Number = 1, Title = "Bright Groove", Composer = "Elias Brandt", Type = "Vocal", Duration = 377, Recorded = new DateTime(2014, 6, 15), Popularity = 100, Plays = 2126219, Rating = 3.5, Likes = 5700 },
                            new JazzSong() { ID = 238, Number = 2, Title = "Shuffle for Hana", Composer = "Elias Brandt", Type = "Instrumental", Duration = 393, Recorded = new DateTime(2014, 6, 15), Popularity = 25, Plays = 521494, Rating = 4.5, Likes = 1100 },
                            new JazzSong() { ID = 239, Number = 3, Title = "Dusty Rain", Composer = "Elias Brandt", Type = "Instrumental", Duration = 402, Recorded = new DateTime(2014, 6, 16), Popularity = 68, Plays = 1447717, Rating = 4, Likes = 4000 },
                            new JazzSong() { ID = 240, Number = 4, Title = "Hollow Streetcar", Composer = "Elias Brandt", Type = "Instrumental", Duration = 429, Recorded = new DateTime(2014, 6, 16), Popularity = 23, Plays = 488033, Rating = 4.5, Likes = 1400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 43,
                        Album = "Midsummer Swing",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2012, 10, 9),
                        Award = "Nominated",
                        Duration = 33,
                        Tracks = 6,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 10.99,
                        Sold = 15100,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 231, Number = 1, Title = "Blue Carousel", Composer = "E. Brandt, N. Haddad", Type = "Instrumental", Duration = 375, Recorded = new DateTime(2012, 1, 22), Popularity = 33, Plays = 511039, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 232, Number = 2, Title = "Avenue at Noon", Composer = "Elias Brandt", Type = "Vocal", Duration = 270, Recorded = new DateTime(2012, 1, 22), Popularity = 52, Plays = 796974, Rating = 5, Likes = 1800 },
                            new JazzSong() { ID = 233, Number = 3, Title = "The Painted Blues", Composer = "Elias Brandt", Type = "Instrumental", Duration = 482, Recorded = new DateTime(2012, 1, 23), Popularity = 45, Plays = 689861, Rating = 4, Likes = 1600 },
                            new JazzSong() { ID = 234, Number = 4, Title = "Blue Stroll", Composer = "Elias Brandt", Type = "Instrumental", Duration = 357, Recorded = new DateTime(2012, 1, 23), Popularity = 100, Plays = 1526799, Rating = 4.5, Likes = 4500 },
                            new JazzSong() { ID = 235, Number = 5, Title = "Gentle Detour", Composer = "Elias Brandt", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2012, 1, 24), Popularity = 30, Plays = 458836, Rating = 4, Likes = 1400 },
                            new JazzSong() { ID = 236, Number = 6, Title = "Tender Lanterns", Composer = "Elias Brandt", Type = "Vocal", Duration = 275, Recorded = new DateTime(2012, 1, 24), Popularity = 62, Plays = 952325, Rating = 4.5, Likes = 3000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 44,
                        Album = "Archipelago",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2009, 12, 2),
                        Award = "Grammy winner",
                        Duration = 45,
                        Tracks = 7,
                        Rating = 5,
                        Format = "CD, Digital",
                        Price = 11.99,
                        Sold = 12600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 224, Number = 1, Title = "The Weightless Avenue", Composer = "Elias Brandt", Type = "Instrumental", Duration = 407, Recorded = new DateTime(2009, 4, 23), Popularity = 86, Plays = 905583, Rating = 3, Likes = 1900 },
                            new JazzSong() { ID = 225, Number = 2, Title = "Bright Serenade", Composer = "Elias Brandt", Type = "Vocal", Duration = 446, Recorded = new DateTime(2009, 4, 23), Popularity = 57, Plays = 597945, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 226, Number = 3, Title = "Amber Shadows", Composer = "E. Brandt, K. Sato", Type = "Instrumental", Duration = 411, Recorded = new DateTime(2009, 4, 24), Popularity = 73, Plays = 771214, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 227, Number = 4, Title = "Sunrise for Theo", Composer = "Elias Brandt", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2009, 4, 24), Popularity = 71, Plays = 752735, Rating = 4.5, Likes = 1600 },
                            new JazzSong() { ID = 228, Number = 5, Title = "Restless Avenue", Composer = "Elias Brandt", Type = "Instrumental", Duration = 423, Recorded = new DateTime(2009, 4, 25), Popularity = 49, Plays = 517588, Rating = 4.5, Likes = 990 },
                            new JazzSong() { ID = 229, Number = 6, Title = "Serenade for Lucia", Composer = "Traditional, arr. E. Brandt", Type = "Vocal", Duration = 381, Recorded = new DateTime(2009, 4, 25), Popularity = 52, Plays = 552262, Rating = 4, Likes = 1600 },
                            new JazzSong() { ID = 230, Number = 7, Title = "The Dusty Bridge", Composer = "Elias Brandt", Type = "Instrumental", Duration = 382, Recorded = new DateTime(2009, 4, 26), Popularity = 100, Plays = 1056891, Rating = 3.5, Likes = 3100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 45,
                        Album = "Frost and Fire",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2007, 1, 26),
                        Award = null,
                        Duration = 31,
                        Tracks = 6,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 10.99,
                        Sold = 10900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 218, Number = 1, Title = "Restless Corners", Composer = "Elias Brandt", Type = "Instrumental", Duration = 313, Recorded = new DateTime(2006, 5, 11), Popularity = 66, Plays = 1164062, Rating = 5, Likes = 2500 },
                            new JazzSong() { ID = 219, Number = 2, Title = "Sleepless Alley", Composer = "Elias Brandt", Type = "Instrumental", Duration = 333, Recorded = new DateTime(2006, 5, 11), Popularity = 33, Plays = 580405, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 220, Number = 3, Title = "Crossing at Dawn", Composer = "Elias Brandt", Type = "Instrumental", Duration = 291, Recorded = new DateTime(2006, 5, 12), Popularity = 64, Plays = 1136367, Rating = 4, Likes = 2700 },
                            new JazzSong() { ID = 221, Number = 4, Title = "Detour for Kofi", Composer = "E. Brandt, R. Silva", Type = "Vocal", Duration = 262, Recorded = new DateTime(2006, 5, 12), Popularity = 100, Plays = 1769215, Rating = 4, Likes = 5100 },
                            new JazzSong() { ID = 222, Number = 5, Title = "Distant Crossing", Composer = "Elias Brandt", Type = "Instrumental", Duration = 327, Recorded = new DateTime(2006, 5, 13), Popularity = 91, Plays = 1607558, Rating = 5, Likes = 4900 },
                            new JazzSong() { ID = 223, Number = 6, Title = "Crooked Steps", Composer = "Elias Brandt", Type = "Instrumental", Duration = 363, Recorded = new DateTime(2006, 5, 13), Popularity = 54, Plays = 952982, Rating = 3, Likes = 2000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 46,
                        Album = "Mallet Dreams",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2004, 9, 3),
                        Award = null,
                        Duration = 20,
                        Tracks = 4,
                        Rating = 4,
                        Format = "Digital",
                        Price = 10.99,
                        Sold = 16600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 214, Number = 1, Title = "Dusty Interlude", Composer = "Elias Brandt", Type = "Instrumental", Duration = 406, Recorded = new DateTime(2004, 1, 22), Popularity = 31, Plays = 454518, Rating = 3, Likes = 1200 },
                            new JazzSong() { ID = 215, Number = 2, Title = "Letters for Kofi", Composer = "Elias Brandt", Type = "Vocal", Duration = 216, Recorded = new DateTime(2004, 1, 22), Popularity = 100, Plays = 1451869, Rating = 3.5, Likes = 4300 },
                            new JazzSong() { ID = 216, Number = 3, Title = "Midnight Bridge", Composer = "Elias Brandt", Type = "Vocal", Duration = 274, Recorded = new DateTime(2004, 1, 23), Popularity = 55, Plays = 803354, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 217, Number = 4, Title = "Wandering Embers", Composer = "Elias Brandt", Type = "Instrumental", Duration = 309, Recorded = new DateTime(2004, 1, 23), Popularity = 33, Plays = 484207, Rating = 4.5, Likes = 1300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 47,
                        Album = "Northern Bells",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2001, 11, 27),
                        Award = null,
                        Duration = 33,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 10.99,
                        Sold = 8600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 209, Number = 1, Title = "Promenade at Dusk", Composer = "Traditional, arr. E. Brandt", Type = "Instrumental", Duration = 457, Recorded = new DateTime(2001, 4, 8), Popularity = 65, Plays = 575034, Rating = 4.5, Likes = 1100 },
                            new JazzSong() { ID = 210, Number = 2, Title = "Velvet Steps", Composer = "E. Brandt, K. Sato", Type = "Instrumental", Duration = 329, Recorded = new DateTime(2001, 4, 8), Popularity = 84, Plays = 742064, Rating = 4.5, Likes = 2200 },
                            new JazzSong() { ID = 211, Number = 3, Title = "Tender Garden", Composer = "Elias Brandt", Type = "Instrumental", Duration = 473, Recorded = new DateTime(2001, 4, 9), Popularity = 100, Plays = 888387, Rating = 4, Likes = 1700 },
                            new JazzSong() { ID = 212, Number = 4, Title = "Golden Garden", Composer = "E. Brandt, S. Adeyemi", Type = "Instrumental", Duration = 341, Recorded = new DateTime(2001, 4, 9), Popularity = 88, Plays = 779812, Rating = 5, Likes = 1400 },
                            new JazzSong() { ID = 213, Number = 5, Title = "Tender Blues", Composer = "Traditional, arr. E. Brandt", Type = "Vocal", Duration = 357, Recorded = new DateTime(2001, 4, 10), Popularity = 32, Plays = 287336, Rating = 4, Likes = 800 }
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
                AlbumCount = 6,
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
                        ID = 48,
                        Album = "Golden Hour Horns",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2026, 9, 17),
                        Award = null,
                        Duration = 27,
                        Tracks = 4,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 10.99,
                        Sold = 6500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 288, Number = 1, Title = "Harbor at Dusk", Composer = "T. Mokoena, M. Laurent", Type = "Instrumental", Duration = 471, Recorded = new DateTime(2026, 2, 4), Popularity = 100, Plays = 660355, Rating = 4.5, Likes = 1500 },
                            new JazzSong() { ID = 289, Number = 2, Title = "Distant Shuffle", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 348, Recorded = new DateTime(2026, 2, 4), Popularity = 91, Plays = 598875, Rating = 5, Likes = 1500 },
                            new JazzSong() { ID = 290, Number = 3, Title = "Crooked Bridge", Composer = "Traditional, arr. T. Mokoena", Type = "Instrumental", Duration = 437, Recorded = new DateTime(2026, 2, 5), Popularity = 47, Plays = 310553, Rating = 4, Likes = 650 },
                            new JazzSong() { ID = 291, Number = 4, Title = "Crossing at Dusk", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 359, Recorded = new DateTime(2026, 2, 5), Popularity = 77, Plays = 509564, Rating = 4, Likes = 1600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 49,
                        Album = "Southern Lights",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2023, 8, 9),
                        Award = "Grammy winner",
                        Duration = 29,
                        Tracks = 6,
                        Rating = 5,
                        Format = "LP, Digital",
                        Price = 8.99,
                        Sold = 6300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 282, Number = 1, Title = "Midnight Carousel", Composer = "Traditional, arr. T. Mokoena", Type = "Instrumental", Duration = 400, Recorded = new DateTime(2022, 11, 29), Popularity = 67, Plays = 735517, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 283, Number = 2, Title = "Easy Tide", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 233, Recorded = new DateTime(2022, 11, 29), Popularity = 85, Plays = 928544, Rating = 3.5, Likes = 2500 },
                            new JazzSong() { ID = 284, Number = 3, Title = "Golden Ferry", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 384, Recorded = new DateTime(2022, 11, 30), Popularity = 100, Plays = 1091886, Rating = 4.5, Likes = 3300 },
                            new JazzSong() { ID = 285, Number = 4, Title = "Ferry for Rosa", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 233, Recorded = new DateTime(2022, 11, 30), Popularity = 92, Plays = 1005628, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 286, Number = 5, Title = "Indigo Riverside", Composer = "T. Mokoena, M. Laurent", Type = "Instrumental", Duration = 271, Recorded = new DateTime(2022, 12, 1), Popularity = 30, Plays = 323984, Rating = 4.5, Likes = 890 },
                            new JazzSong() { ID = 287, Number = 6, Title = "Crimson Lighthouse", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 225, Recorded = new DateTime(2022, 12, 1), Popularity = 48, Plays = 519789, Rating = 5, Likes = 1500 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 50,
                        Album = "Slide Stories",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2020, 11, 5),
                        Award = null,
                        Duration = 38,
                        Tracks = 7,
                        Rating = 4,
                        Format = "Digital",
                        Price = 11.99,
                        Sold = 17600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 275, Number = 1, Title = "Riverside for Ines", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 448, Recorded = new DateTime(2020, 3, 3), Popularity = 43, Plays = 566930, Rating = 5, Likes = 1400 },
                            new JazzSong() { ID = 276, Number = 2, Title = "Shuffle for Mabel", Composer = "T. Mokoena, L. Novak", Type = "Instrumental", Duration = 276, Recorded = new DateTime(2020, 3, 3), Popularity = 58, Plays = 771068, Rating = 4.5, Likes = 2300 },
                            new JazzSong() { ID = 277, Number = 3, Title = "Letters at Noon", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 310, Recorded = new DateTime(2020, 3, 4), Popularity = 76, Plays = 1014919, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 278, Number = 4, Title = "Rain at Dusk", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 240, Recorded = new DateTime(2020, 3, 4), Popularity = 74, Plays = 986068, Rating = 4.5, Likes = 2500 },
                            new JazzSong() { ID = 279, Number = 5, Title = "The Crimson Embers", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 367, Recorded = new DateTime(2020, 3, 5), Popularity = 48, Plays = 630968, Rating = 4.5, Likes = 1700 },
                            new JazzSong() { ID = 280, Number = 6, Title = "The Distant Window", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 253, Recorded = new DateTime(2020, 3, 5), Popularity = 87, Plays = 1151679, Rating = 4.5, Likes = 3000 },
                            new JazzSong() { ID = 281, Number = 7, Title = "Bridge for Hana", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 403, Recorded = new DateTime(2020, 3, 6), Popularity = 100, Plays = 1327995, Rating = 4.5, Likes = 3500 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 51,
                        Album = "Cape Breeze",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2017, 1, 23),
                        Award = "Nominated",
                        Duration = 19,
                        Tracks = 4,
                        Rating = 5,
                        Format = "LP, Digital",
                        Price = 11.99,
                        Sold = 16300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 271, Number = 1, Title = "Golden Signal", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 293, Recorded = new DateTime(2016, 6, 18), Popularity = 85, Plays = 2039511, Rating = 5, Likes = 5000 },
                            new JazzSong() { ID = 272, Number = 2, Title = "The Lazy Tide", Composer = "Traditional, arr. T. Mokoena", Type = "Instrumental", Duration = 242, Recorded = new DateTime(2016, 6, 18), Popularity = 39, Plays = 935600, Rating = 5, Likes = 3000 },
                            new JazzSong() { ID = 273, Number = 3, Title = "Amber Lanterns", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 381, Recorded = new DateTime(2016, 6, 19), Popularity = 73, Plays = 1766472, Rating = 5, Likes = 4700 },
                            new JazzSong() { ID = 274, Number = 4, Title = "Crossing for Ines", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 246, Recorded = new DateTime(2016, 6, 19), Popularity = 100, Plays = 2408077, Rating = 5, Likes = 5300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 52,
                        Album = "Township Blues",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2014, 4, 28),
                        Award = null,
                        Duration = 32,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 7900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 266, Number = 1, Title = "Easy Promenade", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 425, Recorded = new DateTime(2013, 10, 7), Popularity = 100, Plays = 988488, Rating = 4.5, Likes = 2800 },
                            new JazzSong() { ID = 267, Number = 2, Title = "Quiet Blues", Composer = "T. Mokoena, M. Laurent", Type = "Instrumental", Duration = 497, Recorded = new DateTime(2013, 10, 7), Popularity = 60, Plays = 596422, Rating = 4, Likes = 1600 },
                            new JazzSong() { ID = 268, Number = 3, Title = "Blues at Midnight", Composer = "T. Mokoena, S. Adeyemi", Type = "Instrumental", Duration = 348, Recorded = new DateTime(2013, 10, 8), Popularity = 59, Plays = 580659, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 269, Number = 4, Title = "The Hollow Harbor", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 404, Recorded = new DateTime(2013, 10, 8), Popularity = 66, Plays = 650086, Rating = 5, Likes = 1800 },
                            new JazzSong() { ID = 270, Number = 5, Title = "Restless Daydream", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 232, Recorded = new DateTime(2013, 10, 9), Popularity = 23, Plays = 224251, Rating = 4.5, Likes = 440 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 53,
                        Album = "Table Mountain Suite",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2011, 6, 28),
                        Award = null,
                        Duration = 17,
                        Tracks = 4,
                        Rating = 3.5,
                        Format = "LP, Digital",
                        Price = 5.99,
                        Sold = 5800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 262, Number = 1, Title = "Echoes at Sundown", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 280, Recorded = new DateTime(2010, 11, 3), Popularity = 63, Plays = 541753, Rating = 3.5, Likes = 1400 },
                            new JazzSong() { ID = 263, Number = 2, Title = "Lazy Tide", Composer = "T. Mokoena, E. Lund", Type = "Instrumental", Duration = 248, Recorded = new DateTime(2010, 11, 3), Popularity = 100, Plays = 865804, Rating = 4.5, Likes = 2200 },
                            new JazzSong() { ID = 264, Number = 3, Title = "Bright Interlude", Composer = "Thandi Mokoena", Type = "Vocal", Duration = 288, Recorded = new DateTime(2010, 11, 4), Popularity = 61, Plays = 531981, Rating = 4.5, Likes = 1600 },
                            new JazzSong() { ID = 265, Number = 4, Title = "Amber Crossing", Composer = "Thandi Mokoena", Type = "Instrumental", Duration = 211, Recorded = new DateTime(2010, 11, 4), Popularity = 51, Plays = 443205, Rating = 4, Likes = 920 }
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
                AlbumCount = 9,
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
                        ID = 54,
                        Album = "Tidal Groove",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2026, 6, 7),
                        Award = "Grammy winner",
                        Duration = 28,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "CD, Digital",
                        Price = 10.99,
                        Sold = 9400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 334, Number = 1, Title = "Hollow Groove", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 296, Recorded = new DateTime(2025, 10, 25), Popularity = 38, Plays = 671646, Rating = 4, Likes = 1700 },
                            new JazzSong() { ID = 335, Number = 2, Title = "The Electric Riverside", Composer = "M. Vargas, S. Adeyemi", Type = "Instrumental", Duration = 433, Recorded = new DateTime(2025, 10, 25), Popularity = 43, Plays = 769913, Rating = 5, Likes = 2100 },
                            new JazzSong() { ID = 336, Number = 3, Title = "Garden at Last Call", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2025, 10, 26), Popularity = 100, Plays = 1775100, Rating = 3.5, Likes = 3200 },
                            new JazzSong() { ID = 337, Number = 4, Title = "Crimson Reverie", Composer = "Mateo Vargas", Type = "Vocal", Duration = 308, Recorded = new DateTime(2025, 10, 26), Popularity = 35, Plays = 612836, Rating = 3.5, Likes = 1600 },
                            new JazzSong() { ID = 338, Number = 5, Title = "Dusty Harbor", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 437, Recorded = new DateTime(2025, 10, 27), Popularity = 58, Plays = 1023868, Rating = 5, Likes = 2400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 55,
                        Album = "Mambo Lights",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2023, 3, 20),
                        Award = "Nominated",
                        Duration = 28,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 12.99,
                        Sold = 7200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 329, Number = 1, Title = "Smoky Garden", Composer = "M. Vargas, M. Laurent", Type = "Vocal", Duration = 212, Recorded = new DateTime(2022, 9, 4), Popularity = 73, Plays = 625575, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 330, Number = 2, Title = "Tender Signal", Composer = "Mateo Vargas", Type = "Vocal", Duration = 268, Recorded = new DateTime(2022, 9, 4), Popularity = 60, Plays = 519776, Rating = 4.5, Likes = 1100 },
                            new JazzSong() { ID = 331, Number = 3, Title = "Embers for Ama", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 440, Recorded = new DateTime(2022, 9, 5), Popularity = 33, Plays = 283780, Rating = 3.5, Likes = 750 },
                            new JazzSong() { ID = 332, Number = 4, Title = "The Dusty Daydream", Composer = "M. Vargas, D. Reyes", Type = "Vocal", Duration = 346, Recorded = new DateTime(2022, 9, 5), Popularity = 89, Plays = 769684, Rating = 4, Likes = 2100 },
                            new JazzSong() { ID = 333, Number = 5, Title = "Interlude at Dusk", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 425, Recorded = new DateTime(2022, 9, 6), Popularity = 100, Plays = 860932, Rating = 4.5, Likes = 2100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 56,
                        Album = "Calle Doce",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2021, 3, 10),
                        Award = "Nominated",
                        Duration = 32,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 5800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 324, Number = 1, Title = "The Gentle Embers", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 278, Recorded = new DateTime(2020, 6, 19), Popularity = 47, Plays = 475364, Rating = 3.5, Likes = 1300 },
                            new JazzSong() { ID = 325, Number = 2, Title = "Tide for Lucia", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 494, Recorded = new DateTime(2020, 6, 19), Popularity = 100, Plays = 1003795, Rating = 4.5, Likes = 2900 },
                            new JazzSong() { ID = 326, Number = 3, Title = "The Rusty Echoes", Composer = "Mateo Vargas", Type = "Vocal", Duration = 328, Recorded = new DateTime(2020, 6, 20), Popularity = 26, Plays = 259959, Rating = 5, Likes = 600 },
                            new JazzSong() { ID = 327, Number = 4, Title = "Crimson Echoes", Composer = "Mateo Vargas", Type = "Vocal", Duration = 392, Recorded = new DateTime(2020, 6, 20), Popularity = 90, Plays = 898821, Rating = 3.5, Likes = 1800 },
                            new JazzSong() { ID = 328, Number = 5, Title = "Hollow Garden", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 402, Recorded = new DateTime(2020, 6, 21), Popularity = 45, Plays = 450571, Rating = 3, Likes = 1300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 57,
                        Album = "Old Town Fanfare",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2018, 11, 18),
                        Award = "Nominated",
                        Duration = 24,
                        Tracks = 4,
                        Rating = 4,
                        Format = "Digital",
                        Price = 7.99,
                        Sold = 14500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 320, Number = 1, Title = "The Crimson Reverie", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 325, Recorded = new DateTime(2018, 4, 29), Popularity = 68, Plays = 982843, Rating = 3.5, Likes = 2200 },
                            new JazzSong() { ID = 321, Number = 2, Title = "The Golden Crossing", Composer = "M. Vargas, N. Haddad", Type = "Instrumental", Duration = 240, Recorded = new DateTime(2018, 4, 29), Popularity = 40, Plays = 585251, Rating = 5, Likes = 1500 },
                            new JazzSong() { ID = 322, Number = 3, Title = "Tide at Twilight", Composer = "M. Vargas, R. Silva", Type = "Vocal", Duration = 479, Recorded = new DateTime(2018, 4, 30), Popularity = 100, Plays = 1452588, Rating = 3.5, Likes = 3700 },
                            new JazzSong() { ID = 323, Number = 4, Title = "Tender Crossing", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 373, Recorded = new DateTime(2018, 4, 30), Popularity = 86, Plays = 1242841, Rating = 5, Likes = 3700 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 58,
                        Album = "Red Earth",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2015, 1, 27),
                        Award = "Grammy winner",
                        Duration = 37,
                        Tracks = 6,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 11500,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 314, Number = 1, Title = "The Lazy Crossing", Composer = "M. Vargas, N. Haddad", Type = "Instrumental", Duration = 305, Recorded = new DateTime(2014, 6, 4), Popularity = 68, Plays = 1381566, Rating = 5, Likes = 2700 },
                            new JazzSong() { ID = 315, Number = 2, Title = "Crooked Groove", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 236, Recorded = new DateTime(2014, 6, 4), Popularity = 24, Plays = 485983, Rating = 4.5, Likes = 1500 },
                            new JazzSong() { ID = 316, Number = 3, Title = "Second Shadows", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 467, Recorded = new DateTime(2014, 6, 5), Popularity = 100, Plays = 2044063, Rating = 3, Likes = 6400 },
                            new JazzSong() { ID = 317, Number = 4, Title = "The Blue Daydream", Composer = "M. Vargas, D. Reyes", Type = "Instrumental", Duration = 476, Recorded = new DateTime(2014, 6, 5), Popularity = 80, Plays = 1634861, Rating = 3.5, Likes = 3300 },
                            new JazzSong() { ID = 318, Number = 5, Title = "Electric Carousel", Composer = "Mateo Vargas", Type = "Vocal", Duration = 506, Recorded = new DateTime(2014, 6, 6), Popularity = 33, Plays = 665609, Rating = 4.5, Likes = 2100 },
                            new JazzSong() { ID = 319, Number = 6, Title = "Quiet Ferry", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 216, Recorded = new DateTime(2014, 6, 6), Popularity = 86, Plays = 1763975, Rating = 4.5, Likes = 5100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 59,
                        Album = "Son del Puerto",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2012, 1, 3),
                        Award = null,
                        Duration = 34,
                        Tracks = 7,
                        Rating = 3,
                        Format = "CD, Digital",
                        Price = 5.99,
                        Sold = 9100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 307, Number = 1, Title = "Riverside for Theo", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 476, Recorded = new DateTime(2011, 6, 14), Popularity = 100, Plays = 1835223, Rating = 3.5, Likes = 5000 },
                            new JazzSong() { ID = 308, Number = 2, Title = "Hidden Shuffle", Composer = "M. Vargas, K. Sato", Type = "Instrumental", Duration = 362, Recorded = new DateTime(2011, 6, 14), Popularity = 81, Plays = 1489034, Rating = 3.5, Likes = 4000 },
                            new JazzSong() { ID = 309, Number = 3, Title = "Crossing at Midnight", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 224, Recorded = new DateTime(2011, 6, 15), Popularity = 29, Plays = 536684, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 310, Number = 4, Title = "Signal at Midnight", Composer = "M. Vargas, J. Banda", Type = "Instrumental", Duration = 249, Recorded = new DateTime(2011, 6, 15), Popularity = 45, Plays = 833994, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 311, Number = 5, Title = "The Indigo Rooftops", Composer = "M. Vargas, K. Sato", Type = "Instrumental", Duration = 230, Recorded = new DateTime(2011, 6, 16), Popularity = 70, Plays = 1288875, Rating = 5, Likes = 3600 },
                            new JazzSong() { ID = 312, Number = 6, Title = "Gentle Rooftops", Composer = "Traditional, arr. M. Vargas", Type = "Instrumental", Duration = 272, Recorded = new DateTime(2011, 6, 16), Popularity = 54, Plays = 992123, Rating = 5, Likes = 2800 },
                            new JazzSong() { ID = 313, Number = 7, Title = "Rusty Sunrise", Composer = "Mateo Vargas", Type = "Vocal", Duration = 218, Recorded = new DateTime(2011, 6, 17), Popularity = 93, Plays = 1706331, Rating = 4.5, Likes = 5000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 60,
                        Album = "Trumpet in the Rain",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2010, 9, 20),
                        Award = null,
                        Duration = 20,
                        Tracks = 4,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 5500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 303, Number = 1, Title = "Hidden Echoes", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 284, Recorded = new DateTime(2010, 2, 1), Popularity = 92, Plays = 574545, Rating = 3.5, Likes = 1400 },
                            new JazzSong() { ID = 304, Number = 2, Title = "Rusty Ballad", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 292, Recorded = new DateTime(2010, 2, 1), Popularity = 55, Plays = 344854, Rating = 4.5, Likes = 710 },
                            new JazzSong() { ID = 305, Number = 3, Title = "Steps at Noon", Composer = "Traditional, arr. M. Vargas", Type = "Instrumental", Duration = 331, Recorded = new DateTime(2010, 2, 2), Popularity = 61, Plays = 381227, Rating = 4.5, Likes = 890 },
                            new JazzSong() { ID = 306, Number = 4, Title = "Rooftops at Dusk", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 279, Recorded = new DateTime(2010, 2, 2), Popularity = 100, Plays = 626399, Rating = 4.5, Likes = 1600 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 61,
                        Album = "Havana Smoke",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2007, 7, 25),
                        Award = null,
                        Duration = 43,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "Digital",
                        Price = 12.99,
                        Sold = 4300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 296, Number = 1, Title = "Daydream for Mabel", Composer = "M. Vargas, J. Banda", Type = "Instrumental", Duration = 372, Recorded = new DateTime(2006, 12, 4), Popularity = 92, Plays = 393413, Rating = 4, Likes = 1000 },
                            new JazzSong() { ID = 297, Number = 2, Title = "Wandering Lighthouse", Composer = "M. Vargas, S. Adeyemi", Type = "Instrumental", Duration = 270, Recorded = new DateTime(2006, 12, 4), Popularity = 100, Plays = 426003, Rating = 4.5, Likes = 930 },
                            new JazzSong() { ID = 298, Number = 3, Title = "Sunrise for Lucia", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 442, Recorded = new DateTime(2006, 12, 5), Popularity = 69, Plays = 292775, Rating = 5, Likes = 890 },
                            new JazzSong() { ID = 299, Number = 4, Title = "Indigo Footprints", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 366, Recorded = new DateTime(2006, 12, 5), Popularity = 36, Plays = 153326, Rating = 4, Likes = 310 },
                            new JazzSong() { ID = 300, Number = 5, Title = "The Golden Corners", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2006, 12, 6), Popularity = 46, Plays = 197627, Rating = 4.5, Likes = 480 },
                            new JazzSong() { ID = 301, Number = 6, Title = "Electric Riverside", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 300, Recorded = new DateTime(2006, 12, 6), Popularity = 89, Plays = 380319, Rating = 4, Likes = 840 },
                            new JazzSong() { ID = 302, Number = 7, Title = "Gentle Signal", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 470, Recorded = new DateTime(2006, 12, 7), Popularity = 95, Plays = 406214, Rating = 3.5, Likes = 1100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 62,
                        Album = "Malecón Nights",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2004, 12, 25),
                        Award = "Nominated",
                        Duration = 27,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 9.99,
                        Sold = 2400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 292, Number = 1, Title = "Faded Promenade", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 413, Recorded = new DateTime(2004, 4, 4), Popularity = 94, Plays = 191691, Rating = 4, Likes = 420 },
                            new JazzSong() { ID = 293, Number = 2, Title = "Sleepless Detour", Composer = "Mateo Vargas", Type = "Vocal", Duration = 454, Recorded = new DateTime(2004, 4, 4), Popularity = 30, Plays = 61118, Rating = 3, Likes = 180 },
                            new JazzSong() { ID = 294, Number = 3, Title = "The Easy Harbor", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 239, Recorded = new DateTime(2004, 4, 5), Popularity = 100, Plays = 203316, Rating = 3.5, Likes = 570 },
                            new JazzSong() { ID = 295, Number = 4, Title = "Interlude for Mabel", Composer = "Mateo Vargas", Type = "Instrumental", Duration = 509, Recorded = new DateTime(2004, 4, 5), Popularity = 71, Plays = 144619, Rating = 3, Likes = 400 }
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
                AlbumCount = 14,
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
                        ID = 63,
                        Album = "River Lights",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2026, 3, 10),
                        Award = null,
                        Duration = 18,
                        Tracks = 4,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 4800,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 416, Number = 1, Title = "Golden Echoes", Composer = "Clara Whitfield", Type = "Vocal", Duration = 212, Recorded = new DateTime(2025, 7, 16), Popularity = 86, Plays = 648568, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 417, Number = 2, Title = "Painted Streetcar", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 217, Recorded = new DateTime(2025, 7, 16), Popularity = 42, Plays = 313290, Rating = 3.5, Likes = 820 },
                            new JazzSong() { ID = 418, Number = 3, Title = "Hidden Rooftops", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 378, Recorded = new DateTime(2025, 7, 17), Popularity = 94, Plays = 705895, Rating = 4, Likes = 1600 },
                            new JazzSong() { ID = 419, Number = 4, Title = "Faded Tide", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 249, Recorded = new DateTime(2025, 7, 17), Popularity = 100, Plays = 750052, Rating = 4.5, Likes = 2100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 64,
                        Album = "Ember Rings",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2024, 8, 13),
                        Award = "Nominated",
                        Duration = 40,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "LP, Digital",
                        Price = 12.99,
                        Sold = 7100,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 409, Number = 1, Title = "Hidden Garden", Composer = "Clara Whitfield", Type = "Vocal", Duration = 315, Recorded = new DateTime(2024, 2, 11), Popularity = 67, Plays = 811324, Rating = 3.5, Likes = 1600 },
                            new JazzSong() { ID = 410, Number = 2, Title = "Painted Lullaby", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 277, Recorded = new DateTime(2024, 2, 11), Popularity = 40, Plays = 485043, Rating = 5, Likes = 1100 },
                            new JazzSong() { ID = 411, Number = 3, Title = "Shuffle for Lucia", Composer = "C. Whitfield, J. Banda", Type = "Vocal", Duration = 414, Recorded = new DateTime(2024, 2, 12), Popularity = 56, Plays = 679690, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 412, Number = 4, Title = "The Golden Alley", Composer = "C. Whitfield, J. Banda", Type = "Instrumental", Duration = 364, Recorded = new DateTime(2024, 2, 12), Popularity = 72, Plays = 861215, Rating = 3, Likes = 2400 },
                            new JazzSong() { ID = 413, Number = 5, Title = "Crimson Lanterns", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 263, Recorded = new DateTime(2024, 2, 13), Popularity = 100, Plays = 1203979, Rating = 4, Likes = 3500 },
                            new JazzSong() { ID = 414, Number = 6, Title = "Sleepless Shadows", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 353, Recorded = new DateTime(2024, 2, 13), Popularity = 23, Plays = 278404, Rating = 4, Likes = 650 },
                            new JazzSong() { ID = 415, Number = 7, Title = "Lazy Corners", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 427, Recorded = new DateTime(2024, 2, 14), Popularity = 83, Plays = 997936, Rating = 3.5, Likes = 1800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 65,
                        Album = "Copper Moon",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2021, 3, 20),
                        Award = null,
                        Duration = 34,
                        Tracks = 5,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 5.99,
                        Sold = 4200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 404, Number = 1, Title = "Rain at Dawn", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 507, Recorded = new DateTime(2020, 7, 16), Popularity = 86, Plays = 568796, Rating = 4, Likes = 1700 },
                            new JazzSong() { ID = 405, Number = 2, Title = "Amber Carousel", Composer = "Clara Whitfield", Type = "Vocal", Duration = 395, Recorded = new DateTime(2020, 7, 16), Popularity = 94, Plays = 621772, Rating = 3.5, Likes = 1800 },
                            new JazzSong() { ID = 406, Number = 3, Title = "Sleepless Groove", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 281, Recorded = new DateTime(2020, 7, 17), Popularity = 100, Plays = 660136, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 407, Number = 4, Title = "Little Avenue", Composer = "C. Whitfield, M. Laurent", Type = "Instrumental", Duration = 382, Recorded = new DateTime(2020, 7, 17), Popularity = 50, Plays = 327852, Rating = 3.5, Likes = 1000 },
                            new JazzSong() { ID = 408, Number = 5, Title = "Lazy Promenade", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 502, Recorded = new DateTime(2020, 7, 18), Popularity = 65, Plays = 431888, Rating = 5, Likes = 950 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 66,
                        Album = "Last Train North",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2019, 10, 11),
                        Award = "Grammy winner",
                        Duration = 23,
                        Tracks = 4,
                        Rating = 5,
                        Format = "LP, Digital",
                        Price = 12.99,
                        Sold = 4600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 400, Number = 1, Title = "Second Letters", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 216, Recorded = new DateTime(2019, 3, 9), Popularity = 52, Plays = 431450, Rating = 4, Likes = 790 },
                            new JazzSong() { ID = 401, Number = 2, Title = "Bright Detour", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 451, Recorded = new DateTime(2019, 3, 9), Popularity = 100, Plays = 834271, Rating = 4, Likes = 2600 },
                            new JazzSong() { ID = 402, Number = 3, Title = "Faded Serenade", Composer = "Clara Whitfield", Type = "Vocal", Duration = 243, Recorded = new DateTime(2019, 3, 10), Popularity = 91, Plays = 763023, Rating = 3.5, Likes = 2300 },
                            new JazzSong() { ID = 403, Number = 4, Title = "Echoes at Last Call", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 498, Recorded = new DateTime(2019, 3, 10), Popularity = 58, Plays = 485383, Rating = 3.5, Likes = 920 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 67,
                        Album = "Michigan Avenue",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2016, 11, 10),
                        Award = "Grammy winner",
                        Duration = 38,
                        Tracks = 6,
                        Rating = 5,
                        Format = "CD, Digital",
                        Price = 12.99,
                        Sold = 3800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 394, Number = 1, Title = "Golden Rain", Composer = "C. Whitfield, E. Lund", Type = "Instrumental", Duration = 278, Recorded = new DateTime(2016, 2, 28), Popularity = 100, Plays = 501004, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 395, Number = 2, Title = "Wandering Groove", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 428, Recorded = new DateTime(2016, 2, 28), Popularity = 79, Plays = 396074, Rating = 4, Likes = 1100 },
                            new JazzSong() { ID = 396, Number = 3, Title = "Tender Shuffle", Composer = "C. Whitfield, D. Reyes", Type = "Instrumental", Duration = 384, Recorded = new DateTime(2016, 2, 29), Popularity = 38, Plays = 192257, Rating = 5, Likes = 570 },
                            new JazzSong() { ID = 397, Number = 4, Title = "Crimson Riverside", Composer = "C. Whitfield, M. Laurent", Type = "Instrumental", Duration = 428, Recorded = new DateTime(2016, 2, 29), Popularity = 46, Plays = 230485, Rating = 4, Likes = 570 },
                            new JazzSong() { ID = 398, Number = 5, Title = "The Distant Harbor", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 382, Recorded = new DateTime(2016, 3, 1), Popularity = 62, Plays = 312507, Rating = 5, Likes = 780 },
                            new JazzSong() { ID = 399, Number = 6, Title = "Sunrise at Sundown", Composer = "C. Whitfield, N. Haddad", Type = "Instrumental", Duration = 368, Recorded = new DateTime(2016, 3, 1), Popularity = 81, Plays = 403776, Rating = 3.5, Likes = 1200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 68,
                        Album = "Wooden Floors",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2014, 8, 9),
                        Award = "Nominated",
                        Duration = 26,
                        Tracks = 5,
                        Rating = 4,
                        Format = "Digital",
                        Price = 9.99,
                        Sold = 10700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 389, Number = 1, Title = "Crossing for Ama", Composer = "Clara Whitfield", Type = "Vocal", Duration = 286, Recorded = new DateTime(2013, 11, 15), Popularity = 66, Plays = 643375, Rating = 5, Likes = 1500 },
                            new JazzSong() { ID = 390, Number = 2, Title = "Harbor for Ama", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 243, Recorded = new DateTime(2013, 11, 15), Popularity = 70, Plays = 673267, Rating = 5, Likes = 1500 },
                            new JazzSong() { ID = 391, Number = 3, Title = "Promenade at Dusk", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 508, Recorded = new DateTime(2013, 11, 16), Popularity = 89, Plays = 857954, Rating = 4, Likes = 2200 },
                            new JazzSong() { ID = 392, Number = 4, Title = "Promenade at Sundown", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 243, Recorded = new DateTime(2013, 11, 16), Popularity = 77, Plays = 747103, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 393, Number = 5, Title = "Golden Blues", Composer = "C. Whitfield, K. Sato", Type = "Instrumental", Duration = 292, Recorded = new DateTime(2013, 11, 17), Popularity = 100, Plays = 968653, Rating = 4.5, Likes = 2200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 69,
                        Album = "Ballads for Marigold",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2012, 6, 7),
                        Award = null,
                        Duration = 34,
                        Tracks = 5,
                        Rating = 3,
                        Format = "CD, Digital",
                        Price = 9.99,
                        Sold = 1400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 384, Number = 1, Title = "The Bright Avenue", Composer = "C. Whitfield, R. Silva", Type = "Instrumental", Duration = 359, Recorded = new DateTime(2011, 11, 12), Popularity = 36, Plays = 39024, Rating = 3.5, Likes = 100 },
                            new JazzSong() { ID = 385, Number = 2, Title = "Sleepless Groove", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 375, Recorded = new DateTime(2011, 11, 12), Popularity = 100, Plays = 107790, Rating = 4.5, Likes = 320 },
                            new JazzSong() { ID = 386, Number = 3, Title = "Rusty Signal", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 437, Recorded = new DateTime(2011, 11, 13), Popularity = 96, Plays = 103417, Rating = 4, Likes = 320 },
                            new JazzSong() { ID = 387, Number = 4, Title = "Echoes for Lucia", Composer = "C. Whitfield, K. Sato", Type = "Vocal", Duration = 496, Recorded = new DateTime(2011, 11, 13), Popularity = 99, Plays = 106881, Rating = 3.5, Likes = 310 },
                            new JazzSong() { ID = 388, Number = 5, Title = "The Quiet Echoes", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 383, Recorded = new DateTime(2011, 11, 14), Popularity = 93, Plays = 100550, Rating = 5, Likes = 240 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 70,
                        Album = "State Street Stroll",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2009, 11, 2),
                        Award = null,
                        Duration = 37,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "LP, CD, Digital",
                        Price = 6.99,
                        Sold = 10400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 377, Number = 1, Title = "Signal at Midnight", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 299, Recorded = new DateTime(2009, 4, 8), Popularity = 88, Plays = 965084, Rating = 3.5, Likes = 2200 },
                            new JazzSong() { ID = 378, Number = 2, Title = "Faded Daydream", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 497, Recorded = new DateTime(2009, 4, 8), Popularity = 62, Plays = 678852, Rating = 4.5, Likes = 1400 },
                            new JazzSong() { ID = 379, Number = 3, Title = "Dusty Crossing", Composer = "Traditional, arr. C. Whitfield", Type = "Vocal", Duration = 234, Recorded = new DateTime(2009, 4, 9), Popularity = 33, Plays = 360080, Rating = 3.5, Likes = 910 },
                            new JazzSong() { ID = 380, Number = 4, Title = "Electric Blues", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 293, Recorded = new DateTime(2009, 4, 9), Popularity = 67, Plays = 740695, Rating = 4.5, Likes = 1500 },
                            new JazzSong() { ID = 381, Number = 5, Title = "Harbor at Dusk", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 298, Recorded = new DateTime(2009, 4, 10), Popularity = 76, Plays = 833505, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 382, Number = 6, Title = "Hidden Ballad", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 326, Recorded = new DateTime(2009, 4, 10), Popularity = 36, Plays = 399793, Rating = 5, Likes = 860 },
                            new JazzSong() { ID = 383, Number = 7, Title = "Faded Tide", Composer = "C. Whitfield, P. Ortiz", Type = "Instrumental", Duration = 300, Recorded = new DateTime(2009, 4, 11), Popularity = 100, Plays = 1097439, Rating = 3, Likes = 2300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 71,
                        Album = "Station Lights",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2007, 2, 27),
                        Award = "Nominated",
                        Duration = 27,
                        Tracks = 5,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 12.99,
                        Sold = 9300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 372, Number = 1, Title = "Little Garden", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 213, Recorded = new DateTime(2006, 6, 17), Popularity = 97, Plays = 849699, Rating = 4.5, Likes = 2200 },
                            new JazzSong() { ID = 373, Number = 2, Title = "Velvet Alley", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 371, Recorded = new DateTime(2006, 6, 17), Popularity = 84, Plays = 733385, Rating = 5, Likes = 1900 },
                            new JazzSong() { ID = 374, Number = 3, Title = "Signal at Daybreak", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 309, Recorded = new DateTime(2006, 6, 18), Popularity = 58, Plays = 504747, Rating = 4.5, Likes = 1400 },
                            new JazzSong() { ID = 375, Number = 4, Title = "Tender Reverie", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 326, Recorded = new DateTime(2006, 6, 18), Popularity = 64, Plays = 555323, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 376, Number = 5, Title = "Interlude for Lucia", Composer = "Clara Whitfield", Type = "Vocal", Duration = 422, Recorded = new DateTime(2006, 6, 19), Popularity = 100, Plays = 872907, Rating = 4, Likes = 2200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 72,
                        Album = "Southside Serenade",
                        Label = "Halcyon Music",
                        Cover = null,
                        Released = new DateTime(2005, 3, 8),
                        Award = "Grammy winner",
                        Duration = 41,
                        Tracks = 7,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 2700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 365, Number = 1, Title = "Promenade for Ines", Composer = "Clara Whitfield", Type = "Vocal", Duration = 449, Recorded = new DateTime(2004, 8, 1), Popularity = 76, Plays = 165840, Rating = 3, Likes = 480 },
                            new JazzSong() { ID = 366, Number = 2, Title = "Reverie at Dawn", Composer = "Clara Whitfield", Type = "Vocal", Duration = 309, Recorded = new DateTime(2004, 8, 1), Popularity = 100, Plays = 217304, Rating = 5, Likes = 660 },
                            new JazzSong() { ID = 367, Number = 3, Title = "Crooked Sunrise", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 362, Recorded = new DateTime(2004, 8, 2), Popularity = 62, Plays = 134357, Rating = 4.5, Likes = 430 },
                            new JazzSong() { ID = 368, Number = 4, Title = "Easy Tide", Composer = "C. Whitfield, E. Lund", Type = "Instrumental", Duration = 421, Recorded = new DateTime(2004, 8, 2), Popularity = 64, Plays = 138586, Rating = 3.5, Likes = 340 },
                            new JazzSong() { ID = 369, Number = 5, Title = "Embers at Noon", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 384, Recorded = new DateTime(2004, 8, 3), Popularity = 89, Plays = 193668, Rating = 3.5, Likes = 360 },
                            new JazzSong() { ID = 370, Number = 6, Title = "Hidden Stroll", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 293, Recorded = new DateTime(2004, 8, 3), Popularity = 40, Plays = 87293, Rating = 4, Likes = 200 },
                            new JazzSong() { ID = 371, Number = 7, Title = "The Hidden Bridge", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 234, Recorded = new DateTime(2004, 8, 4), Popularity = 89, Plays = 194078, Rating = 4.5, Likes = 490 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 73,
                        Album = "Ebony Reed",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2002, 1, 20),
                        Award = null,
                        Duration = 45,
                        Tracks = 7,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 2300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 358, Number = 1, Title = "Golden Rain", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 501, Recorded = new DateTime(2001, 4, 29), Popularity = 34, Plays = 137647, Rating = 4.5, Likes = 270 },
                            new JazzSong() { ID = 359, Number = 2, Title = "Crooked Steps", Composer = "C. Whitfield, E. Lund", Type = "Instrumental", Duration = 270, Recorded = new DateTime(2001, 4, 29), Popularity = 67, Plays = 266725, Rating = 5, Likes = 730 },
                            new JazzSong() { ID = 360, Number = 3, Title = "Footprints for Theo", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 295, Recorded = new DateTime(2001, 4, 30), Popularity = 100, Plays = 400661, Rating = 4, Likes = 1200 },
                            new JazzSong() { ID = 361, Number = 4, Title = "Lazy Bridge", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 351, Recorded = new DateTime(2001, 4, 30), Popularity = 94, Plays = 375597, Rating = 3.5, Likes = 700 },
                            new JazzSong() { ID = 362, Number = 5, Title = "Interlude at Daybreak", Composer = "Clara Whitfield", Type = "Vocal", Duration = 401, Recorded = new DateTime(2001, 5, 1), Popularity = 51, Plays = 202684, Rating = 3, Likes = 610 },
                            new JazzSong() { ID = 363, Number = 6, Title = "Faded Letters", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 416, Recorded = new DateTime(2001, 5, 1), Popularity = 35, Plays = 141243, Rating = 4, Likes = 390 },
                            new JazzSong() { ID = 364, Number = 7, Title = "Riverside at Twilight", Composer = "Clara Whitfield", Type = "Vocal", Duration = 467, Recorded = new DateTime(2001, 5, 2), Popularity = 47, Plays = 187128, Rating = 5, Likes = 570 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 74,
                        Album = "Lakeshore Mornings",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2000, 2, 15),
                        Award = null,
                        Duration = 42,
                        Tracks = 7,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 12.99,
                        Sold = 6100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 351, Number = 1, Title = "Lighthouse at Dusk", Composer = "Clara Whitfield", Type = "Vocal", Duration = 468, Recorded = new DateTime(1999, 8, 12), Popularity = 85, Plays = 616794, Rating = 4.5, Likes = 1600 },
                            new JazzSong() { ID = 352, Number = 2, Title = "Harbor at Noon", Composer = "Clara Whitfield", Type = "Vocal", Duration = 334, Recorded = new DateTime(1999, 8, 12), Popularity = 81, Plays = 585835, Rating = 5, Likes = 1500 },
                            new JazzSong() { ID = 353, Number = 3, Title = "Lazy Lighthouse", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 250, Recorded = new DateTime(1999, 8, 13), Popularity = 45, Plays = 324223, Rating = 3.5, Likes = 860 },
                            new JazzSong() { ID = 354, Number = 4, Title = "Carousel for Rosa", Composer = "C. Whitfield, P. Ortiz", Type = "Instrumental", Duration = 303, Recorded = new DateTime(1999, 8, 13), Popularity = 37, Plays = 266399, Rating = 5, Likes = 490 },
                            new JazzSong() { ID = 355, Number = 5, Title = "Reverie for Lucia", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 444, Recorded = new DateTime(1999, 8, 14), Popularity = 36, Plays = 263331, Rating = 3, Likes = 520 },
                            new JazzSong() { ID = 356, Number = 6, Title = "Garden at Noon", Composer = "C. Whitfield, N. Haddad", Type = "Instrumental", Duration = 222, Recorded = new DateTime(1999, 8, 14), Popularity = 100, Plays = 724214, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 357, Number = 7, Title = "Rain at Twilight", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 481, Recorded = new DateTime(1999, 8, 15), Popularity = 35, Plays = 255900, Rating = 5, Likes = 750 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 75,
                        Album = "Windy City Reeds",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(1997, 12, 19),
                        Award = null,
                        Duration = 45,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 6100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 344, Number = 1, Title = "Rusty Harbor", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 237, Recorded = new DateTime(1997, 6, 18), Popularity = 85, Plays = 625107, Rating = 4, Likes = 1700 },
                            new JazzSong() { ID = 345, Number = 2, Title = "Lanterns at Dawn", Composer = "C. Whitfield, K. Sato", Type = "Instrumental", Duration = 350, Recorded = new DateTime(1997, 6, 18), Popularity = 36, Plays = 265185, Rating = 3.5, Likes = 710 },
                            new JazzSong() { ID = 346, Number = 3, Title = "Promenade at Daybreak", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 328, Recorded = new DateTime(1997, 6, 19), Popularity = 93, Plays = 683733, Rating = 4, Likes = 1300 },
                            new JazzSong() { ID = 347, Number = 4, Title = "Crimson Interlude", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 438, Recorded = new DateTime(1997, 6, 19), Popularity = 81, Plays = 594159, Rating = 4, Likes = 1300 },
                            new JazzSong() { ID = 348, Number = 5, Title = "Crooked Lullaby", Composer = "C. Whitfield, P. Ortiz", Type = "Instrumental", Duration = 482, Recorded = new DateTime(1997, 6, 20), Popularity = 100, Plays = 736081, Rating = 4.5, Likes = 2200 },
                            new JazzSong() { ID = 349, Number = 6, Title = "Reverie at Sundown", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 380, Recorded = new DateTime(1997, 6, 20), Popularity = 52, Plays = 382925, Rating = 3.5, Likes = 1100 },
                            new JazzSong() { ID = 350, Number = 7, Title = "The Silver Waltz", Composer = "Traditional, arr. C. Whitfield", Type = "Instrumental", Duration = 464, Recorded = new DateTime(1997, 6, 21), Popularity = 63, Plays = 467358, Rating = 4.5, Likes = 1400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 76,
                        Album = "Prairie Clarinet",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(1995, 11, 18),
                        Award = "Nominated",
                        Duration = 34,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 12.99,
                        Sold = 9800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 339, Number = 1, Title = "Tender Shadows", Composer = "C. Whitfield, J. Banda", Type = "Vocal", Duration = 346, Recorded = new DateTime(1995, 4, 2), Popularity = 100, Plays = 1949068, Rating = 4.5, Likes = 5000 },
                            new JazzSong() { ID = 340, Number = 2, Title = "Hidden Promenade", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 488, Recorded = new DateTime(1995, 4, 2), Popularity = 40, Plays = 774963, Rating = 4, Likes = 2300 },
                            new JazzSong() { ID = 341, Number = 3, Title = "Little Avenue", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 464, Recorded = new DateTime(1995, 4, 3), Popularity = 84, Plays = 1640258, Rating = 3, Likes = 5100 },
                            new JazzSong() { ID = 342, Number = 4, Title = "Amber Letters", Composer = "Clara Whitfield", Type = "Vocal", Duration = 252, Recorded = new DateTime(1995, 4, 3), Popularity = 92, Plays = 1801909, Rating = 3, Likes = 3400 },
                            new JazzSong() { ID = 343, Number = 5, Title = "Tide at Twilight", Composer = "Clara Whitfield", Type = "Instrumental", Duration = 479, Recorded = new DateTime(1995, 4, 4), Popularity = 87, Plays = 1694544, Rating = 3.5, Likes = 3700 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 11,
                Artist = "Wanjiru Kamau",
                Instrument = "Vocals",
                Photo = null,
                Style = "Afro Jazz",
                Origin = "Nairobi, Kenya",
                Debut = 2016,
                Status = "On Tour",
                TourStart = new DateTime(2026, 11, 21),
                TourEnd = new DateTime(2026, 12, 20),
                AlbumCount = 3,
                GrammyWins = 0,
                GrammyNominations = 1,
                MonthlyListeners = 241000,
                ListenersChange = 7.4,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 77,
                        Album = "Jacaranda",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2026, 4, 7),
                        Award = null,
                        Duration = 28,
                        Tracks = 5,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 2200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 434, Number = 1, Title = "Indigo Avenue", Composer = "Wanjiru Kamau", Type = "Instrumental", Duration = 212, Recorded = new DateTime(2025, 8, 7), Popularity = 100, Plays = 313477, Rating = 4.5, Likes = 880 },
                            new JazzSong() { ID = 435, Number = 2, Title = "Quiet Alley", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 439, Recorded = new DateTime(2025, 8, 7), Popularity = 30, Plays = 94933, Rating = 5, Likes = 220 },
                            new JazzSong() { ID = 436, Number = 3, Title = "Rain for Ines", Composer = "Wanjiru Kamau", Type = "Instrumental", Duration = 329, Recorded = new DateTime(2025, 8, 8), Popularity = 84, Plays = 262899, Rating = 3.5, Likes = 510 },
                            new JazzSong() { ID = 437, Number = 4, Title = "The Quiet Bridge", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 389, Recorded = new DateTime(2025, 8, 8), Popularity = 46, Plays = 142652, Rating = 3.5, Likes = 280 },
                            new JazzSong() { ID = 438, Number = 5, Title = "Bright Alley", Composer = "W. Kamau, R. Silva", Type = "Vocal", Duration = 309, Recorded = new DateTime(2025, 8, 9), Popularity = 93, Plays = 289967, Rating = 3.5, Likes = 740 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 78,
                        Album = "Rift Valley Song",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2021, 5, 16),
                        Award = "Nominated",
                        Duration = 43,
                        Tracks = 7,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 7.99,
                        Sold = 8500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 427, Number = 1, Title = "Sleepless Footprints", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 473, Recorded = new DateTime(2020, 9, 18), Popularity = 64, Plays = 623215, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 428, Number = 2, Title = "Silver Alley", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 373, Recorded = new DateTime(2020, 9, 18), Popularity = 100, Plays = 976958, Rating = 3.5, Likes = 2300 },
                            new JazzSong() { ID = 429, Number = 3, Title = "Hidden Shuffle", Composer = "W. Kamau, J. Banda", Type = "Vocal", Duration = 472, Recorded = new DateTime(2020, 9, 19), Popularity = 85, Plays = 834963, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 430, Number = 4, Title = "Painted Stroll", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 323, Recorded = new DateTime(2020, 9, 19), Popularity = 67, Plays = 652796, Rating = 3, Likes = 1700 },
                            new JazzSong() { ID = 431, Number = 5, Title = "Easy Promenade", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 241, Recorded = new DateTime(2020, 9, 20), Popularity = 84, Plays = 820362, Rating = 4.5, Likes = 1800 },
                            new JazzSong() { ID = 432, Number = 6, Title = "Indigo Promenade", Composer = "W. Kamau, J. Banda", Type = "Vocal", Duration = 360, Recorded = new DateTime(2020, 9, 20), Popularity = 76, Plays = 739920, Rating = 4.5, Likes = 1700 },
                            new JazzSong() { ID = 433, Number = 7, Title = "Second Lanterns", Composer = "Wanjiru Kamau", Type = "Instrumental", Duration = 332, Recorded = new DateTime(2020, 9, 21), Popularity = 93, Plays = 907775, Rating = 5, Likes = 1800 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 79,
                        Album = "Savanna Voices",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2016, 10, 7),
                        Award = null,
                        Duration = 45,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 12.99,
                        Sold = 2100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 420, Number = 1, Title = "Ferry at Noon", Composer = "Wanjiru Kamau", Type = "Instrumental", Duration = 299, Recorded = new DateTime(2016, 2, 25), Popularity = 80, Plays = 156191, Rating = 3.5, Likes = 370 },
                            new JazzSong() { ID = 421, Number = 2, Title = "Mirrors at Noon", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 395, Recorded = new DateTime(2016, 2, 25), Popularity = 58, Plays = 112987, Rating = 4, Likes = 210 },
                            new JazzSong() { ID = 422, Number = 3, Title = "Little Riverside", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 394, Recorded = new DateTime(2016, 2, 26), Popularity = 100, Plays = 194939, Rating = 3.5, Likes = 430 },
                            new JazzSong() { ID = 423, Number = 4, Title = "The Restless Riverside", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 384, Recorded = new DateTime(2016, 2, 26), Popularity = 93, Plays = 182190, Rating = 3, Likes = 540 },
                            new JazzSong() { ID = 424, Number = 5, Title = "Harbor for Ines", Composer = "W. Kamau, S. Adeyemi", Type = "Vocal", Duration = 480, Recorded = new DateTime(2016, 2, 27), Popularity = 29, Plays = 57158, Rating = 3.5, Likes = 180 },
                            new JazzSong() { ID = 425, Number = 6, Title = "The Crooked Harbor", Composer = "Wanjiru Kamau", Type = "Vocal", Duration = 498, Recorded = new DateTime(2016, 2, 27), Popularity = 40, Plays = 78643, Rating = 3.5, Likes = 170 },
                            new JazzSong() { ID = 426, Number = 7, Title = "Hollow Window", Composer = "W. Kamau, E. Lund", Type = "Instrumental", Duration = 247, Recorded = new DateTime(2016, 2, 28), Popularity = 63, Plays = 122629, Rating = 4, Likes = 330 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 12,
                Artist = "Tomás Herrera",
                Instrument = "Flute",
                Photo = null,
                Style = "Latin Jazz",
                Origin = "Bogotá, Colombia",
                Debut = 2012,
                Status = "On Tour",
                TourStart = new DateTime(2026, 10, 30),
                TourEnd = new DateTime(2026, 12, 5),
                AlbumCount = 6,
                GrammyWins = 1,
                GrammyNominations = 2,
                MonthlyListeners = 203000,
                ListenersChange = 2.1,
                Rating = 4.5,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 80,
                        Album = "Night Ferry",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2026, 9, 8),
                        Award = "Nominated",
                        Duration = 33,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 10.99,
                        Sold = 2500,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 465, Number = 1, Title = "Distant Lighthouse", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 278, Recorded = new DateTime(2025, 12, 26), Popularity = 100, Plays = 399442, Rating = 3, Likes = 830 },
                            new JazzSong() { ID = 466, Number = 2, Title = "Footprints at Sundown", Composer = "T. Herrera, L. Novak", Type = "Instrumental", Duration = 409, Recorded = new DateTime(2025, 12, 26), Popularity = 51, Plays = 202911, Rating = 5, Likes = 590 },
                            new JazzSong() { ID = 467, Number = 3, Title = "Second Garden", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 422, Recorded = new DateTime(2025, 12, 27), Popularity = 36, Plays = 142554, Rating = 4.5, Likes = 390 },
                            new JazzSong() { ID = 468, Number = 4, Title = "Ferry at Dawn", Composer = "T. Herrera, D. Reyes", Type = "Instrumental", Duration = 349, Recorded = new DateTime(2025, 12, 27), Popularity = 80, Plays = 321392, Rating = 3.5, Likes = 1000 },
                            new JazzSong() { ID = 469, Number = 5, Title = "Tender Rooftops", Composer = "T. Herrera, J. Banda", Type = "Instrumental", Duration = 499, Recorded = new DateTime(2025, 12, 28), Popularity = 67, Plays = 268717, Rating = 4.5, Likes = 730 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 81,
                        Album = "Sky Over Bogotá",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2023, 4, 1),
                        Award = "Grammy winner",
                        Duration = 35,
                        Tracks = 6,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 11.99,
                        Sold = 5100,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 459, Number = 1, Title = "Easy Mirrors", Composer = "T. Herrera, R. Silva", Type = "Instrumental", Duration = 266, Recorded = new DateTime(2022, 7, 27), Popularity = 80, Plays = 813266, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 460, Number = 2, Title = "Crooked Mirrors", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 379, Recorded = new DateTime(2022, 7, 27), Popularity = 51, Plays = 513844, Rating = 3, Likes = 1200 },
                            new JazzSong() { ID = 461, Number = 3, Title = "Shuffle at Noon", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 366, Recorded = new DateTime(2022, 7, 28), Popularity = 26, Plays = 260173, Rating = 4, Likes = 640 },
                            new JazzSong() { ID = 462, Number = 4, Title = "Signal at Dusk", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 388, Recorded = new DateTime(2022, 7, 28), Popularity = 82, Plays = 830276, Rating = 4.5, Likes = 2600 },
                            new JazzSong() { ID = 463, Number = 5, Title = "Detour at Dawn", Composer = "T. Herrera, P. Ortiz", Type = "Instrumental", Duration = 365, Recorded = new DateTime(2022, 7, 29), Popularity = 100, Plays = 1013280, Rating = 5, Likes = 2800 },
                            new JazzSong() { ID = 464, Number = 6, Title = "Second Shuffle", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 310, Recorded = new DateTime(2022, 7, 29), Popularity = 64, Plays = 652732, Rating = 3.5, Likes = 1400 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 82,
                        Album = "Magdalena River",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2020, 6, 8),
                        Award = null,
                        Duration = 21,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 10.99,
                        Sold = 5400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 455, Number = 1, Title = "Lanterns at Last Call", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 374, Recorded = new DateTime(2019, 9, 13), Popularity = 89, Plays = 748371, Rating = 5, Likes = 1800 },
                            new JazzSong() { ID = 456, Number = 2, Title = "The Hidden Tide", Composer = "T. Herrera, K. Sato", Type = "Instrumental", Duration = 349, Recorded = new DateTime(2019, 9, 13), Popularity = 58, Plays = 486473, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 457, Number = 3, Title = "Lanterns at Midnight", Composer = "T. Herrera, M. Laurent", Type = "Instrumental", Duration = 227, Recorded = new DateTime(2019, 9, 14), Popularity = 100, Plays = 843866, Rating = 3.5, Likes = 2500 },
                            new JazzSong() { ID = 458, Number = 4, Title = "Letters at Dusk", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 321, Recorded = new DateTime(2019, 9, 14), Popularity = 54, Plays = 452622, Rating = 4, Likes = 890 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 83,
                        Album = "Bamboo Flute Tales",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2018, 9, 5),
                        Award = null,
                        Duration = 32,
                        Tracks = 6,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 8.99,
                        Sold = 5100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 449, Number = 1, Title = "Smoky Sunrise", Composer = "Tomás Herrera", Type = "Vocal", Duration = 221, Recorded = new DateTime(2018, 1, 11), Popularity = 94, Plays = 491874, Rating = 4, Likes = 1400 },
                            new JazzSong() { ID = 450, Number = 2, Title = "Golden Sunrise", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 256, Recorded = new DateTime(2018, 1, 11), Popularity = 100, Plays = 521427, Rating = 3.5, Likes = 1500 },
                            new JazzSong() { ID = 451, Number = 3, Title = "Velvet Riverside", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 364, Recorded = new DateTime(2018, 1, 12), Popularity = 88, Plays = 459306, Rating = 4.5, Likes = 1000 },
                            new JazzSong() { ID = 452, Number = 4, Title = "The Electric Detour", Composer = "Tomás Herrera", Type = "Vocal", Duration = 228, Recorded = new DateTime(2018, 1, 12), Popularity = 24, Plays = 124647, Rating = 5, Likes = 280 },
                            new JazzSong() { ID = 453, Number = 5, Title = "Blue Bridge", Composer = "Tomás Herrera", Type = "Vocal", Duration = 415, Recorded = new DateTime(2018, 1, 13), Popularity = 67, Plays = 347878, Rating = 4, Likes = 1000 },
                            new JazzSong() { ID = 454, Number = 6, Title = "Quiet Promenade", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 410, Recorded = new DateTime(2018, 1, 13), Popularity = 74, Plays = 387409, Rating = 4, Likes = 1100 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 84,
                        Album = "Cumbia Moon",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2015, 6, 10),
                        Award = null,
                        Duration = 24,
                        Tracks = 4,
                        Rating = 4,
                        Format = "Digital",
                        Price = 7.99,
                        Sold = 6700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 445, Number = 1, Title = "Ballad for Ama", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 390, Recorded = new DateTime(2014, 9, 24), Popularity = 32, Plays = 294272, Rating = 4.5, Likes = 560 },
                            new JazzSong() { ID = 446, Number = 2, Title = "Smoky Morning", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 349, Recorded = new DateTime(2014, 9, 24), Popularity = 100, Plays = 928319, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 447, Number = 3, Title = "Quiet Rooftops", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 234, Recorded = new DateTime(2014, 9, 25), Popularity = 58, Plays = 537631, Rating = 4.5, Likes = 1300 },
                            new JazzSong() { ID = 448, Number = 4, Title = "Lighthouse for Josephine", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 466, Recorded = new DateTime(2014, 9, 25), Popularity = 86, Plays = 802392, Rating = 4.5, Likes = 2300 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 85,
                        Album = "Andes Breath",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2012, 11, 21),
                        Award = null,
                        Duration = 38,
                        Tracks = 6,
                        Rating = 4,
                        Format = "Digital",
                        Price = 9.99,
                        Sold = 7700,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 439, Number = 1, Title = "Amber Tide", Composer = "Traditional, arr. T. Herrera", Type = "Instrumental", Duration = 391, Recorded = new DateTime(2012, 5, 4), Popularity = 60, Plays = 828117, Rating = 3.5, Likes = 1900 },
                            new JazzSong() { ID = 440, Number = 2, Title = "Midnight Window", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 452, Recorded = new DateTime(2012, 5, 4), Popularity = 34, Plays = 470011, Rating = 5, Likes = 870 },
                            new JazzSong() { ID = 441, Number = 3, Title = "Sleepless Lanterns", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 320, Recorded = new DateTime(2012, 5, 5), Popularity = 81, Plays = 1109284, Rating = 3.5, Likes = 3400 },
                            new JazzSong() { ID = 442, Number = 4, Title = "The Crooked Signal", Composer = "T. Herrera, N. Haddad", Type = "Instrumental", Duration = 299, Recorded = new DateTime(2012, 5, 5), Popularity = 42, Plays = 579983, Rating = 4, Likes = 1200 },
                            new JazzSong() { ID = 443, Number = 5, Title = "Painted Interlude", Composer = "T. Herrera, K. Sato", Type = "Instrumental", Duration = 363, Recorded = new DateTime(2012, 5, 6), Popularity = 100, Plays = 1377378, Rating = 4.5, Likes = 4200 },
                            new JazzSong() { ID = 444, Number = 6, Title = "Gentle Crossing", Composer = "Tomás Herrera", Type = "Instrumental", Duration = 443, Recorded = new DateTime(2012, 5, 6), Popularity = 33, Plays = 454131, Rating = 4.5, Likes = 890 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 13,
                Artist = "Vera Lindqvist",
                Instrument = "Alto saxophone",
                Photo = null,
                Style = "Jazz Fusion",
                Origin = "Gothenburg, Sweden",
                Debut = 2014,
                Status = "In Studio",
                TourStart = new DateTime(2027, 4, 2),
                TourEnd = new DateTime(2027, 5, 16),
                AlbumCount = 5,
                GrammyWins = 0,
                GrammyNominations = 2,
                MonthlyListeners = 187000,
                ListenersChange = 1.3,
                Rating = 3.5,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 86,
                        Album = "Quiet Embers",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2026, 7, 12),
                        Award = "Nominated",
                        Duration = 33,
                        Tracks = 6,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 12.99,
                        Sold = 5800,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 494, Number = 1, Title = "Bright Steps", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 402, Recorded = new DateTime(2026, 1, 10), Popularity = 68, Plays = 546458, Rating = 5, Likes = 1100 },
                            new JazzSong() { ID = 495, Number = 2, Title = "Lighthouse for Josephine", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 290, Recorded = new DateTime(2026, 1, 10), Popularity = 44, Plays = 353435, Rating = 5, Likes = 770 },
                            new JazzSong() { ID = 496, Number = 3, Title = "The Painted Carousel", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 232, Recorded = new DateTime(2026, 1, 11), Popularity = 100, Plays = 808397, Rating = 4.5, Likes = 1700 },
                            new JazzSong() { ID = 497, Number = 4, Title = "Amber Morning", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 468, Recorded = new DateTime(2026, 1, 11), Popularity = 43, Plays = 351059, Rating = 5, Likes = 980 },
                            new JazzSong() { ID = 498, Number = 5, Title = "Indigo Groove", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 279, Recorded = new DateTime(2026, 1, 12), Popularity = 69, Plays = 557804, Rating = 3, Likes = 1600 },
                            new JazzSong() { ID = 499, Number = 6, Title = "Rain for Lucia", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 331, Recorded = new DateTime(2026, 1, 12), Popularity = 67, Plays = 544422, Rating = 3.5, Likes = 1200 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 87,
                        Album = "Fjord Light",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2023, 3, 10),
                        Award = null,
                        Duration = 20,
                        Tracks = 4,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 12.99,
                        Sold = 5800,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 490, Number = 1, Title = "The Gentle Lighthouse", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 330, Recorded = new DateTime(2022, 6, 23), Popularity = 32, Plays = 306344, Rating = 4.5, Likes = 890 },
                            new JazzSong() { ID = 491, Number = 2, Title = "Daydream for Theo", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 210, Recorded = new DateTime(2022, 6, 23), Popularity = 100, Plays = 970164, Rating = 4.5, Likes = 3000 },
                            new JazzSong() { ID = 492, Number = 3, Title = "Steps at Noon", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 417, Recorded = new DateTime(2022, 6, 24), Popularity = 72, Plays = 700330, Rating = 4.5, Likes = 1900 },
                            new JazzSong() { ID = 493, Number = 4, Title = "Weightless Lanterns", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 215, Recorded = new DateTime(2022, 6, 24), Popularity = 30, Plays = 292586, Rating = 3.5, Likes = 680 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 88,
                        Album = "Göta Canal",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2020, 10, 1),
                        Award = null,
                        Duration = 43,
                        Tracks = 7,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 9.99,
                        Sold = 1600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 483, Number = 1, Title = "Dusty Garden", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 374, Recorded = new DateTime(2020, 2, 24), Popularity = 84, Plays = 223715, Rating = 4, Likes = 460 },
                            new JazzSong() { ID = 484, Number = 2, Title = "Interlude for Josephine", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 329, Recorded = new DateTime(2020, 2, 24), Popularity = 49, Plays = 130605, Rating = 4, Likes = 340 },
                            new JazzSong() { ID = 485, Number = 3, Title = "Mirrors at Dusk", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 434, Recorded = new DateTime(2020, 2, 25), Popularity = 63, Plays = 166937, Rating = 4, Likes = 430 },
                            new JazzSong() { ID = 486, Number = 4, Title = "Steps for Mabel", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 352, Recorded = new DateTime(2020, 2, 25), Popularity = 100, Plays = 266129, Rating = 3.5, Likes = 520 },
                            new JazzSong() { ID = 487, Number = 5, Title = "Groove at Daybreak", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 269, Recorded = new DateTime(2020, 2, 26), Popularity = 44, Plays = 115862, Rating = 4.5, Likes = 250 },
                            new JazzSong() { ID = 488, Number = 6, Title = "Amber Reverie", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 498, Recorded = new DateTime(2020, 2, 26), Popularity = 98, Plays = 259998, Rating = 4, Likes = 820 },
                            new JazzSong() { ID = 489, Number = 7, Title = "Indigo Promenade", Composer = "Traditional, arr. V. Lindqvist", Type = "Instrumental", Duration = 301, Recorded = new DateTime(2020, 2, 27), Popularity = 72, Plays = 191438, Rating = 4.5, Likes = 550 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 89,
                        Album = "Saltwater Reeds",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2017, 4, 5),
                        Award = "Nominated",
                        Duration = 34,
                        Tracks = 6,
                        Rating = 5,
                        Format = "LP, CD, Digital",
                        Price = 6.99,
                        Sold = 4200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 477, Number = 1, Title = "Little Detour", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 430, Recorded = new DateTime(2016, 8, 16), Popularity = 82, Plays = 294391, Rating = 4, Likes = 700 },
                            new JazzSong() { ID = 478, Number = 2, Title = "Smoky Rain", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 508, Recorded = new DateTime(2016, 8, 16), Popularity = 71, Plays = 256254, Rating = 4.5, Likes = 480 },
                            new JazzSong() { ID = 479, Number = 3, Title = "Tender Embers", Composer = "V. Lindqvist, K. Sato", Type = "Instrumental", Duration = 225, Recorded = new DateTime(2016, 8, 17), Popularity = 48, Plays = 171327, Rating = 3.5, Likes = 410 },
                            new JazzSong() { ID = 480, Number = 4, Title = "Amber Carousel", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 222, Recorded = new DateTime(2016, 8, 17), Popularity = 100, Plays = 359176, Rating = 3, Likes = 1100 },
                            new JazzSong() { ID = 481, Number = 5, Title = "Dusty Embers", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 370, Recorded = new DateTime(2016, 8, 18), Popularity = 88, Plays = 316771, Rating = 4.5, Likes = 680 },
                            new JazzSong() { ID = 482, Number = 6, Title = "Wandering Reverie", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 282, Recorded = new DateTime(2016, 8, 18), Popularity = 30, Plays = 107223, Rating = 4.5, Likes = 320 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 90,
                        Album = "West Coast Lines",
                        Label = "Northlight Jazz",
                        Cover = null,
                        Released = new DateTime(2014, 3, 7),
                        Award = null,
                        Duration = 41,
                        Tracks = 7,
                        Rating = 4.5,
                        Format = "CD, Digital",
                        Price = 12.99,
                        Sold = 4200,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 470, Number = 1, Title = "Corners at Noon", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 213, Recorded = new DateTime(2013, 8, 31), Popularity = 26, Plays = 139765, Rating = 4, Likes = 310 },
                            new JazzSong() { ID = 471, Number = 2, Title = "Tide at Twilight", Composer = "Vera Lindqvist", Type = "Instrumental", Duration = 215, Recorded = new DateTime(2013, 8, 31), Popularity = 51, Plays = 281801, Rating = 3.5, Likes = 870 },
                            new JazzSong() { ID = 472, Number = 3, Title = "Gentle Ferry", Composer = "Traditional, arr. V. Lindqvist", Type = "Vocal", Duration = 500, Recorded = new DateTime(2013, 9, 1), Popularity = 24, Plays = 133991, Rating = 4.5, Likes = 300 },
                            new JazzSong() { ID = 473, Number = 4, Title = "The Gentle Lanterns", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 316, Recorded = new DateTime(2013, 9, 1), Popularity = 75, Plays = 409535, Rating = 3, Likes = 1100 },
                            new JazzSong() { ID = 474, Number = 5, Title = "The Blue Letters", Composer = "Traditional, arr. V. Lindqvist", Type = "Vocal", Duration = 280, Recorded = new DateTime(2013, 9, 2), Popularity = 95, Plays = 521368, Rating = 4.5, Likes = 1000 },
                            new JazzSong() { ID = 475, Number = 6, Title = "Silver Morning", Composer = "Vera Lindqvist", Type = "Vocal", Duration = 505, Recorded = new DateTime(2013, 9, 2), Popularity = 100, Plays = 547477, Rating = 4, Likes = 1100 },
                            new JazzSong() { ID = 476, Number = 7, Title = "Restless Avenue", Composer = "Traditional, arr. V. Lindqvist", Type = "Instrumental", Duration = 452, Recorded = new DateTime(2013, 9, 3), Popularity = 34, Plays = 188734, Rating = 4, Likes = 520 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 14,
                Artist = "Zofia Nowak",
                Instrument = "Violin",
                Photo = null,
                Style = "Cool Jazz",
                Origin = "Kraków, Poland",
                Debut = 2010,
                Status = "On Break",
                TourStart = null,
                TourEnd = null,
                AlbumCount = 8,
                GrammyWins = 1,
                GrammyNominations = 3,
                MonthlyListeners = 152000,
                ListenersChange = -1.8,
                Rating = 4,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 91,
                        Album = "Second Chances",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2026, 2, 3),
                        Award = "Nominated",
                        Duration = 20,
                        Tracks = 4,
                        Rating = 4,
                        Format = "CD, Digital",
                        Price = 7.99,
                        Sold = 1300,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 536, Number = 1, Title = "Crooked Detour", Composer = "Z. Nowak, L. Novak", Type = "Instrumental", Duration = 247, Recorded = new DateTime(2025, 6, 9), Popularity = 65, Plays = 143228, Rating = 5, Likes = 340 },
                            new JazzSong() { ID = 537, Number = 2, Title = "Lazy Embers", Composer = "Traditional, arr. Z. Nowak", Type = "Instrumental", Duration = 212, Recorded = new DateTime(2025, 6, 9), Popularity = 34, Plays = 74341, Rating = 4, Likes = 140 },
                            new JazzSong() { ID = 538, Number = 3, Title = "The Midnight Lanterns", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 442, Recorded = new DateTime(2025, 6, 10), Popularity = 100, Plays = 219253, Rating = 4, Likes = 420 },
                            new JazzSong() { ID = 539, Number = 4, Title = "Harbor for Lucia", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 301, Recorded = new DateTime(2025, 6, 10), Popularity = 79, Plays = 174161, Rating = 3.5, Likes = 390 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 92,
                        Album = "Glass Garden",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2024, 12, 28),
                        Award = "Grammy winner",
                        Duration = 24,
                        Tracks = 4,
                        Rating = 4.5,
                        Format = "LP, CD, Digital",
                        Price = 8.99,
                        Sold = 5100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 532, Number = 1, Title = "Tender Detour", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 346, Recorded = new DateTime(2024, 6, 6), Popularity = 92, Plays = 818195, Rating = 4, Likes = 1500 },
                            new JazzSong() { ID = 533, Number = 2, Title = "Midnight Ballad", Composer = "Traditional, arr. Z. Nowak", Type = "Vocal", Duration = 408, Recorded = new DateTime(2024, 6, 6), Popularity = 46, Plays = 406614, Rating = 4.5, Likes = 1200 },
                            new JazzSong() { ID = 534, Number = 3, Title = "Restless Serenade", Composer = "Z. Nowak, R. Silva", Type = "Instrumental", Duration = 395, Recorded = new DateTime(2024, 6, 7), Popularity = 100, Plays = 889371, Rating = 3.5, Likes = 2500 },
                            new JazzSong() { ID = 535, Number = 4, Title = "Golden Tide", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 263, Recorded = new DateTime(2024, 6, 7), Popularity = 84, Plays = 747037, Rating = 5, Likes = 2000 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 93,
                        Album = "Rain Delay",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2021, 5, 5),
                        Award = null,
                        Duration = 41,
                        Tracks = 7,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 5.99,
                        Sold = 4100,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 525, Number = 1, Title = "Quiet Garden", Composer = "Traditional, arr. Z. Nowak", Type = "Instrumental", Duration = 313, Recorded = new DateTime(2020, 8, 12), Popularity = 21, Plays = 99117, Rating = 3.5, Likes = 210 },
                            new JazzSong() { ID = 526, Number = 2, Title = "The Crooked Footprints", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 335, Recorded = new DateTime(2020, 8, 12), Popularity = 79, Plays = 375866, Rating = 3.5, Likes = 720 },
                            new JazzSong() { ID = 527, Number = 3, Title = "Smoky Morning", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 309, Recorded = new DateTime(2020, 8, 13), Popularity = 94, Plays = 446146, Rating = 4.5, Likes = 1200 },
                            new JazzSong() { ID = 528, Number = 4, Title = "Blue Garden", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 327, Recorded = new DateTime(2020, 8, 13), Popularity = 100, Plays = 474337, Rating = 5, Likes = 1000 },
                            new JazzSong() { ID = 529, Number = 5, Title = "Alley at Sundown", Composer = "Traditional, arr. Z. Nowak", Type = "Instrumental", Duration = 497, Recorded = new DateTime(2020, 8, 14), Popularity = 86, Plays = 409031, Rating = 4.5, Likes = 950 },
                            new JazzSong() { ID = 530, Number = 6, Title = "Indigo Lanterns", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 452, Recorded = new DateTime(2020, 8, 14), Popularity = 98, Plays = 464480, Rating = 4, Likes = 1200 },
                            new JazzSong() { ID = 531, Number = 7, Title = "Garden for Hana", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 222, Recorded = new DateTime(2020, 8, 15), Popularity = 59, Plays = 280764, Rating = 4.5, Likes = 720 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 94,
                        Album = "Indigo Avenue",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2019, 3, 21),
                        Award = null,
                        Duration = 24,
                        Tracks = 4,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 3400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 521, Number = 1, Title = "The Hidden Steps", Composer = "Zofia Nowak", Type = "Vocal", Duration = 302, Recorded = new DateTime(2018, 8, 24), Popularity = 34, Plays = 183440, Rating = 4, Likes = 410 },
                            new JazzSong() { ID = 522, Number = 2, Title = "Bright Harbor", Composer = "Zofia Nowak", Type = "Vocal", Duration = 495, Recorded = new DateTime(2018, 8, 24), Popularity = 100, Plays = 544168, Rating = 3.5, Likes = 1400 },
                            new JazzSong() { ID = 523, Number = 3, Title = "Amber Letters", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 402, Recorded = new DateTime(2018, 8, 25), Popularity = 40, Plays = 220084, Rating = 3.5, Likes = 470 },
                            new JazzSong() { ID = 524, Number = 4, Title = "Tide for Josephine", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 241, Recorded = new DateTime(2018, 8, 25), Popularity = 77, Plays = 420164, Rating = 4, Likes = 950 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 95,
                        Album = "Wawel Hill",
                        Label = "Meridian Records",
                        Cover = null,
                        Released = new DateTime(2017, 2, 24),
                        Award = null,
                        Duration = 36,
                        Tracks = 6,
                        Rating = 3.5,
                        Format = "CD, Digital",
                        Price = 10.99,
                        Sold = 4500,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 515, Number = 1, Title = "Crooked Steps", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 321, Recorded = new DateTime(2016, 7, 25), Popularity = 74, Plays = 570636, Rating = 4, Likes = 1800 },
                            new JazzSong() { ID = 516, Number = 2, Title = "Crooked Garden", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 333, Recorded = new DateTime(2016, 7, 25), Popularity = 94, Plays = 725692, Rating = 4, Likes = 1900 },
                            new JazzSong() { ID = 517, Number = 3, Title = "Midnight Corners", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 388, Recorded = new DateTime(2016, 7, 26), Popularity = 88, Plays = 680271, Rating = 3, Likes = 1200 },
                            new JazzSong() { ID = 518, Number = 4, Title = "Smoky Reverie", Composer = "Z. Nowak, D. Reyes", Type = "Instrumental", Duration = 358, Recorded = new DateTime(2016, 7, 26), Popularity = 95, Plays = 732391, Rating = 4, Likes = 1700 },
                            new JazzSong() { ID = 519, Number = 5, Title = "Embers at Sundown", Composer = "Zofia Nowak", Type = "Vocal", Duration = 476, Recorded = new DateTime(2016, 7, 27), Popularity = 100, Plays = 774233, Rating = 4, Likes = 2000 },
                            new JazzSong() { ID = 520, Number = 6, Title = "Dusty Corners", Composer = "Z. Nowak, J. Banda", Type = "Instrumental", Duration = 302, Recorded = new DateTime(2016, 7, 27), Popularity = 37, Plays = 286909, Rating = 3.5, Likes = 770 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 96,
                        Album = "Krakowian Nights",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2015, 10, 14),
                        Award = null,
                        Duration = 36,
                        Tracks = 6,
                        Rating = 3.5,
                        Format = "LP, Digital",
                        Price = 9.99,
                        Sold = 1700,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 509, Number = 1, Title = "Crooked Interlude", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 224, Recorded = new DateTime(2015, 4, 7), Popularity = 84, Plays = 212437, Rating = 4.5, Likes = 450 },
                            new JazzSong() { ID = 510, Number = 2, Title = "Indigo Signal", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 484, Recorded = new DateTime(2015, 4, 7), Popularity = 71, Plays = 180165, Rating = 3.5, Likes = 350 },
                            new JazzSong() { ID = 511, Number = 3, Title = "Lazy Rooftops", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 254, Recorded = new DateTime(2015, 4, 8), Popularity = 87, Plays = 219209, Rating = 3.5, Likes = 570 },
                            new JazzSong() { ID = 512, Number = 4, Title = "Silver Lighthouse", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 212, Recorded = new DateTime(2015, 4, 8), Popularity = 85, Plays = 215687, Rating = 4, Likes = 680 },
                            new JazzSong() { ID = 513, Number = 5, Title = "Smoky Shadows", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 508, Recorded = new DateTime(2015, 4, 9), Popularity = 55, Plays = 137768, Rating = 4, Likes = 380 },
                            new JazzSong() { ID = 514, Number = 6, Title = "Amber Detour", Composer = "Zofia Nowak", Type = "Vocal", Duration = 497, Recorded = new DateTime(2015, 4, 9), Popularity = 100, Plays = 252405, Rating = 5, Likes = 630 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 97,
                        Album = "Old Town Strings",
                        Label = "Lantern Street Records",
                        Cover = null,
                        Released = new DateTime(2012, 1, 15),
                        Award = null,
                        Duration = 28,
                        Tracks = 4,
                        Rating = 4,
                        Format = "Digital",
                        Price = 6.99,
                        Sold = 2400,
                        Favorite = true,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 505, Number = 1, Title = "Avenue at Noon", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 287, Recorded = new DateTime(2011, 6, 8), Popularity = 93, Plays = 400621, Rating = 3.5, Likes = 1100 },
                            new JazzSong() { ID = 506, Number = 2, Title = "Rain for Hana", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 490, Recorded = new DateTime(2011, 6, 8), Popularity = 100, Plays = 429796, Rating = 4.5, Likes = 1400 },
                            new JazzSong() { ID = 507, Number = 3, Title = "The Distant Crossing", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 478, Recorded = new DateTime(2011, 6, 9), Popularity = 56, Plays = 240874, Rating = 4.5, Likes = 650 },
                            new JazzSong() { ID = 508, Number = 4, Title = "Carousel at Noon", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 432, Recorded = new DateTime(2011, 6, 9), Popularity = 67, Plays = 286848, Rating = 3.5, Likes = 640 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 98,
                        Album = "Vistula Waltz",
                        Label = "Velvet Hour Records",
                        Cover = null,
                        Released = new DateTime(2010, 10, 12),
                        Award = "Nominated",
                        Duration = 35,
                        Tracks = 5,
                        Rating = 4.5,
                        Format = "Digital",
                        Price = 7.99,
                        Sold = 1900,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 500, Number = 1, Title = "Reverie at Dusk", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 407, Recorded = new DateTime(2010, 3, 26), Popularity = 39, Plays = 143196, Rating = 3.5, Likes = 290 },
                            new JazzSong() { ID = 501, Number = 2, Title = "Lanterns at Dusk", Composer = "Z. Nowak, R. Silva", Type = "Vocal", Duration = 500, Recorded = new DateTime(2010, 3, 26), Popularity = 92, Plays = 334240, Rating = 5, Likes = 810 },
                            new JazzSong() { ID = 502, Number = 3, Title = "Golden Harbor", Composer = "Zofia Nowak", Type = "Instrumental", Duration = 233, Recorded = new DateTime(2010, 3, 27), Popularity = 75, Plays = 273388, Rating = 4, Likes = 500 },
                            new JazzSong() { ID = 503, Number = 4, Title = "Indigo Detour", Composer = "Zofia Nowak", Type = "Vocal", Duration = 429, Recorded = new DateTime(2010, 3, 27), Popularity = 95, Plays = 345997, Rating = 4.5, Likes = 1100 },
                            new JazzSong() { ID = 504, Number = 5, Title = "Rooftops for Marigold", Composer = "Zofia Nowak", Type = "Vocal", Duration = 506, Recorded = new DateTime(2010, 3, 28), Popularity = 100, Plays = 363055, Rating = 4, Likes = 920 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 15,
                Artist = "Yusuf Demir",
                Instrument = "Bass clarinet",
                Photo = null,
                Style = "Jazz Fusion",
                Origin = "Istanbul, Turkey",
                Debut = 2019,
                Status = "In Studio",
                TourStart = new DateTime(2027, 6, 4),
                TourEnd = new DateTime(2027, 7, 11),
                AlbumCount = 2,
                GrammyWins = 0,
                GrammyNominations = 0,
                MonthlyListeners = 118000,
                ListenersChange = 5.6,
                Rating = 3,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 99,
                        Album = "Galata Steps",
                        Label = "Night Ferry Music",
                        Cover = null,
                        Released = new DateTime(2026, 7, 25),
                        Award = null,
                        Duration = 49,
                        Tracks = 7,
                        Rating = 4,
                        Format = "LP, CD, Digital",
                        Price = 9.99,
                        Sold = 3400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 546, Number = 1, Title = "Faded Window", Composer = "Traditional, arr. Y. Demir", Type = "Instrumental", Duration = 329, Recorded = new DateTime(2026, 1, 5), Popularity = 49, Plays = 188430, Rating = 4, Likes = 490 },
                            new JazzSong() { ID = 547, Number = 2, Title = "Blue Harbor", Composer = "Yusuf Demir", Type = "Vocal", Duration = 333, Recorded = new DateTime(2026, 1, 5), Popularity = 97, Plays = 373384, Rating = 3.5, Likes = 1100 },
                            new JazzSong() { ID = 548, Number = 3, Title = "Wandering Alley", Composer = "Yusuf Demir", Type = "Vocal", Duration = 485, Recorded = new DateTime(2026, 1, 6), Popularity = 100, Plays = 383233, Rating = 4.5, Likes = 1100 },
                            new JazzSong() { ID = 549, Number = 4, Title = "Painted Harbor", Composer = "Yusuf Demir", Type = "Vocal", Duration = 484, Recorded = new DateTime(2026, 1, 6), Popularity = 75, Plays = 287540, Rating = 4, Likes = 660 },
                            new JazzSong() { ID = 550, Number = 5, Title = "Blue Interlude", Composer = "Yusuf Demir", Type = "Instrumental", Duration = 482, Recorded = new DateTime(2026, 1, 7), Popularity = 39, Plays = 148568, Rating = 4.5, Likes = 290 },
                            new JazzSong() { ID = 551, Number = 6, Title = "Restless Sunrise", Composer = "Yusuf Demir", Type = "Vocal", Duration = 424, Recorded = new DateTime(2026, 1, 7), Popularity = 56, Plays = 216525, Rating = 4, Likes = 400 },
                            new JazzSong() { ID = 552, Number = 7, Title = "Restless Crossing", Composer = "Traditional, arr. Y. Demir", Type = "Vocal", Duration = 413, Recorded = new DateTime(2026, 1, 8), Popularity = 58, Plays = 221567, Rating = 5, Likes = 690 }
                        }
                    },
                    new JazzAlbum()
                    {
                        ID = 100,
                        Album = "Bosphorus Blue",
                        Label = "Blue Harbor Music",
                        Cover = null,
                        Released = new DateTime(2019, 6, 26),
                        Award = null,
                        Duration = 30,
                        Tracks = 6,
                        Rating = 4,
                        Format = "LP, Digital",
                        Price = 6.99,
                        Sold = 1600,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 540, Number = 1, Title = "Midnight Daydream", Composer = "Yusuf Demir", Type = "Instrumental", Duration = 218, Recorded = new DateTime(2018, 11, 3), Popularity = 80, Plays = 268052, Rating = 3.5, Likes = 730 },
                            new JazzSong() { ID = 541, Number = 2, Title = "The Velvet Shadows", Composer = "Y. Demir, R. Silva", Type = "Vocal", Duration = 221, Recorded = new DateTime(2018, 11, 3), Popularity = 59, Plays = 197108, Rating = 4, Likes = 430 },
                            new JazzSong() { ID = 542, Number = 3, Title = "Weightless Corners", Composer = "Yusuf Demir", Type = "Instrumental", Duration = 288, Recorded = new DateTime(2018, 11, 4), Popularity = 48, Plays = 161008, Rating = 4, Likes = 350 },
                            new JazzSong() { ID = 543, Number = 4, Title = "Blue Lullaby", Composer = "Yusuf Demir", Type = "Instrumental", Duration = 408, Recorded = new DateTime(2018, 11, 4), Popularity = 44, Plays = 147788, Rating = 4, Likes = 340 },
                            new JazzSong() { ID = 544, Number = 5, Title = "Rusty Daydream", Composer = "Y. Demir, J. Banda", Type = "Instrumental", Duration = 397, Recorded = new DateTime(2018, 11, 5), Popularity = 48, Plays = 160190, Rating = 3.5, Likes = 440 },
                            new JazzSong() { ID = 545, Number = 6, Title = "Alley at Noon", Composer = "Yusuf Demir", Type = "Instrumental", Duration = 243, Recorded = new DateTime(2018, 11, 5), Popularity = 100, Plays = 333496, Rating = 3.5, Likes = 780 }
                        }
                    }
                }
            });
            Add(new JazzArtist()
            {
                ID = 16,
                Artist = "Uma Krishnan",
                Instrument = "Vocals",
                Photo = null,
                Style = "Vocal Jazz",
                Origin = "Chennai, India",
                Debut = 2021,
                Status = "On Break",
                TourStart = null,
                TourEnd = null,
                AlbumCount = 1,
                GrammyWins = 0,
                GrammyNominations = 0,
                MonthlyListeners = 94000,
                ListenersChange = -0.4,
                Rating = 3.5,
                Favorite = false,
                Albums = new List<JazzAlbum>
                {
                    new JazzAlbum()
                    {
                        ID = 101,
                        Album = "Monsoon Letters",
                        Label = "Cobalt Line",
                        Cover = null,
                        Released = new DateTime(2025, 1, 26),
                        Award = null,
                        Duration = 23,
                        Tracks = 4,
                        Rating = 3,
                        Format = "LP, CD, Digital",
                        Price = 6.99,
                        Sold = 2400,
                        Favorite = false,
                        Songs = new List<JazzSong>
                        {
                            new JazzSong() { ID = 553, Number = 1, Title = "Blue Stroll", Composer = "Uma Krishnan", Type = "Vocal", Duration = 272, Recorded = new DateTime(2024, 6, 16), Popularity = 25, Plays = 104813, Rating = 5, Likes = 200 },
                            new JazzSong() { ID = 554, Number = 2, Title = "Gentle Garden", Composer = "U. Krishnan, P. Ortiz", Type = "Vocal", Duration = 271, Recorded = new DateTime(2024, 6, 16), Popularity = 36, Plays = 151111, Rating = 4, Likes = 420 },
                            new JazzSong() { ID = 555, Number = 3, Title = "Velvet Promenade", Composer = "Uma Krishnan", Type = "Vocal", Duration = 460, Recorded = new DateTime(2024, 6, 17), Popularity = 100, Plays = 415315, Rating = 4.5, Likes = 1300 },
                            new JazzSong() { ID = 556, Number = 4, Title = "Blues at Daybreak", Composer = "U. Krishnan, R. Silva", Type = "Vocal", Duration = 364, Recorded = new DateTime(2024, 6, 17), Popularity = 45, Plays = 186024, Rating = 4, Likes = 510 }
                        }
                    }
                }
            });
        }
    }
}
