<script setup lang="ts">
import { ref } from "vue";
import { invoke } from "@tauri-apps/api/core";

const greetMsg = ref("");
const name = ref("");
const caminho = ref("");
const isLoading = ref(false);
const errorMsg = ref("");

async function greet() {
  if (!name.value.trim()) {
    errorMsg.value = "Digite o conteudo antes de salvar.";
    greetMsg.value = "";
    return;
  }

  if (!caminho.value.trim()) {
    errorMsg.value = "Informe o caminho completo do arquivo.";
    greetMsg.value = "";
    return;
  }
  
  isLoading.value = true;
  errorMsg.value = "";
  greetMsg.value = "";
  
  try {
    // Monta o payload conforme esperado pelo TauriDotNetBridge
    const payload = {
      controller: "SalvaArquivo",
      action: "Salvar",
      data: {
        texto: {
          frase: name.value
        },
        caminho: caminho.value
      }
    };
    
    // Invoca a ponte em Rust passando o payload como string JSON
    const responseStr = await invoke<string>("dotnet_request", {
      request: JSON.stringify(payload)
    });
    
    // Processa a resposta no padrão RouteResponse
    const response = JSON.parse(responseStr);
    
    if (response.errorMessage) {
      errorMsg.value = response.errorMessage;
    } else {
      greetMsg.value = response.data;
    }
  } catch (err: any) {
    errorMsg.value = `Erro de comunicação com o backend: ${err.message || err}`;
  } finally {
    isLoading.value = false;
  }
}
</script>

<template>
  <main class="container">
    <div class="glass-card">
      <div class="header">
        <div class="logo-container">
          <a href="https://tauri.app" target="_blank">
            <img src="/tauri.svg" class="logo tauri" alt="Tauri logo" />
          </a>
          <span class="plus-sign">+</span>
          <div class="dotnet-badge">.NET C#</div>
        </div>
        <h1>Tauri com C#</h1>
        <p class="subtitle">Integração elegante de frontend web moderno com a robustez do C#</p>
      </div>

      <div class="interactive-area">
        <form @submit.prevent="greet" class="input-group">
          <input 
            id="greet-input" 
            v-model="name" 
            placeholder="Texto para salvar..." 
            class="premium-input"
            :disabled="isLoading"
            autocomplete="off"
          />
          <input
            id="path-input"
            v-model="caminho"
            placeholder="C:\tmp\arquivo.txt"
            class="premium-input"
            :disabled="isLoading"
            autocomplete="off"
          />
          <button type="submit" class="premium-button" :disabled="isLoading">
            <span v-if="isLoading" class="spinner"></span>
            <span v-else>Salvar</span>
          </button>
        </form>

        <Transition name="fade">
          <div v-if="greetMsg" class="result-box success">
            <div class="icon">💬</div>
            <div class="msg-content">
              <strong>Resposta do C#:</strong>
              <p>{{ greetMsg }}</p>
            </div>
          </div>
        </Transition>

        <Transition name="fade">
          <div v-if="errorMsg" class="result-box error">
            <div class="icon">⚠️</div>
            <div class="msg-content">
              <strong>Erro:</strong>
              <p>{{ errorMsg }}</p>
            </div>
          </div>
        </Transition>
      </div>

      <div class="footer">
        Desenvolvido com Tauri v2, Vue 3, Vite & .NET 10
      </div>
    </div>
  </main>
</template>

<style scoped>
/* Transições */
.fade-enter-active,
.fade-leave-active {
  transition: all 0.4s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
  transform: translateY(10px);
}

.glass-card {
  background: rgba(255, 255, 255, 0.45);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  border: 1px solid rgba(255, 255, 255, 0.55);
  border-radius: 24px;
  padding: 3rem 2.5rem;
  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.08), 
              inset 0 1px 0 rgba(255, 255, 255, 0.3);
  max-width: 620px;
  width: 90%;
  margin: 0 auto;
  transition: all 0.3s cubic-bezier(0.25, 0.8, 0.25, 1);
}

.glass-card:hover {
  box-shadow: 0 30px 60px rgba(0, 0, 0, 0.12),
              inset 0 1px 0 rgba(255, 255, 255, 0.4);
}

