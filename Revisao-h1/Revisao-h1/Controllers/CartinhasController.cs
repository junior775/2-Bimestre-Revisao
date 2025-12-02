using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PapaiNoel.Application;
using PapaiNoel.Domain;
using PapaiNoel.Api.Models;
using Revisao_h1.Api.Models;

namespace PapaiNoel.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartinhasController : ControllerBase
    {
        private readonly CartinhaService _service;

        public CartinhasController(CartinhaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartinhaCreateDto dto)
        {
            try
            {
                var endereco = new Endereco(dto.Rua, dto.Numero, dto.Bairro, dto.Cidade, dto.Estado, dto.Cep);
                var carta = new Cartinha(dto.Nome, endereco, dto.Idade, dto.TextoCarta);

                var result = await _service.CreateCartinhaAsync(carta);

                var response = new CartinhaDto
                {
                    Id = result.Id.ToString(),
                    Nome = result.Nome,
                    Rua = result.Endereco.Rua,
                    Numero = result.Endereco.Numero,
                    Bairro = result.Endereco.Bairro,
                    Cidade = result.Endereco.Cidade,
                    Estado = result.Endereco.Estado,
                    Cep = result.Endereco.Cep,
                    Idade = result.Idade,
                    TextoCarta = result.TextoCarta
                };

                return CreatedAtAction(nameof(GetAll), null, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllCartinhasAsync();
            var dtos = list.Select(c => new CartinhaDto
            {
                Id = c.Id.ToString(),
                Nome = c.Nome,
                Rua = c.Endereco.Rua,
                Numero = c.Endereco.Numero,
                Bairro = c.Endereco.Bairro,
                Cidade = c.Endereco.Cidade,
                Estado = c.Endereco.Estado,
                Cep = c.Endereco.Cep,
                Idade = c.Idade,
                TextoCarta = c.TextoCarta
            });

            return Ok(dtos);
        }
    }
}