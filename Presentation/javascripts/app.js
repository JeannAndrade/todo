const API = "/api";

const estado = {
  categorias: [],
  categoriaAtualId: null,
  tarefas: [],
};

const $ = (id) => document.getElementById(id);

/* ---------- Acesso à API ---------- */

async function api(caminho, { metodo = "GET", corpo } = {}) {
  const opcoes = { method: metodo, headers: {} };
  if (corpo !== undefined) {
    opcoes.headers["Content-Type"] = "application/json";
    opcoes.body = JSON.stringify(corpo);
  }

  const resposta = await fetch(`${API}${caminho}`, opcoes);
  const texto = await resposta.text();

  if (!resposta.ok) {
    throw new Error(extrairMensagemDeErro(texto, resposta.status));
  }

  // POST/PUT/DELETE podem responder sem corpo
  return texto ? JSON.parse(texto) : null;
}

// Lê o ErrorDetails da API ({ statusCode, message, exceptionType }).
// Aceita camelCase (padrão do ASP.NET Core) e PascalCase (JsonSerializer.Serialize).
function extrairMensagemDeErro(texto, status) {
  try {
    const erro = JSON.parse(texto);
    const mensagem = erro.message ?? erro.Message;
    if (mensagem) return mensagem;
  } catch {
    // corpo vazio ou não-JSON: usa a mensagem genérica abaixo
  }
  return `Erro ${status} ao comunicar com a API.`;
}

const qs = (ordem) => (ordem ? `?OrderBy=${encodeURIComponent(ordem)}` : "");

const categoriasApi = {
  listar: (ordem) => api(`/categorias${qs(ordem)}`),
  criar: (nome) => api("/categorias", { metodo: "POST", corpo: { nome } }),
  atualizar: (id, nome) => api(`/categorias/${id}`, { metodo: "PUT", corpo: { nome } }),
  excluir: (id) => api(`/categorias/${id}`, { metodo: "DELETE" }),
};

const tarefasApi = {
  listar: async (catId, ordem) => {
    const tarefas = await api(`/categorias/${catId}/tarefas${qs(ordem)}`);
    return tarefas.sort((a, b) => Number(a.finalizada) - Number(b.finalizada));
  },
  criar: (catId, descricao) =>
    api(`/categorias/${catId}/tarefas`, { metodo: "POST", corpo: { descricao, finalizada: false } }),
  atualizar: (catId, id, dados) =>
    api(`/categorias/${catId}/tarefas/${id}`, { metodo: "PUT", corpo: dados }),
  excluir: (catId, id) => api(`/categorias/${catId}/tarefas/${id}`, { metodo: "DELETE" }),
};

/* ---------- Mensagens de erro ---------- */

function mostrarErro(erro) {
  console.error(erro);
  const el = $("mensagem-erro");
  el.textContent = erro instanceof TypeError
    ? "Não foi possível conectar à API. Verifique se o site e a API estão disponíveis."
    : erro.message;
  el.hidden = false;
}

function limparErro() {
  $("mensagem-erro").hidden = true;
}

async function executar(acao) {
  try {
    limparErro();
    await acao();
  } catch (erro) {
    mostrarErro(erro);
  }
}

/* ---------- Renderização ---------- */

function renderizarCategorias() {
  const lista = $("lista-categorias");
  lista.replaceChildren();

  for (const cat of estado.categorias) {
    const item = $("tpl-categoria").content.firstElementChild.cloneNode(true);
    const botao = item.querySelector("button");
    botao.textContent = cat.nome;
    if (cat.id === estado.categoriaAtualId) item.classList.add("categoria--ativa");
    botao.addEventListener("click", () => executar(() => selecionarCategoria(cat.id)));
    lista.append(item);
  }
}

// Exibe as hashtags da tarefa como cápsulas. A API devolve a lista em `hashtags`;
// o "#" é acrescentado na exibição caso a API envie as tags sem ele.
function renderizarHashtags(lista, hashtags) {
  lista.replaceChildren();
  const tags = Array.isArray(hashtags) ? hashtags : [];
  lista.hidden = tags.length === 0;

  for (const tag of tags) {
    const capsula = document.createElement("li");
    capsula.className = "hashtag";
    capsula.textContent = tag.startsWith("#") ? tag : `#${tag}`;
    lista.append(capsula);
  }
}

