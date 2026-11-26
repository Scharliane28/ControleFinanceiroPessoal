
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ControleFinanceiro.Models;
using ControleFinanceiro.Services.Interfaces;

namespace ControleFinanceiro.Controllers
{
    public class FinanceiroController(
        IContaService contaService,
        ICategoriaService categoriaService,
        IMovimentacaoService movimentacaoService) : Controller
    {
        // =========================
        // CONTAS
        // =========================

        // =========================
        // PAINEL FINANCEIRO
        // =========================

        [HttpGet]
        public async Task<IActionResult> Painel()
        {
            var contas = await contaService.ListarTodas();

            var categorias = await categoriaService.ListarTodas();

            var movimentacoes = await movimentacaoService.ListarTodas();

            decimal saldoTotal = 0;

            foreach (var conta in contas)
            {
                saldoTotal += await contaService.CalcularSaldo(conta.Id);
            }

            decimal totalReceitas = movimentacoes
                .Where(m => m.Tipo == "Receita")
                .Sum(m => m.Valor);

            decimal totalDespesas = movimentacoes
                .Where(m => m.Tipo == "Despesa")
                .Sum(m => m.Valor);

            ViewBag.SaldoTotal = saldoTotal;
            ViewBag.TotalReceitas = totalReceitas;
            ViewBag.TotalDespesas = totalDespesas;
            ViewBag.TotalContas = contas.Count;
            ViewBag.TotalCategorias = categorias.Count;

            var movimentacoesRecentes = movimentacoes
                .OrderByDescending(m => m.Data)
                .Take(5)
                .ToList();

            return View(movimentacoesRecentes);
        }


        [HttpGet]
        public async Task<ActionResult> ListarContas()
        {
            var contas = await contaService.ListarTodas();

            ViewBag.Saldos = new Dictionary<int, decimal>();

            foreach (var conta in contas)
            {
                ViewBag.Saldos[conta.Id] =
                    await contaService.CalcularSaldo(conta.Id);
            }

            return View(contas);
        }

        [HttpGet]
        public IActionResult CriarConta()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CriarConta(Conta modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await contaService.Adicionar(modelo);

                return RedirectToAction(nameof(ListarContas));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> DetalhesConta(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var conta = await contaService.BuscarPorId(id.Value);

            if (conta is null)
            {
                return NotFound();
            }

            ViewBag.Saldo = await contaService.CalcularSaldo(id.Value);

            return View(conta);
        }

        [HttpGet]
        public async Task<ActionResult> EditarConta(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var conta = await contaService.BuscarPorId(id.Value);

            if (conta is null)
            {
                return NotFound();
            }

            return View(conta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarConta(int id, Conta modelo)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await contaService.Atualizar(modelo);

                return RedirectToAction(nameof(ListarContas));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ExcluirConta(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var conta = await contaService.BuscarPorId(id.Value);

            if (conta is null)
            {
                return NotFound();
            }

            return View(conta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmarExclusaoConta(int id)
        {
            try
            {
                await contaService.Excluir(id);

                return RedirectToAction(nameof(ListarContas));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;

                return RedirectToAction(nameof(ListarContas));
            }
        }

        // =========================
        // CATEGORIAS
        // =========================

        [HttpGet]
        public async Task<ActionResult> ListarCategorias()
        {
            var categorias = await categoriaService.ListarTodas();

            return View(categorias);
        }

        [HttpGet]
        public IActionResult CriarCategoria()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CriarCategoria(Categoria modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await categoriaService.Adicionar(modelo);

                return RedirectToAction(nameof(ListarCategorias));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> DetalhesCategoria(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await categoriaService.BuscarPorId(id.Value);

            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpGet]
        public async Task<ActionResult> EditarCategoria(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await categoriaService.BuscarPorId(id.Value);

            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarCategoria(int id, Categoria modelo)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await categoriaService.Atualizar(modelo);

                return RedirectToAction(nameof(ListarCategorias));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ExcluirCategoria(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var categoria = await categoriaService.BuscarPorId(id.Value);

            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmarExclusaoCategoria(int id)
        {
            try
            {
                await categoriaService.Excluir(id);

                return RedirectToAction(nameof(ListarCategorias));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;

                return RedirectToAction(nameof(ListarCategorias));
            }
        }

        // =========================
        // MOVIMENTAÇÕES
        // =========================

        private async Task CarregarListas()
        {
            var contas = await contaService.ListarTodas();
            var categorias = await categoriaService.ListarTodas();

            ViewBag.Contas = new SelectList(contas, "Id", "Nome");
            ViewBag.Categorias = new SelectList(categorias, "Id", "Nome");
        }

        [HttpGet]
        public async Task<ActionResult> ListarMovimentacoes()
        {
            var movimentacoes = await movimentacaoService.ListarTodas();

            return View(movimentacoes);
        }

        [HttpGet]
        public async Task<IActionResult> CriarMovimentacao()
        {
            await CarregarListas();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CriarMovimentacao(
            MovimentacaoFinanceira modelo)
        {
            if (!ModelState.IsValid)
            {
                await CarregarListas();

                return View(modelo);
            }

            try
            {
                await movimentacaoService.Adicionar(modelo);

                return RedirectToAction(nameof(ListarMovimentacoes));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await CarregarListas();

                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> DetalhesMovimentacao(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var movimentacao =
                await movimentacaoService.BuscarPorId(id.Value);

            if (movimentacao is null)
            {
                return NotFound();
            }

            return View(movimentacao);
        }

        [HttpGet]
        public async Task<ActionResult> EditarMovimentacao(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var movimentacao =
                await movimentacaoService.BuscarPorId(id.Value);

            if (movimentacao is null)
            {
                return NotFound();
            }

            await CarregarListas();

            return View(movimentacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarMovimentacao(
            int id, MovimentacaoFinanceira modelo)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await CarregarListas();

                return View(modelo);
            }

            try
            {
                await movimentacaoService.Atualizar(modelo);

                return RedirectToAction(nameof(ListarMovimentacoes));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await CarregarListas();

                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ExcluirMovimentacao(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var movimentacao =
                await movimentacaoService.BuscarPorId(id.Value);

            if (movimentacao is null)
            {
                return NotFound();
            }

            return View(movimentacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmarExclusaoMovimentacao(int id)
        {
            try
            {
                await movimentacaoService.Excluir(id);

                return RedirectToAction(nameof(ListarMovimentacoes));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;

                return RedirectToAction(nameof(ListarMovimentacoes));
            }
        }
    }
}
