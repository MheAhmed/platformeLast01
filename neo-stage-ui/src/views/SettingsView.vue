<template>
  <div class="admin-dashboard-container">
    <!-- COUCHES D'ARRIÈRE-PLAN (Style Signature EvaluaTech) -->
    <div class="background-overlay"></div>
    <div class="glow-orb orb-amber"></div>
    <div class="glow-orb orb-indigo"></div>
    <div class="tech-grid-subtle"></div>

    <div class="d-flex position-relative z-index-10">
      <AppSidebar />

      <div class="content flex-grow-1">
        <AppNavbar />

        <div class="p-4 pt-0 main-viewport animate__animated animate__fadeIn">
          
          <!-- HEADER SECTION -->
          <header class="d-flex justify-content-between align-items-end mb-5 mt-4">
            <div class="header-content">
              <div class="badge-tech mb-2">
                <span class="pulse-dot"></span> PARAMÈTRES DU TERMINAL
              </div>
              <h1 class="display-title">Configuration <span>Système</span></h1>
              <p class="brand-subtitle text-uppercase">Gérez vos privilèges et l'identité de votre espace {{ roleDisplay }}</p>
            </div>
          </header>

          <div class="row g-4">
            <!-- NAVIGATION LATÉRALE (Bento Style) -->
            <div class="col-lg-3">
              <div class="glass-surface p-3 sticky-top" style="top: 20px; z-index: 10;">
                <div class="settings-nav-matrix">
                  <button v-for="tab in filteredTabs" :key="tab.id" 
                          @click="activeTab = tab.id"
                          :class="['nav-matrix-btn', { active: activeTab === tab.id }]">
                    <div class="icon-shell">
                      <i :class="tab.icon"></i>
                    </div>
                    <span>{{ tab.label.toUpperCase() }}</span>
                  </button>
                </div>
              </div>
            </div>

            <!-- PANNEAU DE CONTENU (Main Surface) -->
            <div class="col-lg-9">
              <div class="glass-surface p-5 border-amber-soft shadow-lg">
                
                <!-- SECTION : PROFIL -->
                <div v-if="activeTab === 'profile'" class="settings-section">
                  <h5 class="label-heading mb-4 text-dark">Informations Personnelles</h5>
                  <div class="profile-neural-upload mb-5">
                    <div class="avatar-vessel">
                      <img :src="`https://ui-avatars.com/api/?name=${userName}&background=0f172a&color=eab308&size=128`" alt="Avatar">
                      <button class="btn-edit-neural"><i class="fa-solid fa-camera"></i></button>
                    </div>
                    <div class="ms-4">
                      <h4 class="fw-800 m-0 text-dark">{{ userName }}</h4>
                      <p class="text-slate-400 small m-0">Synchronisé avec le registre central</p>
                    </div>
                  </div>
                  
                  <div class="row g-4">
                    <div class="col-md-6">
                      <label class="cyber-label">Nom d'affichage</label>
                      <input type="text" class="cyber-input" v-model="userName">
                    </div>
                    <div class="col-md-6">
                      <label class="cyber-label">Email de liaison</label>
                      <input type="email" class="cyber-input" value="contact@evalua.tech">
                    </div>
                  </div>
                </div>

                <!-- SECTION : SÉCURITÉ -->
                <div v-if="activeTab === 'security'" class="settings-section">
                  <h5 class="label-heading mb-4 text-dark">Sécurité & Chiffrement</h5>
                  <div class="mb-4">
                    <label class="cyber-label">Mot de passe actuel</label>
                    <input type="password" class="cyber-input" placeholder="••••••••">
                  </div>
                  <div class="row g-4 mb-4">
                    <div class="col-md-6">
                      <label class="cyber-label">Nouveau mot de passe</label>
                      <input type="password" class="cyber-input" placeholder="••••••••">
                    </div>
                    <div class="col-md-6">
                      <label class="cyber-label">Confirmer l'empreinte</label>
                      <input type="password" class="cyber-input" placeholder="••••••••">
                    </div>
                  </div>
                  <div class="security-vessel p-4 rounded-4 d-flex justify-content-between align-items-center">
                    <div>
                      <h6 class="fw-bold m-0 text-dark">Authentification à deux facteurs (2FA)</h6>
                      <p class="text-slate-500 small m-0">Ajoutez une couche de sécurité biométrique.</p>
                    </div>
                    <div class="form-check form-switch custom-switch-amber">
                      <input class="form-check-input" type="checkbox">
                    </div>
                  </div>
                </div>

                <!-- SECTION : BRANDING (ADMIN) -->
                <div v-if="activeTab === 'branding' && role === 'AdminEntreprise'" class="settings-section">
                  <h5 class="label-heading mb-4 text-dark">Identité Visuelle Entreprise</h5>
                  <div class="mb-4">
                    <label class="cyber-label">Raison sociale</label>
                    <input type="text" class="cyber-input" value="StartupX Labs">
                  </div>
                  <div class="row align-items-center mb-5">
                    <div class="col-md-3">
                      <div class="logo-preview-neural">LOGO</div>
                    </div>
                    <div class="col-md-9">
                      <label class="cyber-label mb-2">Logo de l'organisation</label>
                      <div class="d-flex gap-2">
                        <button class="btn-dark-tech-sm">MODIFIER</button>
                        <button class="btn-link text-danger small text-decoration-none fw-bold">SUPPRIMER</button>
                      </div>
                    </div>
                  </div>
                  <div class="mb-4">
                    <label class="cyber-label">Couleur Signature (Hex)</label>
                    <div class="d-flex gap-3 align-items-center">
                      <input type="color" class="color-picker-neural" v-model="brandColor">
                      <code class="text-indigo fw-800">{{ brandColor }}</code>
                    </div>
                  </div>
                </div>

                <!-- FOOTER ACTIONS -->
                <div class="mt-5 pt-4 border-top-light d-flex justify-content-between align-items-center">
                  <button class="btn-link-tech">RÉINITIALISER LE TERMINAL</button>
                  <button @click="saveChanges" class="btn-primary-gradient px-5 py-3">
                    SAUVEGARDER LES CHANGEMENTS <i class="fa-solid fa-cloud-arrow-up ms-2"></i>
                  </button>
                </div>

              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

