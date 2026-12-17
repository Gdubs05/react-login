using FeStrength.API.Models;

namespace FeStrength.API.Services {
    public class WeightService
    {
        private List<WeightEntry> weights = new List<WeightEntry>
        {
            new WeightEntry
            {
                Id = 1,
                Weight = 160m,
                BodyFat = 13.2m,
                Date = new DateTime(2026, 11, 11)
            },
            new WeightEntry
            {
                Id = 2,
                Weight = 170m,
                BodyFat = 13.2m,
                Date = new DateTime(2026, 11, 12)
            },
            new WeightEntry
            {
                Id = 3,
                Weight = 180m,
                BodyFat = 13.2m,
                Date = new DateTime(2026, 11, 13)
            }
        };

        public List<WeightEntry> GetAllWeightEntries()
        {
            return weights;
        }

        public WeightEntry? GetWeightEntryById(int id)
        {

            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].Id == id)
                {
                    return weights[i];
                }
            }
            return null;
        }

        public WeightEntry AddWeightEntry(WeightEntry newWeightEntry)
        {
            int largestId = 0;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].Id > largestId)
                {
                    largestId = weights[i].Id;
                }
            }
            newWeightEntry.Id = largestId + 1;
            weights.Add(newWeightEntry);
            return newWeightEntry;
        }

        public WeightEntry? UpdateWeightEntry(int id, WeightEntry weightEntry)
        {
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].Id == id)
                {
                    weightEntry.Id = id;
                    weights[i] = weightEntry;
                    return weightEntry;
                }
            }

            return null;
        }

        public bool DeleteWeightEntry(int id)
        {
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].Id == id)
                {
                    weights.Remove(weights[i]);
                    return true;
                }
            }
            return false;
        }

        public WeightEntry? GetMostRecentWeightEntry()
        {
            if (weights.Count == 0)
            {
                return null;
            }

            WeightEntry mostRecentWeightEntry = weights[0];
            for (int i = 1; i < weights.Count; i++)
            {
                if (weights[i].Date > mostRecentWeightEntry.Date)
                {
                    mostRecentWeightEntry = weights[i];
                }
            }

            return mostRecentWeightEntry;
        }

    }
}
