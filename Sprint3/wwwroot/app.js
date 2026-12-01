const API_URL = "/api";
let token = localStorage.getItem("nb_token") || "";
let cliente = JSON.parse(localStorage.getItem("nb_cliente") || "null");
let contas = [];
let contaSelecionadaId = null;

// Utilitários
const formatarMoeda = (v) =>
    Number(v).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });

function mostrarAviso(mensagem, tipo = "success") {
    const toast = document.getElementById("toast");
    toast.textContent = mensagem;
    toast.className = `toast ${tipo}`;
    setTimeout(() => toast.classList.add("hidden"), 4000);
}

async function apiFetch(endpoint, options = {}) {
    const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
    if (token) headers["Authorization"] = `Bearer ${token}`;

    const res = await fetch(`${API_URL}${endpoint}`, { ...options, headers });
    const text = await res.text();
    const data = text ? JSON.parse(text) : null;

    if (!res.ok) {
        if (res.status === 401) encerrarSessao();
        throw new Error(data?.erro || "Erro ao comunicar com o servidor.");
    }
    return data;
}

// Alternância de Abas (Login / Registo)
document.getElementById("tab-login").addEventListener("click", () => {
    document.getElementById("tab-login").classList.add("active");
    document.getElementById("tab-register").classList.remove("active");
    document.getElementById("form-login").classList.remove("hidden");
    document.getElementById("form-register").classList.add("hidden");
});

document.getElementById("tab-register").addEventListener("click", () => {
    document.getElementById("tab-register").classList.add("active");
    document.getElementById("tab-login").classList.remove("active");
    document.getElementById("form-register").classList.remove("hidden");
    document.getElementById("form-login").classList.add("hidden");
});

// Registar Cliente (POST)
document.getElementById("form-register").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        await apiFetch("/Clientes/registrar", {
            method: "POST",
            body: JSON.stringify({
                nome: document.getElementById("reg-nome").value,
                cpf: document.getElementById("reg-cpf").value,
                email: document.getElementById("reg-email").value,
                senha: document.getElementById("reg-senha").value
            })
        });
        mostrarAviso("Cliente registado com sucesso! Já pode iniciar sessão.");
        document.getElementById("form-register").reset();
        document.getElementById("tab-login").click();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Login (POST)
document.getElementById("form-login").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        const auth = await apiFetch("/Clientes/login", {
            method: "POST",
            body: JSON.stringify({
                email: document.getElementById("login-email").value,
                senha: document.getElementById("login-senha").value
            })
        });
        token = auth.token;
        cliente = auth.cliente;
        localStorage.setItem("nb_token", token);
        localStorage.setItem("nb_cliente", JSON.stringify(cliente));
        iniciarDashboard();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

function encerrarSessao() {
    token = "";
    cliente = null;
    contaSelecionadaId = null;
    localStorage.removeItem("nb_token");
    localStorage.removeItem("nb_cliente");
    document.getElementById("auth-section").classList.remove("hidden");
    document.getElementById("dashboard-section").classList.add("hidden");
    document.getElementById("user-header").classList.add("hidden");
    document.getElementById("painel-perfil").classList.add("hidden");
}

document.getElementById("btn-logout").addEventListener("click", encerrarSessao);

// Abrir / Fechar Painel de Perfil
document.getElementById("btn-toggle-perfil").addEventListener("click", () => {
    document.getElementById("perfil-nome").value = cliente.nome;
    document.getElementById("perfil-email").value = cliente.email;
    document.getElementById("painel-perfil").classList.toggle("hidden");
});

document.getElementById("btn-fechar-perfil").addEventListener("click", () => {
    document.getElementById("painel-perfil").classList.add("hidden");
});

