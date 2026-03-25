<template>
  <div class="login-container">
    <!-- COUCHES D'ARRIÈRE-PLAN -->
    <div class="background-overlay"></div>
    <div class="glow-orb orb-amber"></div>
    <div class="glow-orb orb-blue"></div>
    <div class="tech-grid-subtle"></div>

    <!-- ASSISTANT ROBOT IA (Agrandi et repositionné) -->
    <div class="ai-robot-wrapper">
      <div class="robot-float">
        <svg class="modern-robot" viewBox="0 0 200 200" width="180">
          <defs>
            <linearGradient id="botGrad" x1="0%" y1="0%" x2="100%" y2="100%">
              <stop offset="0%" style="stop-color:#ffffff" />
              <stop offset="100%" style="stop-color:#f1f5f9" />
            </linearGradient>
            <filter id="glowGold">
              <feGaussianBlur stdDeviation="3" result="blur"/>
              <feMerge><feMergeNode in="blur"/><feMergeNode in="SourceGraphic"/></feMerge>
            </filter>
          </defs>
          <rect x="55" y="50" width="90" height="85" rx="28" fill="url(#botGrad)" stroke="#e2e8f0" stroke-width="2"/>
          <rect x="65" y="65" width="70" height="32" rx="16" fill="#1e293b" />
          <g filter="url(#glowGold)">
            <circle cx="85" cy="81" r="5" fill="#eab308">
              <animate attributeName="opacity" values="1;0.3;1" dur="2s" repeatCount="indefinite" />
            </circle>
            <circle cx="115" cy="81" r="5" fill="#eab308">
              <animate attributeName="opacity" values="1;0.3;1" dur="2s" repeatCount="indefinite" />
            </circle>
          </g>
          <path d="M85 110 Q100 118 115 110" stroke="#cbd5e1" stroke-width="2" fill="none" stroke-linecap="round" />
        </svg>
      </div>
      <div class="robot-shadow"></div>
    </div>

    <!-- CARTE DE CONNEXION -->
    <div class="login-box animate__animated animate__fadeInUp">
      
      <!-- Logo & Titre -->
      <div class="text-center mb-5">
        <router-link to="/" class="brand-link">
          <h3 class="brand-title">Evalua<span>Tech</span></h3>
          <p class="brand-subtitle">SYSTÈME D'ACCÈS INTELLIGENT</p>
        </router-link>
      </div>
  
      <Transition name="fade-slide" mode="out-in">
        <!-- État Succès -->
        <div v-if="requestSent" class="text-center py-5" key="success">
          <div class="success-icon">
            <i class="fa fa-check-circle"></i>
          </div>
          <h4 class="fw-bold text-slate-800">Accès Autorisé</h4>
          <p class="text-slate-500">Initialisation de votre terminal...</p>
        </div>

        <!-- Formulaire -->
        <div v-else key="form">
          <!-- Bouton Google Corrigé (Standard & Pro) -->
          <div class="google-wrapper mb-4">
            <div id="googleButtonPlaceholder"></div>
          </div>

          <div class="divider">
            <span>OU IDENTIFICATION MANUELLE</span>
          </div>

          <form @submit.prevent="handleClassicLogin" class="auth-form">
            <div v-if="errorMessage" class="alert-cyber mb-4">
              <i class="fa fa-exclamation-circle me-2"></i> {{ errorMessage }}
            </div>

            <!-- Champ Email -->
            <div class="input-group-cyber mb-3">
              <div class="input-icon"><i class="fa fa-envelope"></i></div>
              <input v-model="loginForm.email" type="email" class="cyber-input" placeholder="Email professionnel" required>
            </div>
            
            <!-- Champ Mot de passe -->
            <div class="input-group-cyber mb-3">
              <div class="input-icon"><i class="fa fa-lock"></i></div>
              <input :type="showPassword ? 'text' : 'password'" v-model="loginForm.password" class="cyber-input" placeholder="Mot de passe" required>
              <div class="eye-toggle" @click="showPassword = !showPassword">
                <i :class="['fa', showPassword ? 'fa-eye-slash' : 'fa-eye']"></i>
              </div>
            </div>

            <!-- Options Supplémentaires -->
            <div class="d-flex justify-content-between align-items-center mb-4 px-1">
              <label class="remember-me">
                <input type="checkbox" v-model="loginForm.remember">
                <span class="checkmark"></span>
                Se souvenir de moi
              </label>
              <router-link to="/forgot-password" class="link-forgot">Mot de passe oublié ?</router-link>
            </div>

            <!-- Bouton Submit avec Dégradé -->
            <button type="submit" class="btn-primary-gradient" :disabled="isLoading">
              <span v-if="isLoading" class="spinner-border spinner-border-sm me-2"></span>
              <span v-else>SE CONNECTER <i class="fa fa-arrow-right ms-2"></i></span>
            </button>
          </form>

          <div class="text-center mt-4">
            <p class="text-footer">Pas encore de compte ? <router-link to="/register" class="link-amber">S'enregistrer</router-link></p>
          </div>
        </div>
      </Transition>

      <div class="mt-5 text-center">
        <router-link to="/" class="btn-back">
          <i class="fa fa-chevron-left me-2"></i> Retour au portail
        </router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { googleSdkLoaded } from 'vue3-google-login';