const role = ref(localStorage.getItem('role') || 'AdminEntreprise');
const userName = ref("Oumayma");
const activeTab = ref('profile');
const brandColor = ref("#6366f1");

const roleDisplay = computed(() => {
  const map = { 'SuperAdmin': 'Master', 'AdminEntreprise': 'Organisation', 'Formateur': 'Evaluateur', 'Candidat': 'Candidat' };
  return map[role.value];
});

const allTabs = [
  { id: 'profile', label: 'Profil', icon: 'fa-solid fa-user-gear', roles: ['SuperAdmin', 'AdminEntreprise', 'Formateur', 'Candidat'] },
  { id: 'security', label: 'Sécurité', icon: 'fa-solid fa-shield-halved', roles: ['SuperAdmin', 'AdminEntreprise', 'Formateur', 'Candidat'] },
  { id: 'branding', label: 'Branding', icon: 'fa-solid fa-palette', roles: ['AdminEntreprise'] },
  { id: 'system', label: 'Moteur IA', icon: 'fa-solid fa-brain', roles: ['SuperAdmin'] },
  { id: 'grading', label: 'Correction', icon: 'fa-solid fa-pen-nib', roles: ['Formateur'] },
  { id: 'billing', label: 'Abonnement', icon: 'fa-solid fa-credit-card', roles: ['AdminEntreprise'] },
];

const filteredTabs = computed(() => allTabs.filter(tab => tab.roles.includes(role.value)));

