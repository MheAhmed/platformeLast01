<template>
  <div class="activation-container">
    <div class="mesh-background"></div>

    <div class="login-box shadow-xl animate__animated animate__fadeIn">
      <div class="text-center mb-5">
        <div class="ai-logo-circle mb-3">
          <i class="fa fa-key"></i>
        </div>
        <h3 class="brand-title">Activation</h3>
        <p class="brand-subtitle">Créez votre mot de passe sécurisé</p>
      </div>

      <div v-if="success" class="text-center animate__animated animate__zoomIn">
        <div class="success-icon mb-4">
          <i class="fa fa-check-circle fa-4x text-success"></i>
        </div>
        <h4 class="fw-bold text-slate-800">Compte Activé !</h4>
        <p class="text-muted small px-3">
          Votre compte est désormais prêt. Vous pouvez vous connecter.
        </p>
        <button @click="router.push('/login')" class="btn-primary-indigo w-100 mt-3">
          Aller à la connexion
        </button>
      </div>

      <form v-else @submit.prevent="handleActivate" class="auth-form">
        <div v-if="errorMessage" class="alert alert-danger py-2 small mb-3 border-0">
          <i class="fa fa-exclamation-circle me-2"></i> {{ errorMessage }}
        </div>

        <div class="form-group mb-3 text-start">
          <label class="custom-label">Mot de passe</label>
          <input v-model="password" type="password" class="custom-input" placeholder="••••••••" required>
        </div>
        <div class="form-group mb-4 text-start">
          <label class="custom-label">Confirmez le mot de passe</label>
          <input v-model="confirmPassword" type="password" class="custom-input" placeholder="••••••••" required>
        </div>

        <button type="submit" class="btn-primary-indigo w-100" :disabled="isLoading">
          <span v-if="isLoading"><i class="fa fa-spinner fa-spin"></i> Activation...</span>
          <span v-else>Activer le compte <i class="fa fa-check ms-2"></i></span>
        </button>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import axios from 'axios';

const route = useRoute();
const router = useRouter();

const password = ref('');
const confirmPassword = ref('');
const isLoading = ref(false);
const errorMessage = ref('');
const success = ref(false);
const token = ref('');

onMounted(() => {
  token.value = route.query.token;
  if (!token.value) {
    errorMessage.value = "Token d'activation manquant.";
  }
});

const handleActivate = async () => {
  if (password.value !== confirmPassword.value) {
    errorMessage.value = "Les mots de passe ne correspondent pas.";
    return;
  }

  if (password.value.length < 6) {
      errorMessage.value = "Le mot de passe doit faire au moins 6 caractères.";
      return;
  }

  try {
    isLoading.value = true;
    errorMessage.value = "";

    await axios.post('http://localhost:5172/api/Auth/activate', {
      token: token.value,
      password: password.value
    });

    success.value = true;
  } catch (error) {
    console.error("Erreur activation:", error);
    if (error.response) {
      errorMessage.value = typeof error.response.data === 'string' ? error.response.data : "Erreur lors de l'activation.";
    } else {
      errorMessage.value = "Impossible de contacter le serveur.";
    }
  } finally {
    isLoading.value = false;
  }
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap');

.activation-container {
  font-family: 'Plus Jakarta Sans', sans-serif;
  height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
  background-color: #f8fafc;
  position: relative;
  overflow: hidden;
}

.mesh-background {
  position: absolute;
  top: 0; left: 0; width: 100%; height: 100%;
  background-image: 
    radial-gradient(at 0% 0%, rgba(79, 70, 229, 0.05) 0px, transparent 50%),
    radial-gradient(at 100% 100%, rgba(6, 182, 212, 0.05) 0px, transparent 50%);
  z-index: 0;
}

/* On réutilise les styles du login */
.login-box {
  width: 100%;
  max-width: 440px;
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 28px;
  padding: 48px;
  z-index: 1;
}

.ai-logo-circle {
  width: 60px; height: 60px; background: #4f46e5;
  color: white; border-radius: 18px;
  display: flex; align-items: center; justify-content: center;
  margin: 0 auto; font-size: 26px;
  box-shadow: 0 10px 15px -3px rgba(79, 70, 229, 0.3);
}

.brand-title { font-weight: 800; color: #1e293b; letter-spacing: -1.5px; font-size: 30px; margin-top: 10px;}
.brand-subtitle { color: #64748b; font-size: 14px; font-weight: 500; }

.custom-label { display: block; font-weight: 700; color: #1e293b; font-size: 13px; margin-bottom: 8px; margin-left: 4px; }
.custom-input {
  width: 100%; padding: 12px 16px; background: #ffffff;
  border: 1px solid #e2e8f0; border-radius: 12px;
  color: #1e293b; font-size: 14px; transition: 0.2s;
}
.custom-input:focus { outline: none; border-color: #4f46e5; box-shadow: 0 0 0 4px rgba(79, 70, 229, 0.1); }

.btn-primary-indigo {
  background: #4f46e5; color: white; border: none;
  padding: 14px; border-radius: 12px; font-weight: 700; transition: 0.3s;
}
.btn-primary-indigo:hover { transform: translateY(-2px); background: #4338ca; box-shadow: 0 10px 20px rgba(79, 70, 229, 0.2); }
.btn-primary-indigo:disabled { background: #a5a6f6; cursor: not-allowed; }
</style>