.logo-container {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.logo {
  height: 4.5rem;
  will-change: filter;
  transition: filter 0.5s ease, transform 0.5s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}

.logo.tauri:hover {
  filter: drop-shadow(0 0 20px #24c8db);
  transform: scale(1.08) rotate(5deg);
}

.plus-sign {
  font-size: 1.8rem;
  font-weight: 700;
  color: #6a737d;
  animation: pulse 2s infinite ease-in-out;
}

.dotnet-badge {
  background: linear-gradient(135deg, #512bd4, #8660fe);
  color: white;
  padding: 0.5rem 1.2rem;
  border-radius: 50px;
  font-weight: 700;
  font-size: 1.1rem;
  box-shadow: 0 4px 15px rgba(81, 43, 212, 0.35);
  letter-spacing: 0.5px;
  transition: all 0.3s ease;
}

.dotnet-badge:hover {
  transform: scale(1.05);
  box-shadow: 0 6px 20px rgba(81, 43, 212, 0.5);
}

h1 {
  font-size: 2.2rem;
  font-weight: 800;
  background: linear-gradient(135deg, #1f2937, #374151);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  margin: 0.5rem 0;
  letter-spacing: -0.5px;
}

.subtitle {
  font-size: 0.95rem;
  color: #4b5563;
  max-width: 440px;
  margin: 0 auto 2.5rem auto;
  line-height: 1.5;
}

.interactive-area {
  margin-bottom: 2rem;
}

.input-group {
  display: flex;
  gap: 0.75rem;
  margin-bottom: 1.5rem;
  position: relative;
}

.premium-input {
  flex: 1;
  border-radius: 14px;
  border: 1px solid rgba(0, 0, 0, 0.12);
  padding: 0.9rem 1.2rem;
  font-size: 1rem;
  font-weight: 500;
  color: #1f2937;
  background: rgba(255, 255, 255, 0.85);
  box-shadow: 0 4px 10px rgba(0, 0, 0, 0.02), inset 0 2px 4px rgba(0, 0, 0, 0.03);
  transition: all 0.3s ease;
}

.premium-input:focus {
  border-color: #512bd4;
  background: #ffffff;
  color: #000000;
  box-shadow: 0 0 0 4px rgba(81, 43, 212, 0.15), 0 4px 12px rgba(81, 43, 212, 0.08);
}

.premium-button {
  background: linear-gradient(135deg, #512bd4, #673ab7);
  color: white;
  border: none;
  border-radius: 14px;
  padding: 0.9rem 1.8rem;
  font-size: 0.95rem;
  font-weight: 600;
  cursor: pointer;
  box-shadow: 0 4px 15px rgba(81, 43, 212, 0.3);
  transition: all 0.3s cubic-bezier(0.25, 0.8, 0.25, 1);
  display: flex;
  align-items: center;
  justify-content: center;
  min-width: 140px;
}

.premium-button:hover {
  background: linear-gradient(135deg, #5c35e5, #7746cb);
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(81, 43, 212, 0.45);
}

.premium-button:active {
  transform: translateY(0);
  box-shadow: 0 2px 10px rgba(81, 43, 212, 0.35);
}

.premium-button:disabled {
  background: #a5b4fc;
  cursor: not-allowed;
  transform: none;
  box-shadow: none;
}

.result-box {
  display: flex;
  gap: 1rem;
  border-radius: 16px;
  padding: 1.25rem 1.5rem;
  text-align: left;
  line-height: 1.5;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.03);
  animation: slideIn 0.3s ease-out;
}

.result-box.success {
  background: rgba(240, 253, 250, 0.85);
  border: 1px solid rgba(45, 212, 191, 0.4);
  color: #0f766e;
}

.result-box.success .icon {
  font-size: 1.5rem;
}

.result-box.error {
  background: rgba(254, 242, 242, 0.85);
  border: 1px solid rgba(248, 113, 113, 0.4);
  color: #b91c1c;
}

.result-box.error .icon {
  font-size: 1.5rem;
}

.msg-content strong {
  font-size: 0.9rem;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  opacity: 0.8;
}

.msg-content p {
  margin: 0.3rem 0 0 0;
  font-size: 1.05rem;
  font-weight: 500;
}

.footer {
  font-size: 0.8rem;
  color: #6b7280;
  border-top: 1px solid rgba(0, 0, 0, 0.06);
  padding-top: 1.5rem;
}

/* Spinner */
.spinner {
  width: 20px;
  height: 20px;
  border: 3px solid rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  border-top-color: white;
  animation: spin 1s ease-in-out infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

@keyframes pulse {
  0%, 100% { opacity: 0.6; transform: scale(1); }
  50% { opacity: 1; transform: scale(1.15); }
}

@keyframes slideIn {
  from { opacity: 0; transform: translateY(15px); }
  to { opacity: 1; transform: translateY(0); }
}

/* Modo escuro do sistema */
@media (prefers-color-scheme: dark) {
  .glass-card {
    background: rgba(30, 30, 35, 0.45);
    border: 1px solid rgba(255, 255, 255, 0.08);
    box-shadow: 0 20px 40px rgba(0, 0, 0, 0.25), 
                inset 0 1px 0 rgba(255, 255, 255, 0.05);
  }
  
  .glass-card:hover {
    box-shadow: 0 30px 60px rgba(0, 0, 0, 0.35);
  }
  
  h1 {
    background: linear-gradient(135deg, #f3f4f6, #d1d5db);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
  }
  
  .subtitle {
    color: #9ca3af;
  }
  
  .premium-input {
    background: rgba(20, 20, 25, 0.8);
    border: 1px solid rgba(255, 255, 255, 0.08);
    color: #e5e7eb;
    box-shadow: 0 4px 10px rgba(0, 0, 0, 0.2), inset 0 2px 4px rgba(0, 0, 0, 0.1);
  }
  
  .premium-input:focus {
    border-color: #8660fe;
    background: #ffffff;
    color: #000000;
    box-shadow: 0 0 0 4px rgba(134, 96, 254, 0.2), 0 4px 12px rgba(134, 96, 254, 0.15);
  }
  
  .result-box.success {
    background: rgba(13, 27, 24, 0.85);
    border: 1px solid rgba(45, 212, 191, 0.2);
    color: #2dd4bf;
  }
  
  .result-box.error {
    background: rgba(28, 15, 15, 0.85);
    border: 1px solid rgba(248, 113, 113, 0.2);
    color: #f87171;
  }
  
  .footer {
    color: #9ca3af;
    border-top: 1px solid rgba(255, 255, 255, 0.06);
  }
}
</style>

<style>
/* Reset de estilos da página para centralizar com gradiente elegante */
:root {
  background: radial-gradient(circle at top right, #fdfbf7, #f5f3f0 30%, #e2e8f0 100%);
  min-height: 100vh;
}

@media (prefers-color-scheme: dark) {
  :root {
    background: radial-gradient(circle at top right, #1d1a2f, #110e1a 40%, #08060d 100%);
    color: #f3f4f6;
  }
}

.container {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  padding: 2rem 0;
  box-sizing: border-box;
}
</style>
