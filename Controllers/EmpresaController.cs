using atividadeCRUD.DataContexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using atividadeCRUD.Models;
using Microsoft.EntityFrameworkCore;
using atividadeCRUD.Models.Dtos;

namespace atividadeCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpresaController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> BuscarTodos(
            [FromQuery] string? nomeFantasia,
            [FromQuery] string? cnpj,
            [FromQuery] string? razaoSocial)
        {
            var query = _context.Empresas.AsQueryable();

            if (nomeFantasia is not null)
            {
                query = query.Where(x => x.nomeFantasia.Equals(nomeFantasia));
            }

            if (razaoSocial is not null)
            {
                query = query.Where(x => x.razaoSocial.Equals(razaoSocial));
            }

            if (cnpj is not null)
            {
                query = query.Where(x => x.cnpj.Equals(cnpj));
            }

            var empresas = await query.Select( e => new {
                e.razaoSocial,
                e.nomeFantasia,
                e.cnpj,
                e.telefone,
                e.email
            }).ToListAsync();

            return Ok(empresas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorID(int id)
        {
            var empresa = await _context.Empresas.SingleOrDefaultAsync(x => x.id == id);

            if (empresa == null)
            {
                return NotFound();
            }

            return Ok(empresa);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] EmpresaDto novaEmpresa)
        {
            var estadosValidos = new[] {"AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PB", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" };

            if (!estadosValidos.Contains(novaEmpresa.estado))
            {
                return BadRequest("Estado Inválido!");
            }
             
            var empresa = new Empresa() {nomeFantasia = novaEmpresa.nomeFantasia, razaoSocial = novaEmpresa.razaoSocial, cnpj = novaEmpresa.cnpj, inscricaoEstadual = novaEmpresa.inscricaoEstadual,telefone = novaEmpresa.telefone, email = novaEmpresa.email, 
                cidade = novaEmpresa.cidade, estado = novaEmpresa.estado, cep = novaEmpresa.cep, dataCadastro = DateTime.Now};

            await _context.Empresas.AddAsync(empresa);
            await _context.SaveChangesAsync();

            return Created("", empresa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] EmpresaDto atualizacaoEmpresa)
        {
            var empresa = await _context.Empresas.SingleOrDefaultAsync(x => x.id == id);
            
            if (empresa == null)
            {
                return NotFound();
            }

            var estadosValidos = new[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PB", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" };

            if (!estadosValidos.Contains(atualizacaoEmpresa.estado))
            {
                return BadRequest("Estado Inválido!");
            }

            empresa.nomeFantasia = atualizacaoEmpresa.nomeFantasia;
            empresa.razaoSocial = atualizacaoEmpresa.razaoSocial;
            empresa.cnpj = atualizacaoEmpresa.cnpj;
            empresa.inscricaoEstadual = atualizacaoEmpresa.inscricaoEstadual;
            empresa.telefone = atualizacaoEmpresa.telefone;
            empresa.email = atualizacaoEmpresa.email;
            empresa.cidade = atualizacaoEmpresa.cidade;
            empresa.estado = atualizacaoEmpresa.estado;
            empresa.cep = atualizacaoEmpresa.cep;

            _context.Empresas.Update(empresa);
            await _context.SaveChangesAsync();

            return Ok(empresa);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Rwmover(int id)
        {
            var empresa = await _context.Empresas.SingleOrDefaultAsync(x => x.id == id);

            if (empresa == null)
            {
                return NotFound();
            }

            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
