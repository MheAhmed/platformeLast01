<template>
  <div class="register-container">
    <!-- COUCHES D'ARRIÈRE-PLAN CLAIR -->
    <div class="background-overlay"></div>
    <div class="glow-orb orb-amber"></div>
    <div class="glow-orb orb-blue"></div>
    <div class="tech-grid-subtle"></div>

    <!-- ASSISTANT ROBOT IA (Version Claire) -->
    <div class="ai-robot-wrapper">
      <div class="robot-float">
        <svg class="modern-robot" viewBox="0 0 200 200" width="160">
          <defs>
            <linearGradient id="botGradLight" x1="0%" y1="0%" x2="100%" y2="100%">
              <stop offset="0%" style="stop-color:#ffffff" />
              <stop offset="100%" style="stop-color:#f1f5f9" />
            </linearGradient>
            <filter id="glowGold">
              <feGaussianBlur stdDeviation="2" result="blur"/>
              <feMerge>
                <feMergeNode in="blur"/><feMergeNode in="SourceGraphic"/>
              </feMerge>
            </filter>
          </defs>
          <!-- Corps Blanc/Argent -->
          <rect x="55" y="50" width="90" height="80" rx="25" fill="url(#botGradLight)" stroke="#e2e8f0" stroke-width="2"/>
          <!-- Visière Sombre -->
          <rect x="65" y="65" width="70" height="30" rx="15" fill="#1e293b" />
          <!-- Yeux LED Ambrés -->
          <g class="robot-eyes" filter="url(#glowGold)">
            <circle cx="85" cy="80" r="4" fill="#eab308">
              <animate attributeName="opacity" values="1;0.4;1" dur="2.5s" repeatCount="indefinite" />
            </circle>
            <circle cx="115" cy="80" r="4" fill="#eab308">
              <animate attributeName="opacity" values="1;0.4;1" dur="2.5s" repeatCount="indefinite" />
            </circle>
          </g>
          <!-- Scanner Laser -->
          <line x1="70" y1="80" x2="130" y2="80" stroke="#eab308" stroke-width="0.5" opacity="0.5">
             <animate attributeName="y1" values="70;90;70" dur="2s" repeatCount="indefinite" />
             <animate attributeName="y2" values="70;90;70" dur="2s" repeatCount="indefinite" />
          </line>
          <!-- Détails Ambrés -->
          <circle cx="55" cy="90" r="5" fill="#eab308" />
          <circle cx="145" cy="90" r="5" fill="#eab308" />
        </svg>
      </div>
      <div class="robot-shadow"></div>
    </div>

    <div class="register-box animate__animated animate__fadeInUp">
      
      <!-- Header avec Logo -->
      <div class="text-center mb-4">
        <router-link to="/" class="brand-link">
          <div class="brand-logo-wrapper">
             <div class="brand-logo">E</div>
             <div class="logo-pulse-ring"></div>
          </div>
          <h3 class="brand-title">Evalua<span>Tech</span></h3>
        </router-link>
        <p class="brand-subtitle">Enregistrement de votre organisation</p>
      </div>

      <!-- 1. SUCCESS MESSAGE -->
      <div v-if="requestSent" class="text-center animate__animated animate__zoomIn py-4">
        <div class="success-icon-wrapper mb-4">
          <i class="fa fa-check"></i>
        </div>
        <h4 class="fw-bold text-slate-800">Demande envoyée !</h4>
        <p class="text-slate-500 small px-2">
          Votre demande pour <strong>{{ form.nomEntreprise }}</strong> est en attente de validation. 
          Un email de confirmation vous sera envoyé prochainement.
        </p>
        <button @click="router.push('/login')" class="btn-amber-lg w-100 mt-4">
          Retour à la connexion
        </button>
      </div>

      <!-- 2. REGISTER FORM -->
      <form v-else @submit.prevent="handleRegister" class="auth-form">
        <div v-if="errorMessage" class="alert-light-error mb-4">
          <i class="fa fa-exclamation-circle me-2"></i> {{ errorMessage }}
        </div>

        <div class="form-group mb-3">
          <label class="custom-label"><i class="fa fa-building me-2"></i>Nom de l'entreprise</label>
          <input v-model="form.nomEntreprise" type="text" class="custom-input" placeholder="Ex: Ma Société SAS" required>
        </div>
        
        <div class="form-group mb-3">
          <label class="custom-label"><i class="fa fa-user-tie me-2"></i>Nom du Responsable</label>
          <input v-model="form.nomResponsable" type="text" class="custom-input" placeholder="Ex: Jean Dupont" required>
        </div>

        <div class="form-group mb-3">
          <label class="custom-label"><i class="fa fa-envelope me-2"></i>Email Professionnel</label>
          <input v-model="form.emailResponsable" type="email" class="custom-input" placeholder="nom@entreprise.com" required>
        </div>

        <div class="form-group mb-4">
          <label class="custom-label"><i class="fa fa-id-card me-2"></i>Matricule Fiscale</label>
          <input v-model="form.matriculeFiscale" type="text" class="custom-input" placeholder="Ex: 1234567/A">
        </div>

        <button type="submit" class="btn-amber-lg w-100" :disabled="isLoading">
          <span v-if="isLoading"><i class="fa fa-robot fa-spin me-2"></i> Analyse des données...</span>
          <span v-else>TRANSMETTRE LE DOSSIER <i class="fa fa-paper-plane ms-2"></i></span>
        </button>

        <div class="mt-4 text-center">
            <router-link to="/login" class="login-link">
                Déjà inscrit ? <strong>Se connecter</strong>
            </router-link>
        </div>
      </form>

      <div class="mt-4 text-center">
        <router-link to="/" class="back-link">
          <i class="fa fa-arrow-left me-2"></i> Retour au terminal
        </router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { useRouter } from 'vue-router';