import api from '@/services/api';

const authStore = useAuthStore();
const router = useRouter();
const isLoading = ref(false);
const errorMessage = ref('');
const requestSent = ref(false); 
const showPassword = ref(false);
const loginForm = reactive({ email: '', password: '' });

onMounted(() => {
  googleSdkLoaded((google) => {
    google.accounts.id.initialize({
      client_id: '387387561163-i1qqrq1mtuqrmkj3vl978ed9j4o392bk.apps.googleusercontent.com',
      callback: handleGoogleLogin,
    });
    google.accounts.id.renderButton(
      document.getElementById("googleButtonPlaceholder"),
      { theme: "outline", size: "large", shape: "pill" }
    );
  });
});

const handleGoogleLogin = async (response) => {
  try {
    if (!response.credential) return;
    isLoading.value = true;
    errorMessage.value = '';
    const res = await api.googleLogin({ idToken: response.credential });
    handleAuthSuccess(res.data);
  } catch (error) {
    errorMessage.value = error.response?.data || "Erreur de connexion Google IA.";
  } finally { isLoading.value = false; }
};

const handleClassicLogin = async () => {
  errorMessage.value = '';
  isLoading.value = true;
  try {
    const response = await api.login({ email: loginForm.email, password: loginForm.password });
    handleAuthSuccess(response.data);
  } catch (error) {
    errorMessage.value = error.response?.data || "Identifiants invalides.";
  } finally { isLoading.value = false; }
};

