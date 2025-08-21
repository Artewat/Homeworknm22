using BankAPIMiddleware.Data.Entities;
using BankAPIMiddleware.Models.DTOs;
using BankAPIMiddleware.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankAPIMiddleware.Controllers
{
    [ApiController]
    [Route("/clients")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpPost]
        public IActionResult CreateClient([FromForm] ClientDto clientDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            Client client = _clientService.CreateClient(clientDto);

            return Ok(client);
        }

        [HttpGet("{clientId:long}")]
        public IActionResult GetClientById([FromRoute] long clientId)
        {
            Client? client = _clientService.GetClientById(clientId);

            if (client == null)
                return NotFound();

            return Ok(client);
        }

        [HttpDelete("{clientId:long}")]
        public IActionResult DeleteClientById([FromRoute] long clientId)
        {
            bool isDeleted = _clientService.DeleteClientById(clientId);
            return isDeleted ? Ok() : NotFound();
        }
    }
}