// Atualizar Dados do Cliente (PUT /api/Clientes)
document.getElementById("form-atualizar-cliente").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        const atualizado = await apiFetch("/Clientes", {
            method: "PUT",
            body: JSON.stringify({
                nome: document.getElementById("perfil-nome").value,
                email: document.getElementById("perfil-email").value
            })
        });
        cliente = atualizado;
        localStorage.setItem("nb_cliente", JSON.stringify(cliente));
        document.getElementById("welcome-text").textContent = `Olá, ${cliente.nome}`;
        document.getElementById("painel-perfil").classList.add("hidden");
        mostrarAviso("Dados cadastrais atualizados com sucesso!");
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Excluir Cadastro do Cliente (DELETE /api/Clientes)
document.getElementById("btn-excluir-cliente").addEventListener("click", async () => {
    if (!confirm("Deseja realmente excluir seu cadastro? Todas as suas contas precisam estar com saldo zerado.")) return;
    try {
        await apiFetch("/Clientes", { method: "DELETE" });
        mostrarAviso("Cadastro excluído com sucesso.");
        encerrarSessao();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Dashboard e Contas
async function iniciarDashboard() {
    document.getElementById("auth-section").classList.add("hidden");
    document.getElementById("dashboard-section").classList.remove("hidden");
    document.getElementById("user-header").classList.remove("hidden");
    document.getElementById("welcome-text").textContent = `Olá, ${cliente.nome}`;
    await carregarContas();
}

// Listar Contas (GET /api/Contas/minhas)
async function carregarContas() {
    try {
        contas = await apiFetch("/Contas/minhas");
        const container = document.getElementById("lista-contas");
        container.innerHTML = "";

        if (contas.length === 0) {
            container.innerHTML = "<p style='color:#94a3b8'>Ainda não possui contas. Crie uma ao lado.</p>";
            document.getElementById("painel-operacoes").classList.add("hidden");
            return;
        }

        contas.forEach((c) => {
            const div = document.createElement("div");
            div.className = `account-item ${c.id === contaSelecionadaId ? "selected" : ""}`;
            div.innerHTML = `
                <div>
                    <strong>${c.numeroConta}</strong> <small>(${c.tipoConta})</small>
                </div>
                <strong>${formatarMoeda(c.saldo)}</strong>
            `;
            div.onclick = () => selecionarConta(c.id);
            container.appendChild(div);
        });

        const idParaSelecionar = contas.some((c) => c.id === contaSelecionadaId)
            ? contaSelecionadaId
            : contas[0].id;
        selecionarConta(idParaSelecionar);
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
}

async function selecionarConta(id) {
    contaSelecionadaId = id;
    const conta = contas.find((c) => c.id === id);
    if (!conta) return;

    document.querySelectorAll(".account-item").forEach((el, idx) => {
        el.classList.toggle("selected", contas[idx].id === id);
    });

    document.getElementById("painel-operacoes").classList.remove("hidden");
    document.getElementById("conta-ativa-tipo").textContent = conta.tipoConta;
    document.getElementById("conta-ativa-numero").textContent = `Conta ${conta.numeroConta}`;
    document.getElementById("conta-ativa-taxa").textContent = `Taxa de saque: ${formatarMoeda(conta.taxaSaque)}`;
    document.getElementById("conta-ativa-saldo").textContent = formatarMoeda(conta.saldo);
    document.getElementById("editar-conta-tipo").value = conta.tipoConta;

    await carregarExtrato();
}

// Criar Nova Conta (POST /api/Contas)
document.getElementById("form-nova-conta").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        const nova = await apiFetch("/Contas", {
            method: "POST",
            body: JSON.stringify({
                tipoConta: document.getElementById("nova-conta-tipo").value,
                depositoInicial: parseFloat(document.getElementById("nova-conta-deposito").value || "0")
            })
        });
        mostrarAviso(`Conta ${nova.numeroConta} criada com sucesso!`);
        document.getElementById("nova-conta-deposito").value = "0.00";
        contaSelecionadaId = nova.id;
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Atualizar Tipo da Conta (PUT /api/Contas/{id})
document.getElementById("form-editar-conta").addEventListener("submit", async (e) => {
    e.preventDefault();
    if (!contaSelecionadaId) return;
    try {
        await apiFetch(`/Contas/${contaSelecionadaId}`, {
            method: "PUT",
            body: JSON.stringify({
                tipoConta: document.getElementById("editar-conta-tipo").value
            })
        });
        mostrarAviso("Tipo de conta atualizado com sucesso!");
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Encerrar Conta (DELETE /api/Contas/{id})
document.getElementById("btn-encerrar-conta").addEventListener("click", async () => {
    if (!contaSelecionadaId) return;
    if (!confirm("Deseja realmente encerrar esta conta? (O saldo precisa estar zerado)")) return;
    try {
        await apiFetch(`/Contas/${contaSelecionadaId}`, { method: "DELETE" });
        contaSelecionadaId = null;
        mostrarAviso("Conta encerrada com sucesso!");
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Depositar (POST /api/Operacoes/depositar)
document.getElementById("form-deposito").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        await apiFetch("/Operacoes/depositar", {
            method: "POST",
            body: JSON.stringify({
                contaId: contaSelecionadaId,
                valor: parseFloat(document.getElementById("valor-deposito").value)
            })
        });
        document.getElementById("valor-deposito").value = "";
        mostrarAviso("Depósito realizado com sucesso!");
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Sacar (POST /api/Operacoes/sacar)
document.getElementById("form-saque").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        await apiFetch("/Operacoes/sacar", {
            method: "POST",
            body: JSON.stringify({
                contaId: contaSelecionadaId,
                valor: parseFloat(document.getElementById("valor-saque").value)
            })
        });
        document.getElementById("valor-saque").value = "";
        mostrarAviso("Saque efetuado com sucesso!");
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Transferir (POST /api/Operacoes/transferir)
document.getElementById("form-transferencia").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
        await apiFetch("/Operacoes/transferir", {
            method: "POST",
            body: JSON.stringify({
                contaOrigemId: contaSelecionadaId,
                numeroContaDestino: document.getElementById("destino-numero").value,
                valor: parseFloat(document.getElementById("valor-transferencia").value)
            })
        });
        document.getElementById("destino-numero").value = "";
        document.getElementById("valor-transferencia").value = "";
        mostrarAviso("Transferência enviada com sucesso!");
        await carregarContas();
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
});

// Extrato (GET /api/Operacoes/extrato/{contaId})
async function carregarExtrato() {
    if (!contaSelecionadaId) return;
    try {
        const itens = await apiFetch(`/Operacoes/extrato/${contaSelecionadaId}`);
        const tbody = document.getElementById("tabela-extrato");
        tbody.innerHTML = "";

        if (itens.length === 0) {
            tbody.innerHTML = "<tr><td colspan='3' style='color:#94a3b8'>Sem movimentações registadas.</td></tr>";
            return;
        }

        itens.forEach((t) => {
            const negativo = t.tipoTransacao.includes("Saque") || t.tipoTransacao.includes("Env.");
            const dataFormatada = new Date(t.dataTransacao).toLocaleString("pt-BR");
            const tr = document.createElement("tr");
            tr.innerHTML = `
                <td>${dataFormatada}</td>
                <td>${t.tipoTransacao}</td>
                <td class="${negativo ? "val-neg" : "val-pos"}">
                    ${negativo ? "-" : "+"} ${formatarMoeda(t.valor)}
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
}

document.getElementById("btn-atualizar-extrato").addEventListener("click", carregarExtrato);

// Inicialização automática caso já exista sessão
if (token && cliente) {
    iniciarDashboard();
}