using FeStrength.API.Models;
using FeStrength.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace FeStrength.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class WeightsController : ControllerBase
    {
        private readonly WeightService weightService;

        public WeightsController(WeightService weightService)
        {
            this.weightService = weightService;
        }



        [HttpGet]
        public IActionResult GetAllWeightEntries()
        {
            return Ok(weightService.GetAllWeightEntries());
        }

        
        [HttpGet("{id}")]
        public IActionResult GetWeightEntryById(int id)
        {
            var weightEntry = weightService.GetWeightEntryById(id);
            if (weightEntry == null)
            {
                return NotFound();
            }

            return Ok(weightEntry);

        }


        [HttpPost]
        public IActionResult AddWeightEntry(WeightEntry newWeightEntry)
        {
            var createdWeightEntry = weightService.AddWeightEntry(newWeightEntry);
            return CreatedAtAction(
                nameof(GetWeightEntryById),
                new { id = createdWeightEntry.Id },
                createdWeightEntry
            );
        }


        [HttpPut("{id}")]
        public IActionResult UpdateWeightEntry(int id, WeightEntry updatedWeight)
        {
            var updatedWeightEntry = weightService.UpdateWeightEntry(id, updatedWeight);
            if(updatedWeightEntry == null)
            {
                return NotFound();
            }

            return Ok(updatedWeightEntry);
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteWeightEntry(int id)
        {
            if (weightService.DeleteWeightEntry(id)){
                return Ok();
            }

            return NotFound();
        }

        [HttpGet("recent")]
        public IActionResult GetMostRecentWeightEntry()
        {
            var mostRecentWeightEntry = weightService.GetMostRecentWeightEntry();
            if (mostRecentWeightEntry == null)
            {
                return NotFound();
            }

            return Ok(mostRecentWeightEntry);
        }
    }
}
