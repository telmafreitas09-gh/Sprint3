const API_URL = "/api";
let token = sessionStorage.getItem("nb_token") || "";
let cliente = JSON.parse(sessionStorage.getItem("nb_cliente") || "null");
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
        if (res.status === 403) {
            throw new Error(data?.erro || "Acesso negado: você não tem permissão de Administrador.");
        }
        throw new Error(data?.erro || "Erro ao comunicar com o servidor.");
    }
    return data;
}

// ==========================================
// LOGIN NORMAL E ACESSO ADMINISTRADOR
// ==========================================
async function realizarLogin(modoAdmin = false) {
    const email = document.getElementById("login-email").value.trim();
    const senha = document.getElementById("login-senha").value.trim();

    if (!email || !senha) {
        alert("Preencha o E-mail e a Senha antes de entrar.");
        return;
    }

    try {
        const auth = await apiFetch("/Clientes/login", {
            method: "POST",
            body: JSON.stringify({ email, senha })
        });

        const isAdmin = auth.cliente?.perfil === "Admin";

        // 1. Clicou em "Acesso Administrador", mas a conta não é Admin
        if (modoAdmin && !isAdmin) {
            alert("Acesso negado: esta conta não possui perfil de Administrador.");
            return;
        }

        // 2. Clicou em "Entrar na Conta" (acesso de cliente), mas a conta é Admin
        if (!modoAdmin && isAdmin) {
            alert("Contas de Administrador devem acessar exclusivamente pelo botão 'Acesso Administrador'.");
            return;
        }

        token = auth.token;
        cliente = auth.cliente;
        sessionStorage.setItem("nb_token", token);
        sessionStorage.setItem("nb_cliente", JSON.stringify(cliente));

        await iniciarDashboard(modoAdmin);
    } catch (err) {
        alert(err.message);
    }
}

window.entrarComoAdmin = async function () {
    await realizarLogin(true);
};

