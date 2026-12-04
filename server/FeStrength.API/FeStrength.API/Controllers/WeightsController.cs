using FeStrength.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace FeStrength.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class WeightsController : ControllerBase
    {
        private static List<WeightEntry> weights = new List<WeightEntry> {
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
                },

         };

        [HttpGet]
        public IActionResult GetAllWeightEntries()
        {
            return Ok(weights);
        }

        [HttpGet("{id}")]
        public IActionResult GetWeightEntryById(int id)
        {

            for (int i = 0; i < weights.Count; i++) {
                if (weights[i].Id == id)
                {
                    return Ok(weights[i]);
                }
            }

            return NotFound();
        }

        [HttpPost]
        public IActionResult AddWeightEntry(WeightEntry newWeight)
        {
           int largestId = 0;
           for(int i = 0; i<weights.Count; i++)
            {
                if (weights[i].Id > largestId)
                {
                    largestId = weights[i].Id;
                }
            }
            newWeight.Id = largestId + 1;
            weights.Add(newWeight);
            return CreatedAtAction(
                nameof(GetWeightEntryById),
                new { id = newWeight.Id },
                newWeight
            );
        }

        [HttpPut("{id}")]
        public IActionResult UpdateWeightEntry(int id, WeightEntry updatedWeight)
        {
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].Id == id)
                {
                    updatedWeight.Id = id;
                    weights[i] = updatedWeight;
                    return Ok(updatedWeight);
                }
            }

            return NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteWeightEntry(int id)
        {
            for(int i = 0; i<weights.Count; i++)
            {
                if (weights[i].Id == id)
                {
                    weights.Remove(weights[i]);
                    return Ok();
                }
            }

            return NotFound();
        }
    }
}