function renderizarTarefas() {
  const categoria = estado.categorias.find((c) => c.id === estado.categoriaAtualId);
  $("sem-categoria").hidden = Boolean(categoria);
  $("painel-tarefas").hidden = !categoria;
  if (!categoria) return;

  $("titulo-categoria").textContent = categoria.nome;
  const lista = $("lista-tarefas");
  lista.replaceChildren();
  $("sem-tarefas").hidden = estado.tarefas.length > 0;

  for (const tarefa of estado.tarefas) {
    const item = $("tpl-tarefa").content.firstElementChild.cloneNode(true);
    const check = item.querySelector("input");
    check.checked = tarefa.finalizada;
    item.querySelector(".tarefa__texto").textContent = tarefa.descricao;
    item.classList.toggle("tarefa--finalizada", tarefa.finalizada);
    renderizarHashtags(item.querySelector(".tarefa__hashtags"), tarefa.hashtags);

    check.addEventListener("change", () =>
      executar(async () => {
        await tarefasApi.atualizar(categoria.id, tarefa.id, {
          descricao: tarefa.descricao,
          finalizada: check.checked,
        });
        await carregarTarefas();
      })
    );

    item.querySelector(".tarefa__editar").addEventListener("click", async () => {
      const novo = await pedirTexto("Editar tarefa", tarefa.descricao);
      if (novo === null) return;
      executar(async () => {
        await tarefasApi.atualizar(categoria.id, tarefa.id, {
          descricao: novo,
          finalizada: tarefa.finalizada,
        });
        await carregarTarefas();
      });
    });

    item.querySelector(".tarefa__excluir").addEventListener("click", () => {
      if (!confirm("Excluir esta tarefa?")) return;
      executar(async () => {
        await tarefasApi.excluir(categoria.id, tarefa.id);
        await carregarTarefas();
      });
    });

    lista.append(item);
  }
}

/* ---------- Diálogo de edição (retorna o texto ou null) ---------- */

function pedirTexto(titulo, valorInicial) {
  const dialogo = $("dialogo-edicao");
  const campo = $("dialogo-campo");
  $("dialogo-titulo").textContent = titulo;
  campo.value = valorInicial;

  return new Promise((resolve) => {
    const aoFechar = () => {
      dialogo.removeEventListener("close", aoFechar);
      resolve(dialogo.returnValue === "salvar" ? campo.value.trim() : null);
    };
    dialogo.addEventListener("close", aoFechar);
    dialogo.returnValue = "";
    dialogo.showModal();
    campo.select();
  });
}

$("form-edicao").addEventListener("submit", (e) => {
  e.preventDefault();
  if ($("dialogo-campo").value.trim()) $("dialogo-edicao").close("salvar");
});
$("dialogo-cancelar").addEventListener("click", () => $("dialogo-edicao").close("cancelar"));

/* ---------- Fluxos ---------- */

async function carregarCategorias() {
  estado.categorias = await categoriasApi.listar($("ordem-categorias").value);
  const existe = estado.categorias.some((c) => c.id === estado.categoriaAtualId);
  if (!existe) {
    estado.categoriaAtualId = null;
    estado.tarefas = [];
  }
  renderizarCategorias();
  renderizarTarefas();
}

async function carregarTarefas() {
  if (!estado.categoriaAtualId) return;
  estado.tarefas = await tarefasApi.listar(estado.categoriaAtualId, $("ordem-tarefas").value);
  renderizarTarefas();
}

async function selecionarCategoria(id) {
  estado.categoriaAtualId = id;
  renderizarCategorias();
  await carregarTarefas();
}

/* ---------- Eventos ---------- */

$("ordem-categorias").addEventListener("change", () => executar(carregarCategorias));
$("ordem-tarefas").addEventListener("change", () => executar(carregarTarefas));

$("form-categoria").addEventListener("submit", (e) => {
  e.preventDefault();
  const campo = $("nova-categoria");
  const nome = campo.value.trim();
  if (!nome) return;
  executar(async () => {
    await categoriasApi.criar(nome);
    campo.value = "";
    await carregarCategorias();
  });
});

$("form-tarefa").addEventListener("submit", (e) => {
  e.preventDefault();
  const campo = $("nova-tarefa");
  const descricao = campo.value.trim();
  if (!descricao || !estado.categoriaAtualId) return;
  executar(async () => {
    await tarefasApi.criar(estado.categoriaAtualId, descricao);
    campo.value = "";
    await carregarTarefas();
  });
});

$("btn-renomear-categoria").addEventListener("click", async () => {
  const atual = estado.categorias.find((c) => c.id === estado.categoriaAtualId);
  if (!atual) return;
  const novo = await pedirTexto("Renomear categoria", atual.nome);
  if (novo === null) return;
  executar(async () => {
    await categoriasApi.atualizar(atual.id, novo);
    await carregarCategorias();
  });
});

$("btn-excluir-categoria").addEventListener("click", () => {
  const atual = estado.categorias.find((c) => c.id === estado.categoriaAtualId);
  if (!atual || !confirm(`Excluir a categoria "${atual.nome}"?`)) return;
  executar(async () => {
    await categoriasApi.excluir(atual.id);
    await carregarCategorias();
  });
});

/* ---------- Início ---------- */

executar(carregarCategorias);