// ==========================================
// INICIALIZAÇÃO DOS EVENTOS APÓS CARREGAR O DOM
// ==========================================
document.addEventListener("DOMContentLoaded", () => {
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

    // Validações do formulário de cadastro
    const campoNome = document.getElementById("reg-nome");
    const campoCpf = document.getElementById("reg-cpf");
    const campoEmail = document.getElementById("reg-email");
    const campoSenha = document.getElementById("reg-senha");

    ["reg-nome", "perfil-nome"].forEach((id) => {
        const el = document.getElementById(id);
        if (el) {
            el.addEventListener("input", function () {
                const original = this.value;
                const limpo = original.replace(/[^A-Za-zÀ-ÖØ-öø-ÿ\s]/g, "");
                if (original !== limpo) {
                    alert("Digite apenas letras");
                    this.value = limpo;
                }
            });
        }
    });

    if (campoCpf) {
        campoCpf.addEventListener("input", function () {
            const original = this.value;
            const limpo = original.replace(/\D/g, "").slice(0, 11);
            if (original !== limpo) {
                alert("Digite apenas números");
                this.value = limpo;
            }
        });

        campoCpf.addEventListener("focus", function () {
            if (campoNome.value.trim() === "") {
                alert("Preencha o Nome antes de passar para o próximo campo.");
                campoNome.focus();
            }
        });
    }

    [campoEmail, campoSenha].forEach((campo) => {
        if (campo) {
            campo.addEventListener("focus", function () {
                if (campoNome.value.trim() === "") {
                    alert("Preencha o Nome antes de passar para o próximo campo.");
                    campoNome.focus();
                    return;
                }
                if (campoCpf.value.trim().length !== 11) {
                    alert("O CPF deve conter exatamente 11 números.");
                    campoCpf.focus();
                }
            });
        }
    });

    // Registar Cliente (POST)
    document.getElementById("form-register").addEventListener("submit", async (e) => {
        e.preventDefault();

        const nome = campoNome.value.trim();
        const cpf = campoCpf.value.trim();
        const email = campoEmail.value.trim();
        const senha = campoSenha.value.trim();

        if (!nome || !cpf || !email || !senha) {
            alert("Não deixe nenhum campo em branco ou apenas com espaços.");
            return;
        }

        if (cpf.length !== 11) {
            alert("O CPF deve conter exatamente 11 números.");
            return;
        }

        try {
            await apiFetch("/Clientes/registrar", {
                method: "POST",
                body: JSON.stringify({ nome, cpf, email, senha })
            });
            mostrarAviso("Cliente registado com sucesso! Já pode iniciar sessão.");
            document.getElementById("form-register").reset();
            document.getElementById("tab-login").click();
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Submissão do formulário de login (Entrar na Conta)
    document.getElementById("form-login").addEventListener("submit", async (e) => {
        e.preventDefault();
        await realizarLogin(false);
    });

    // Clique no botão Acesso Administrador
    document.getElementById("btn-login-admin").addEventListener("click", async () => {
        await realizarLogin(true);
    });

    // Logout
    document.getElementById("btn-logout").addEventListener("click", encerrarSessao);

    // Painel Administrativo
    document.getElementById("btn-toggle-admin").addEventListener("click", async () => {
        const painelAdmin = document.getElementById("painel-admin");
        const vaiAbrir = painelAdmin.classList.contains("hidden");
        painelAdmin.classList.toggle("hidden");
        if (vaiAbrir) {
            await carregarTodasContasAdmin();
        }
    });

    document.getElementById("btn-fechar-admin").addEventListener("click", () => {
        document.getElementById("painel-admin").classList.add("hidden");
    });

    document.getElementById("btn-atualizar-admin").addEventListener("click", async () => {
        await carregarTodasContasAdmin();
        mostrarAviso("Lista global de contas atualizada!");
    });

    // Painel de Perfil do Cliente
    document.getElementById("btn-toggle-perfil").addEventListener("click", () => {
        document.getElementById("perfil-nome").value = cliente.nome;
        document.getElementById("perfil-email").value = cliente.email;
        document.getElementById("painel-perfil").classList.toggle("hidden");
    });

    document.getElementById("btn-fechar-perfil").addEventListener("click", () => {
        document.getElementById("painel-perfil").classList.add("hidden");
    });

    document.getElementById("form-atualizar-cliente").addEventListener("submit", async (e) => {
        e.preventDefault();

        const nome = document.getElementById("perfil-nome").value.trim();
        const email = document.getElementById("perfil-email").value.trim();

        if (!nome || !email) {
            alert("Não deixe nenhum campo em branco ou apenas com espaços.");
            return;
        }

        try {
            const atualizado = await apiFetch("/Clientes", {
                method: "PUT",
                body: JSON.stringify({ nome, email })
            });
            cliente = atualizado;
            sessionStorage.setItem("nb_cliente", JSON.stringify(cliente));
            atualizarCabecalhoUsuario();
            document.getElementById("painel-perfil").classList.add("hidden");
            mostrarAviso("Dados cadastrais atualizados com sucesso!");
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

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

    // Criar Nova Conta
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
            if (!document.getElementById("painel-admin").classList.contains("hidden")) {
                await carregarTodasContasAdmin();
            }
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Carregar Conta e Extrato Selecionados
    document.getElementById("form-editar-conta").addEventListener("submit", async (e) => {
        e.preventDefault();
        const idEscolhido = parseInt(document.getElementById("editar-conta-tipo").value, 10);
        if (!idEscolhido) return;

        await selecionarConta(idEscolhido);
        mostrarAviso("Dados da conta e extrato atualizados!");
        document.getElementById("tabela-extrato").scrollIntoView({ behavior: "smooth", block: "center" });
    });

    // Encerrar Conta
    document.getElementById("btn-encerrar-conta").addEventListener("click", async () => {
        if (!contaSelecionadaId) return;
        if (!confirm("Deseja realmente encerrar esta conta? (O saldo precisa estar zerado)")) return;
        try {
            await apiFetch(`/Contas/${contaSelecionadaId}`, { method: "DELETE" });
            contaSelecionadaId = null;
            mostrarAviso("Conta encerrada com sucesso!");
            await carregarContas();
            if (!document.getElementById("painel-admin").classList.contains("hidden")) {
                await carregarTodasContasAdmin();
            }
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Depositar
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
            if (!document.getElementById("painel-admin").classList.contains("hidden")) {
                await carregarTodasContasAdmin();
            }
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Sacar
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
            if (!document.getElementById("painel-admin").classList.contains("hidden")) {
                await carregarTodasContasAdmin();
            }
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Transferir
    document.getElementById("form-transferencia").addEventListener("submit", async (e) => {
        e.preventDefault();
        const numeroContaDestino = document.getElementById("destino-numero").value.trim();
        if (!numeroContaDestino) {
            alert("Informe o número da conta de destino.");
            return;
        }

        try {
            await apiFetch("/Operacoes/transferir", {
                method: "POST",
                body: JSON.stringify({
                    contaOrigemId: contaSelecionadaId,
                    numeroContaDestino,
                    valor: parseFloat(document.getElementById("valor-transferencia").value)
                })
            });
            document.getElementById("destino-numero").value = "";
            document.getElementById("valor-transferencia").value = "";
            mostrarAviso("Transferência enviada com sucesso!");
            await carregarContas();
            if (!document.getElementById("painel-admin").classList.contains("hidden")) {
                await carregarTodasContasAdmin();
            }
        } catch (err) {
            mostrarAviso(err.message, "error");
        }
    });

    // Atualizar Extrato
    document.getElementById("btn-atualizar-extrato").addEventListener("click", carregarExtrato);

    // Inicialização automática caso já exista sessão
    if (token && cliente) {
        iniciarDashboard(cliente?.perfil === "Admin");
    }
});

// ==========================================
// FUNÇÕES DE SESSÃO, DASHBOARD E EXTRATO
// ==========================================
function encerrarSessao() {
    token = "";
    cliente = null;
    contaSelecionadaId = null;
    sessionStorage.removeItem("nb_token");
    sessionStorage.removeItem("nb_cliente");
    document.getElementById("auth-section").classList.remove("hidden");
    document.getElementById("dashboard-section").classList.add("hidden");
    document.getElementById("user-header").classList.add("hidden");
    document.getElementById("painel-perfil").classList.add("hidden");
    document.getElementById("painel-admin").classList.add("hidden");
    document.getElementById("btn-toggle-admin").classList.add("hidden");
    const areaContas = document.getElementById("area-contas-cliente");
    if (areaContas) areaContas.classList.remove("hidden");
}

async function carregarTodasContasAdmin() {
    try {
        const todas = await apiFetch("/Contas/todas");
        const tbody = document.getElementById("tabela-todas-contas");
        tbody.innerHTML = "";

        if (!todas || todas.length === 0) {
            tbody.innerHTML = "<tr><td colspan='5' style='color:#94a3b8'>Nenhuma conta cadastrada no sistema.</td></tr>";
            return;
        }

        todas.forEach((c) => {
            const titular = c.nomeCliente || c.clienteNome || c.titular || `Cliente #${c.clienteId ?? "-"}`;
            const tr = document.createElement("tr");
            tr.innerHTML = `
                <td>${c.id}</td>
                <td><strong>${c.numeroConta}</strong></td>
                <td>${c.tipoConta}</td>
                <td>${titular}</td>
                <td class="val-pos"><strong>${formatarMoeda(c.saldo)}</strong></td>
            `;
            tbody.appendChild(tr);
        });
    } catch (err) {
        mostrarAviso(err.message, "error");
    }
}

function atualizarCabecalhoUsuario() {
    const isAdmin = cliente?.perfil === "Admin";
    document.getElementById("welcome-text").textContent = isAdmin
        ? `Olá, ${cliente.nome} (Admin)`
        : `Olá, ${cliente.nome}`;

    const btnAdmin = document.getElementById("btn-toggle-admin");
    if (isAdmin) {
        btnAdmin.classList.remove("hidden");
    } else {
        btnAdmin.classList.add("hidden");
        document.getElementById("painel-admin").classList.add("hidden");
    }
}

async function iniciarDashboard(abrirPainelAdminAutomatico = false) {
    document.getElementById("auth-section").classList.add("hidden");
    document.getElementById("dashboard-section").classList.remove("hidden");
    document.getElementById("user-header").classList.remove("hidden");
    atualizarCabecalhoUsuario();

    const isAdmin = cliente?.perfil === "Admin";
    const areaContas = document.getElementById("area-contas-cliente");

    if (isAdmin) {
        if (areaContas) areaContas.classList.add("hidden");
        document.getElementById("painel-operacoes").classList.add("hidden");
        document.getElementById("painel-admin").classList.remove("hidden");
        await carregarTodasContasAdmin();
    } else {
        if (areaContas) areaContas.classList.remove("hidden");
        await carregarContas();
    }
}

async function carregarContas() {
    try {
        contas = await apiFetch("/Contas/minhas");
        const container = document.getElementById("lista-contas");
        const selectConta = document.getElementById("editar-conta-tipo");
        container.innerHTML = "";
        selectConta.innerHTML = "";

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

            const option = document.createElement("option");
            option.value = c.id;
            option.textContent = `${c.numeroConta} (${c.tipoConta}) — Saldo: ${formatarMoeda(c.saldo)}`;
            selectConta.appendChild(option);
        });

        const idParaSelecionar = contas.some((c) => c.id === contaSelecionadaId)
            ? contaSelecionadaId
            : contas[0].id;
        await selecionarConta(idParaSelecionar);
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
    document.getElementById("editar-conta-tipo").value = conta.id;

    await carregarExtrato();
}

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