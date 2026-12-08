using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Estudo_API.Context;
using Estudo_API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estudo_API.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContext _context;
        public ContatoController(AgendaContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Create(Contato contato)
        {
            // Lógica para criar um novo contato
            _context.Contatos.Add(contato);           
            _context.SaveChanges();
            return Ok(contato);
        }
    }
}