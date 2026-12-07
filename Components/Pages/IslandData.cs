using MyIslands;

namespace DiscoverBahamas.Components
{
    public static class IslandData
    {
        public static List<IslandModel> Islands = new()
        {
            new IslandModel
            {
                Name = "New Providence",
                Image = "/images/new-providence.jpg",
                Description = "The capital island of The Bahamas and home to Nassau.",
                Region = "Northern Bahamas",
                Capital = "Nassau",
                Attractions = new[]
                {
                    "Atlantis Paradise Island",
                    "Cable Beach",
                    "Queen's Staircase"
                }
            },

            new IslandModel
            {
                Name = "Abaco",
                Image = "/images/abaco.jpg",
                Description = "Known for boating, fishing, and beautiful cays.",
                Region = "Northern Bahamas",
                Capital = "Marsh Harbour",
                Attractions = new[]
                {
                    "Hope Town Lighthouse",
                    "Tahiti Beach",
                    "Elbow Cay"
                }
            },

            new IslandModel
            {
                Name = "Eleuthera",
                Image = "/images/eleuthera.jpg",
                Description = "Known for pink sand beaches and dramatic scenery.",
                Region = "Central Bahamas",
                Capital = "Governor's Harbour",
                Attractions = new[]
                {
                    "Glass Window Bridge",
                    "Preacher's Cave",
                    "Pink Sand Beach"
                }
            }

,
            new IslandModel
            {
                Name = "Andros",
                Image = "/images/andros.jpg",
                Description = "The largest island in The Bahamas, famous for blue holes and fishing.",
                Region = "Northern Bahamas",
                Capital = "Nicholls Town",
                Attractions = new[]
                {
                    "Blue Holes",
                    "Andros Barrier Reef",
                    "Morgan's Bluff"
                }
            },

            new IslandModel
            {
                Name = "Exuma",
                Image = "/images/exuma.jpg",
                Description = "Known for crystal-clear waters and swimming pigs.",
                Region = "Southern Bahamas",
                Capital = "George Town",
                Attractions = new[]
                {
                    "Swimming Pigs",
                    "Thunderball Grotto",
                    "Exuma Cays Land and Sea Park"
                }
            },

            new IslandModel
            {
                Name = "Long Island",
                Image = "/images/long-island.jpg",
                Description = "Home to the famous Dean's Blue Hole.",
                Region = "Southern Bahamas",
                Capital = "Clarence Town",
                Attractions = new[]
                {
                    "Dean's Blue Hole",
                    "Cape Santa Maria Beach",
                    "Columbus Point"
                }
            }

            ,
            new IslandModel
            {
                Name = "Bimini",
                Image = "/images/bimini.jpg",
                Description = "Known as the sportfishing capital of The Bahamas.",
                Region = "Northern Bahamas",
                Capital = "Alice Town",
                Attractions = new[]
                {
                    "Bimini Road",
                    "Healing Hole",
                    "Dolphin Encounters"
                }
            },

            new IslandModel
            {
                Name = "Berry Islands",
                Image = "/images/berry-islands.jpg",
                Description = "A chain of beautiful islands known for boating and fishing.",
                Region = "Northern Bahamas",
                Capital = "Bullocks Harbour",
                Attractions = new[]
                {
                    "Chub Cay",
                    "Great Harbour Cay",
                    "Blue Holes"
                }
            },

            new IslandModel
            {
                Name = "Cat Island",
                Image = "/images/cat-island.jpg",
                Description = "Home to Mount Alvernia, the highest point in The Bahamas.",
                Region = "Central Bahamas",
                Capital = "Arthur's Town",
                Attractions = new[]
                {
                    "Mount Alvernia",
                    "The Hermitage",
                    "Fernandez Bay"
                }
            },

            new IslandModel
            {
                Name = "Crooked Island",
                Image = "/images/crooked-island.jpg",
                Description = "A peaceful island rich in history and natural beauty.",
                Region = "Southern Bahamas",
                Capital = "Colonel Hill",
                Attractions = new[]
                {
                    "French Wells",
                    "Bird Rock Lighthouse",
                    "Pittstown Point"
                }
            },

            new IslandModel
            {
                Name = "Harbour Island",
                Image = "/images/harbour-island.jpg",
                Description = "Famous for its pink sand beaches and historic charm.",
                Region = "Central Bahamas",
                Capital = "Dunmore Town",
                Attractions = new[]
                {
                    "Pink Sands Beach",
                    "Dunmore Town",
                    "Government Dock"
                }
            }

            ,
            new IslandModel
            {
                Name = "Inagua",
                Image = "/images/inagua.jpg",
                Description = "Home to one of the world's largest flamingo colonies.",
                Region = "Southern Bahamas",
                Capital = "Matthew Town",
                Attractions = new[]
                {
                    "Inagua National Park",
                    "Flamingo Colonies",
                    "Morton Salt Ponds"
                }
            },

            new IslandModel
            {
                Name = "Mayaguana",
                Image = "/images/mayaguana.jpg",
                Description = "One of the least developed islands in The Bahamas.",
                Region = "Southern Bahamas",
                Capital = "Abraham's Bay",
                Attractions = new[]
                {
                    "Abraham's Bay",
                    "Booby Cay",
                    "Horse Pond Beach"
                }
            },

            new IslandModel
            {
                Name = "Ragged Island",
                Image = "/images/ragged-island.jpg",
                Description = "A remote island with strong fishing and boating traditions.",
                Region = "Southern Bahamas",
                Capital = "Duncan Town",
                Attractions = new[]
                {
                    "Duncan Town",
                    "Fishing Grounds",
                    "Historic Salt Ponds"
                }
            },

            new IslandModel
            {
                Name = "San Salvador",
                Image = "/images/san-salvador.jpg",
                Description = "Believed to be the first landing place of Christopher Columbus in the Americas.",
                Region = "Southern Bahamas",
                Capital = "Cockburn Town",
                Attractions = new[]
                {
                    "Watling's Castle",
                    "Dixon Hill Lighthouse",
                    "Grotto Beach"
                }
            },

            new IslandModel
            {
                Name = "Acklins",
                Image = "/images/acklins.jpg",
                Description = "A peaceful island known for fishing, beaches, and local culture.",
                Region = "Southern Bahamas",
                Capital = "Spring Point",
                Attractions = new[]
                {
                    "Spring Point",
                    "Fishing Flats",
                    "Ocean Beaches"
                }
            },

            new IslandModel
            {
                Name = "Great Guana Cay",
                Image = "/images/great-guana-cay.jpg",
                Description = "A popular destination for beach lovers, boaters, and fishing enthusiasts.",
                Region = "Northern Bahamas",
                Capital = "Great Guana Cay",
                Attractions = new[]
                {
                    "Nippers Beach",
                    "Atlantic Beach",
                    "Settlement Point"
                }
            }

        };

        public static IslandModel? GetIslandByName(string? name)
        {
            return Islands.FirstOrDefault(i =>
                i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}