const saveChanges = () => {
  alert("Paramètres synchronisés avec le Neural Core.");
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;600;700;800&family=JetBrains+Mono:wght@500;800&display=swap');

.admin-dashboard-container {
  font-family: 'Plus Jakarta Sans', sans-serif;
  min-height: 100vh;
  background-color: #f8fafc;
  position: relative;
  overflow-x: hidden;
}

/* --- ARRIÈRE-PLAN --- */
.background-overlay { position: absolute; inset: 0; background: radial-gradient(circle at 30% 30%, #ffffff 0%, #f1f5f9 100%); z-index: 0; }
.tech-grid-subtle { position: absolute; inset: 0; background-image: linear-gradient(rgba(148, 163, 184, 0.08) 1px, transparent 1px), linear-gradient(90deg, rgba(148, 163, 184, 0.08) 1px, transparent 1px); background-size: 45px 45px; z-index: 1; }
.glow-orb { position: absolute; border-radius: 50%; filter: blur(120px); z-index: 1; opacity: 0.15; }
.orb-amber { width: 400px; height: 400px; background: #fbbf24; top: -10%; right: -5%; }
.orb-indigo { width: 500px; height: 500px; background: #4f46e5; bottom: -10%; left: -5%; }
.z-index-10 { z-index: 10; }

/* --- TYPOGRAPHY --- */
.display-title { font-weight: 800; color: #0f172a; font-size: 42px; margin: 0; letter-spacing: -2px; }
.display-title span { color: #eab308; }
.brand-subtitle { color: #94a3b8; font-size: 11px; font-weight: 700; letter-spacing: 2px; }
.label-heading { font-size: 13px; font-weight: 800; letter-spacing: 0.5px; text-transform: uppercase; }

/* --- SURFACES --- */
.glass-surface {
  background: rgba(255, 255, 255, 0.75);
  backdrop-filter: blur(15px);
  border: 1px solid rgba(226, 232, 240, 0.8);
  border-radius: 30px;
  box-shadow: 0 15px 35px -10px rgba(0,0,0,0.05);
}
.border-amber-soft { border-top: 4px solid #eab308; }

/* --- NAVIGATION ONGLETS --- */
.settings-nav-matrix { display: flex; flex-direction: column; gap: 10px; }
.nav-matrix-btn {
  display: flex; align-items: center; gap: 15px; padding: 12px 18px;
  background: transparent; border: 1px solid transparent; border-radius: 16px;
  color: #64748b; font-weight: 700; font-size: 11px; transition: 0.3s; text-align: left;
}
.icon-shell {
  width: 36px; height: 36px; background: #f1f5f9; border-radius: 10px;
  display: flex; align-items: center; justify-content: center; font-size: 14px;
}
.nav-matrix-btn:hover { background: #fff; color: #0f172a; transform: translateX(5px); border-color: #f1f5f9; }
.nav-matrix-btn.active {
  background: #0f172a; color: #fff; border-color: #0f172a;
  box-shadow: 0 10px 20px -5px rgba(15, 23, 42, 0.2);
}
.nav-matrix-btn.active .icon-shell { background: rgba(255,255,255,0.1); color: #eab308; }

/* --- FORM ELEMENTS --- */
.cyber-label { font-size: 10px; font-weight: 800; color: #94a3b8; text-transform: uppercase; letter-spacing: 1px; margin-bottom: 8px; display: block; }
.cyber-input {
  width: 100%; padding: 14px 20px; border-radius: 14px;
  border: 1px solid #e2e8f0; background: #f8fafc; outline: none; transition: 0.3s;
  font-weight: 600; color: #1e293b;
}
.cyber-input:focus { border-color: #eab308; background: white; box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.08); }

/* --- AVATAR & BRANDING --- */
.avatar-vessel { position: relative; width: 100px; height: 100px; }
.avatar-vessel img { width: 100%; height: 100%; border-radius: 30px; object-fit: cover; border: 4px solid #fff; box-shadow: 0 10px 25px rgba(0,0,0,0.05); }
.btn-edit-neural {
  position: absolute; bottom: -5px; right: -5px; width: 34px; height: 34px;
  background: #0f172a; color: #eab308; border-radius: 12px; border: 2px solid #fff;
  display: flex; align-items: center; justify-content: center;
}

.logo-preview-neural {
  width: 80px; height: 80px; background: #0f172a; color: #fff; border-radius: 20px;
  display: flex; align-items: center; justify-content: center; font-weight: 800; font-size: 10px;
}

.color-picker-neural { border: none; width: 40px; height: 40px; border-radius: 10px; cursor: pointer; background: none; }

/* --- BUTTONS --- */
.btn-primary-gradient {
  background: linear-gradient(135deg, #eab308 0%, #facc15 100%);
  color: #fff; border: none; border-radius: 16px;
  font-weight: 800; font-size: 13px; box-shadow: 0 10px 20px -5px rgba(234, 179, 8, 0.3);
  transition: 0.3s;
}
.btn-primary-gradient:hover { transform: scale(1.03); box-shadow: 0 15px 30px rgba(234, 179, 8, 0.4); }

.btn-dark-tech-sm {
  background: #0f172a; color: #fff; border: none; padding: 8px 16px;
  border-radius: 10px; font-size: 10px; font-weight: 800; transition: 0.2s;
}

/* --- UTILS --- */
.security-vessel { background: #f8fafc; border: 1px dashed #cbd5e1; }
.custom-switch-amber .form-check-input:checked { background-color: #eab308; border-color: #eab308; }
.badge-tech { display: inline-flex; align-items: center; gap: 8px; background: white; padding: 4px 12px; border-radius: 100px; font-size: 9px; font-weight: 800; border: 1px solid #e2e8f0; color: #64748b; }
.pulse-dot { width: 6px; height: 6px; background: #eab308; border-radius: 50%; animation: blink 1s infinite; }
@keyframes blink { 0%, 100% { opacity: 1; } 50% { opacity: 0.3; } }
.border-top-light { border-top: 1px solid #f1f5f9; }
.btn-link-tech { background: none; border: none; color: #94a3b8; font-weight: 700; font-size: 11px; }
.fw-800 { font-weight: 800; }
</style>