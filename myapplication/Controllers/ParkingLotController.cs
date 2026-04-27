using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myapplication.Interfaces;
using myapplication.Models;
using myapplication.Services;

namespace myapplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingLotController : ControllerBase
    {
        private readonly IParkingService _parkingService;

        public ParkingLotController(IParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        [HttpPost("Park")]
        public IActionResult ParkVehicle(Vehicle vehicle)
        {
            try
            {
                var result = _parkingService.ParkVehicle(vehicle);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("UnPark")]
        public IActionResult UnParkvehicle(string vehicleNumber)
        {
            try
            {
                var result = _parkingService.UnParkVehicle(vehicleNumber);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Status")]
        public IActionResult GetParkingLotStatus()
        {
            try
            {
                var result = _parkingService.GetStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("VehicleStatus")]
        public IActionResult GetVehicleStatus(string vehicleNumber)
        {
            try
            {
                var result = _parkingService.GetVehicleStatus(vehicleNumber);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
