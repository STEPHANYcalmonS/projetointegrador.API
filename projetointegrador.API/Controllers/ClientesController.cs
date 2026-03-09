using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace projetointegrador.API.Controllers
{
    //anotação que indica que essa classe é um controlador de API
    [ApiController] //-> DataAnnotation
    //define nome da rota para este controlador
    //o [controller] sera substituido pelo nome do controleador, ou seja, "clientes" .
    [Route("api/[controller]")] //-> DataAnnotation
    public class ClientesController : ControllerBase
    {
        //annotation que referencia o método Get 
        [HttpGet("GetAll")]
        public IActionResult GetAllClientes()
        {
            var clientes = new[]

            {
                new { Id= 1, Nome = "Stephany Calmon", Email= "stephany@calmon.com.br"},
                   new { Id= 2, Nome = "Diego Áquila", Email= "diego@aquila.com.br"},
            };
            
            //retorna HTTTP 200 - sucesso  - retorna dados no body (corpo da resposta) como json
            return Ok(clientes);
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById ([FromRoute]int id) 
        {
            var clientes = new[]

           {
                new { Id= 1, Nome = "Stephany Calmon", Email= "stephany@calmon.com.br"},
                   new { Id= 2, Nome = "Diego Áquila", Email= "diego@aquila.com.br"},
                   new { Id= 3, Nome = "Miguel de Souza", Email= "miguel@palmeiras.com.br"},
                   new { Id= 4, Nome = "Raí joga pouco", Email= "rai@spfc.com.br"},
            };
            var cliente = clientes.FirstOrDefault(cliente => cliente.Id == id);

            if (cliente == null)
            //{
            //    return BadRequest("Cliente não encontrado");
            //}
            //return Ok(cliente);

            {
                return BadRequest(
                    new
                    {
                        Erro = true,
                        Mensagem = $"O cliente com o id {id} não foi encontrado"
                    }                   
                );
            }
            return Ok(cliente);
        }
    }
}