import axios from 'axios';

const router = useRouter();
const isLoading = ref(false);
const requestSent = ref(false);
const errorMessage = ref('');

const form = reactive({
  nomEntreprise: '',
  nomResponsable: '',
  emailResponsable: '',
  matriculeFiscale: ''
});

const handleRegister = async () => {
  try {
    isLoading.value = true;
    errorMessage.value = "";
    await axios.post('http://localhost:5172/api/Registration', form);
    requestSent.value = true;
  } catch (error) {
    errorMessage.value = "Erreur de connexion au serveur d'inscription.";
  } finally {
    isLoading.value = false;
  }
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap');

.register-container {
  font-family: 'Plus Jakarta Sans', sans-serif;
  min-height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
  background-color: #f8fafc;
  position: relative;
  overflow: hidden;
  padding: 40px 20px;
}

/* --- DECORATIONS --- */
.background-overlay {
  position: absolute; inset: 0;
  background: radial-gradient(circle at center, transparent 0%, #f1f5f9 100%);
  z-index: 0;
}
.glow-orb {
  position: absolute; border-radius: 50%; filter: blur(100px); z-index: 1; opacity: 0.3;
}
.orb-amber { width: 400px; height: 400px; background: #fbbf24; top: -10%; left: -10%; }
.orb-blue { width: 350px; height: 350px; background: #60a5fa; bottom: -5%; right: -5%; }

.tech-grid-subtle {
  position: absolute; inset: 0;
  background-image: linear-gradient(rgba(148, 163, 184, 0.05) 1px, transparent 1px),
                    linear-gradient(90deg, rgba(148, 163, 184, 0.05) 1px, transparent 1px);
  background-size: 50px 50px;
  z-index: 1;
}

/* --- ROBOT IA --- */
.ai-robot-wrapper {
  position: absolute; top: 3%; z-index: 10;
  display: flex; flex-direction: column; align-items: center;
}
.robot-float { animation: robotFloat 4s ease-in-out infinite; }
@keyframes robotFloat {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-15px); }
}
.robot-shadow {
  width: 50px; height: 6px; background: rgba(0,0,0,0.05);
  border-radius: 50%; filter: blur(4px); margin-top: 8px;
}

/* --- REGISTER BOX --- */
.register-box {
  width: 100%; max-width: 480px;
  background: rgba(255, 255, 255, 0.85);
  backdrop-filter: blur(20px);
  border: 1px solid rgba(255, 255, 255, 1);
  border-radius: 35px;
  padding: 45px;
  z-index: 5;
  box-shadow: 0 30px 60px -12px rgba(0, 0, 0, 0.08);
}

/* --- BRANDING --- */
.brand-logo-wrapper { position: relative; width: 50px; height: 50px; margin: 0 auto 15px; }
.brand-logo {
  width: 100%; height: 100%; background: #0f172a; color: white;
  border-radius: 14px; display: flex; align-items: center; justify-content: center;
  font-weight: 800; font-size: 24px; position: relative; z-index: 2;
}
.logo-pulse-ring {
  position: absolute; inset: -5px; border: 2px solid #eab308; border-radius: 18px;
  animation: pulse 2s infinite; opacity: 0.5;
}
@keyframes pulse { 0% { transform: scale(1); opacity: 0.5; } 100% { transform: scale(1.3); opacity: 0; } }

.brand-title { font-weight: 800; color: #0f172a; font-size: 28px; margin: 0; }
.brand-title span { color: #eab308; }
.brand-subtitle { color: #64748b; font-size: 14px; font-weight: 500; margin-top: 5px; }

/* --- INPUTS --- */
.custom-label { 
  display: block; font-weight: 700; color: #1e293b; font-size: 13px; 
  margin-bottom: 8px; margin-left: 5px; 
}
.custom-input {
  width: 100%; padding: 14px 20px; background: #f8fafc;
  border: 1px solid #e2e8f0; border-radius: 16px;
  color: #0f172a; font-size: 14px; transition: 0.3s;
}
.custom-input:focus { 
  outline: none; border-color: #eab308; background: #fff;
  box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.1); 
}

/* --- BUTTONS --- */
.btn-amber-lg {
  background: #eab308; color: white; border: none; padding: 16px;
  border-radius: 18px; font-weight: 800; letter-spacing: 0.5px;
  transition: 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}
.btn-amber-lg:hover:not(:disabled) {
  background: #0f172a; transform: translateY(-3px);
  box-shadow: 0 10px 20px rgba(15, 23, 42, 0.2);
}
.btn-amber-lg:disabled { opacity: 0.6; cursor: not-allowed; }

/* --- LINKS --- */
.login-link { color: #64748b; text-decoration: none; font-size: 14px; }
.login-link strong { color: #eab308; }
.back-link { color: #94a3b8; text-decoration: none; font-size: 14px; font-weight: 700; transition: 0.3s; }
.back-link:hover { color: #0f172a; }

/* --- SUCCESS & ERRORS --- */
.success-icon-wrapper {
  width: 70px; height: 70px; background: #fefce8; color: #eab308;
  border-radius: 50%; display: flex; align-items: center; justify-content: center;
  font-size: 30px; margin: 0 auto; border: 2px solid #fef3c7;
}
.alert-light-error {
  background: #fef2f2; border: 1px solid #fecaca; color: #dc2626;
  padding: 12px; border-radius: 14px; font-size: 13px; font-weight: 600;
}

.text-slate-800 { color: #1e293b; }
.text-slate-500 { color: #64748b; }
</style>