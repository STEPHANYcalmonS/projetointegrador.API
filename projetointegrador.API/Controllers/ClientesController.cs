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

        [HttpGet("GetFerramentasAll")]
        public IActionResult FerramentasAll()
        {
            var ferramentas = new[]

            {
                new { Id= 1, Nomeferramenta = "Furadeira de Impacto", Modelo = "Bosch GSB 550 RE", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Parafusadeira/Furadeira", Modelo= "DeWalt DCD776C2", Voltagem = "20V (Bateria)"},
                new { Id= 2, Nomeferramenta = "Esmerilhadeira Angular", Modelo= "Makita GA4530", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Serra Circular", Modelo= "Makita 5007N", Voltagem = "20V (Bateria)"},
                new { Id= 2, Nomeferramenta = "Serra Tico-Tico", Modelo= "Bosch GST 75 BE", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Martelete Perfurador", Modelo= "Bosch GBH 2-24 D", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Lixadeira Orbital", Modelo= "DeWalt DWE6411", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Eletrosserra", Modelo= "Lynus EEL-2200", Voltagem = "220V"},
                new { Id= 2, Nomeferramenta = "Serra Sabre", Modelo= "DeWalt DCF887", Voltagem = "20V (Bateria)"},
                new { Id= 2, Nomeferramenta = "Tupia de Coluna", Modelo= "Makita RP0900", Voltagem = "127V ou 220V"},
                new { Id= 2, Nomeferramenta = "Politriz", Modelo= "DeWalt DWP849X", Voltagem = "127V ou 220V"},
            };

            //retorna HTTTP 200 - sucesso  - retorna dados no body (corpo da resposta) como json
            return Ok(ferramentas);
        }
    }
}