const handleAuthSuccess = (data) => {
    const { token, nom, role, email } = data;
    authStore.setUser({ name: nom, email: email || loginForm.email }, role, token);
    requestSent.value = true;
    setTimeout(() => {
      const normalizedRole = role.toUpperCase();
      if (normalizedRole === 'SUPERADMIN' || normalizedRole === 'SUPER_ADMIN') {
        router.push('/super-admin');
      } else {
        router.push('/dashboard');
      }
    }, 1500);
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;600;700;800&display=swap');

.login-container {
  font-family: 'Plus Jakarta Sans', sans-serif;
  min-height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
  background-color: #f8fafc;
  position: relative;
  overflow: hidden;
}

/* --- DÉCORATIONS D'ARRIÈRE-PLAN --- */
.background-overlay {
  position: absolute; inset: 0;
  background: radial-gradient(circle at 30% 30%, #ffffff 0%, #f1f5f9 100%);
  z-index: 0;
}
.glow-orb {
  position: absolute; border-radius: 50%; filter: blur(120px); z-index: 1; opacity: 0.2;
}
.orb-amber { width: 500px; height: 500px; background: #fbbf24; top: -10%; left: -10%; }
.orb-blue { width: 400px; height: 400px; background: #60a5fa; bottom: -5%; right: -5%; }

.tech-grid-subtle {
  position: absolute; inset: 0;
  background-image: linear-gradient(rgba(148, 163, 184, 0.08) 1px, transparent 1px),
                    linear-gradient(90deg, rgba(148, 163, 184, 0.08) 1px, transparent 1px);
  background-size: 45px 45px;
  z-index: 1;
}

/* --- ROBOT IA --- */
.ai-robot-wrapper {
  position: absolute; top: 2%; z-index: 10;
  display: flex; flex-direction: column; align-items: center;
}
.robot-float { animation: robotFloat 4s ease-in-out infinite; }
@keyframes robotFloat { 0%, 100% { transform: translateY(0); } 50% { transform: translateY(-15px); } }

.robot-shadow {
  width: 50px; height: 6px; background: rgba(0,0,0,0.04);
  border-radius: 50%; filter: blur(4px); margin-top: 5px;
}

/* --- CARTE DE CONNEXION --- */
.login-box {
  width: 100%; max-width: 440px;
  background: rgba(255, 255, 255, 0.96);
  backdrop-filter: blur(20px);
  border: 1px solid rgba(255, 255, 255, 1);
  border-radius: 32px;
  padding: 50px 40px;
  z-index: 5;
  box-shadow: 0 25px 60px -15px rgba(0, 0, 0, 0.08);
}

/* --- TITRE BRAND --- */
.brand-link { text-decoration: none; }
.brand-title { font-weight: 800; color: #0f172a; font-size: 32px; margin: 0; letter-spacing: -1px; }
.brand-title span { color: #eab308; }
.brand-subtitle { color: #94a3b8; font-size: 11px; font-weight: 700; letter-spacing: 2px; margin-top: 5px; }

/* --- BOUTON GOOGLE --- */
.btn-google-custom {
  width: 100%; display: flex; align-items: center; justify-content: center; gap: 12px;
  padding: 14px; background: #fff; border: 1px solid #e2e8f0; border-radius: 16px;
  font-weight: 600; color: #475569; transition: 0.3s; cursor: pointer;
}
.btn-google-custom img { width: 20px; }
.btn-google-custom:hover { background: #f8fafc; border-color: #cbd5e1; box-shadow: 0 4px 10px rgba(0,0,0,0.03); }

/* --- CHAMPS DE SAISIE --- */
.input-group-cyber {
  position: relative; display: flex; align-items: center;
  background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 16px;
  transition: 0.3s;
}
.input-group-cyber:focus-within {
  border-color: #eab308; background: #fff;
  box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.08);
}
.input-icon { padding-left: 18px; color: #94a3b8; font-size: 14px; }
.cyber-input {
  width: 100%; background: transparent; border: none; padding: 15px 15px;
  color: #1e293b; outline: none; font-size: 14px; font-weight: 500;
}
.eye-toggle { padding-right: 18px; color: #94a3b8; cursor: pointer; transition: 0.2s; }
.eye-toggle:hover { color: #eab308; }

/* --- OPTIONS SUPPLÉMENTAIRES --- */
.remember-me {
  display: flex; align-items: center; gap: 8px;
  font-size: 13px; color: #64748b; font-weight: 500; cursor: pointer;
  user-select: none;
}
.remember-me input { display: none; }
.checkmark {
  width: 18px; height: 18px; border: 2px solid #e2e8f0; border-radius: 6px;
  position: relative; transition: 0.3s;
}
.remember-me input:checked + .checkmark {
  background: #eab308; border-color: #eab308;
}
.remember-me input:checked + .checkmark::after {
  content: "✓"; position: absolute; color: #fff; font-size: 12px;
  top: 50%; left: 50%; transform: translate(-50%, -50%);
}
.link-forgot { font-size: 13px; color: #eab308; text-decoration: none; font-weight: 600; }
.link-forgot:hover { text-decoration: underline; }

/* --- BOUTON PRINCIPAL --- */
.btn-primary-gradient {
  width: 100%; padding: 18px; 
  background: linear-gradient(135deg, #eab308 0%, #facc15 100%);
  color: #fff; border: none; border-radius: 16px;
  font-weight: 800; font-size: 15px; cursor: pointer;
  box-shadow: 0 10px 20px -5px rgba(234, 179, 8, 0.3);
  transition: 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}
.btn-primary-gradient:hover {
  transform: translateY(-2px);
  box-shadow: 0 15px 25px -5px rgba(234, 179, 8, 0.4);
}

/* --- SÉPARATEUR --- */
.divider { display: flex; align-items: center; margin: 30px 0; color: #cbd5e1; }
.divider::before, .divider::after { content: ""; flex: 1; height: 1px; background: #e2e8f0; }
.divider span { padding: 0 15px; font-size: 10px; font-weight: 800; letter-spacing: 1.2px; }

/* --- LIENS --- */
.text-footer { font-size: 14px; color: #64748b; }
.link-amber { color: #eab308; font-weight: 700; text-decoration: none; }
.btn-back { color: #94a3b8; text-decoration: none; font-size: 14px; font-weight: 600; transition: 0.3s; }
.btn-back:hover { color: #0f172a; }

/* --- ÉTAT SUCCÈS --- */
.success-icon { font-size: 4rem; color: #eab308; margin-bottom: 15px; animation: bounceIn 0.5s; }
@keyframes bounceIn { 0% { transform: scale(0.3); opacity: 0; } 50% { transform: scale(1.05); } 100% { transform: scale(1); opacity: 1; } }

/* --- ALERTES --- */
.alert-cyber {
  background: #fff1f2; border: 1px solid #fecaca; color: #e11d48;
  padding: 12px; border-radius: 12px; font-size: 13px; font-weight: 600;
}

.fade-slide-enter-active, .fade-slide-leave-active { transition: all 0.4s ease; }
.fade-slide-enter-from { opacity: 0; transform: translateY(10px); }
.fade-slide-leave-to { opacity: 0; transform: translateY(-10px); }
</style>