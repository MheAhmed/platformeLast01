<template>
  <div class="d-flex admin-body">
    <!-- IMPORT FONTAWESOME 6 -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css">

    <AppSidebar />
    
    <div class="content flex-grow-1 position-relative">
      <!-- COUCHES DÉCORATIVES -->
      <div class="background-overlay"></div>
      <div class="tech-grid-subtle"></div>
      <div class="glow-orb orb-amber"></div>
      <div class="glow-orb orb-indigo"></div>

      <AppNavbar />

      <main class="p-4 main-viewport animate-fade-in">
        
        <!-- 1. TOP HUD / BREADCRUMBS -->
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-5 gap-3">
          <div class="header-main">
            <nav class="breadcrumb-pro mb-1">DASHBOARD / TALENT_BASE / <span class="active">CANDIDATS</span></nav>
            <h2 class="display-title-v2">Base <span>Candidats</span></h2>
            <p class="text-muted-pro small m-0">Pilotage et suivi analytique des performances des postulants.</p>
          </div>
          <div class="d-flex gap-3">
            <button class="btn-export-excel"><i class="fa-solid fa-file-excel me-2"></i>Export Excel</button>
            <!-- ACTION : OUVRE L'INTERFACE D'INVITATION -->
            <button class="btn-primary-premium" @click="showInviteForm = true">
              <i class="fa-solid fa-user-plus me-2"></i> Inviter un Candidat
            </button>
          </div>
        </div>

        <!-- 2. KPI BENTO DASHBOARD -->
        <div class="row g-3 mb-5">
          <div class="col-md-3" v-for="kpi in kpis" :key="kpi.label">
            <div class="kpi-card-v2 shadow-sm h-100">
              <div class="d-flex justify-content-between align-items-start mb-3">
                <div class="icon-vessel-v2" :style="{ background: kpi.bg, color: kpi.color }">
                  <i :class="kpi.icon"></i>
                </div>
                <div class="mini-sparkline"><i class="fa-solid fa-arrow-trend-up"></i></div>
              </div>
              <div class="h2 fw-800 text-navy m-0">{{ kpi.val }}</div>
              <div class="tiny-label uppercase ls-1">{{ kpi.label }}</div>
            </div>
          </div>
        </div>

        <!-- 3. SEARCH & FILTERS HUB -->
        <div class="toolbar-pro p-2 mb-4 shadow-sm">
          <div class="search-pro-wrapper flex-grow-1">
            <i class="fa-solid fa-magnifying-glass ms-3"></i>
            <input type="text" placeholder="Rechercher par nom, email ou groupe de recrutement..." class="input-pro-search">
          </div>
          <div class="divider-v"></div>
          <div class="filter-controls-group px-3 d-flex align-items-center">
             <span class="tiny fw-800 text-muted me-2">STATUT :</span>
             <select class="select-pro-mini">
               <option>Tous</option>
               <option>Terminé</option>
               <option>En cours</option>
             </select>
          </div>
        </div>

        <!-- 4. DATA TABLE PROFESSIONNELLE -->
        <div class="glass-surface-table border-0 shadow-pro overflow-hidden mb-5">
          <table class="table align-middle m-0">
            <thead>
              <tr class="bg-light-soft tiny uppercase fw-800 text-muted border-bottom">
                <th class="ps-4 py-3">Talent</th>
                <th>Organisation / Groupe</th>
                <th style="width: 200px">Performance Score</th>
                <th>Moteur IA Status</th>
                <th class="text-end pe-4">Profil</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="c in candidates" :key="c.id" class="candidate-row">
                <td class="ps-4">
                  <div class="d-flex align-items-center gap-3">
                    <div class="avatar-v2 shadow-sm">
                      {{ c.name.charAt(0) }}
                      <span :class="['presence-indicator', c.status === 'En cours' ? 'online' : 'offline']"></span>
                    </div>
                    <div>
                      <div class="fw-800 text-navy m-0">{{ c.name }}</div>
                      <div class="tiny text-muted fw-600 ls-1">{{ c.email }}</div>
                    </div>
                  </div>
                </td>
                <td>
                  <span class="group-pills shadow-sm">
                    <i class="fa-solid fa-folder-tree me-2 opacity-50"></i>{{ c.group }}
                  </span>
                </td>
                <td>
                  <div class="d-flex align-items-center gap-3">
                    <div class="progress-premium">
                      <div :class="['fill', getScoreClass(c.score)]" :style="{ width: c.score + '%' }"></div>
                    </div>
                    <span :class="['fw-800 fs-6', getScoreTextClass(c.score)]">{{ c.score }}%</span>
                  </div>
                </td>
                <td>
                  <span :class="['status-badge-v3', c.status === 'Terminé' ? 'success' : 'warning']">
                    <span class="dot-pulse"></span> {{ c.status.toUpperCase() }}
                  </span>
                </td>
                <td class="text-end pe-4">
                  <div class="d-flex justify-content-end gap-2">
                     <button class="btn-action-view" @click="$router.push('/results')">
                       <i class="fa-solid fa-chart-user"></i>
                     </button>
                     <button class="btn-action-more"><i class="fa-solid fa-ellipsis-v"></i></button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
          <div class="p-3 border-top-light bg-light-soft text-center">
            <span class="tiny text-muted fw-800 uppercase ls-2">Pilotage dynamique - 124 profiles total</span>
          </div>
        </div>

        <!-- 5. INTERFACE D'INVITATION (MODALE OVERLAY) -->
        <Transition name="fade-blur">
          <div v-if="showInviteForm" class="invite-overlay" @click.self="showInviteForm = false">
            <div class="invite-modal-card animate-slide-up">
              <div class="modal-header-premium">
                <div>
                  <h3 class="m-0 fw-800">Inviter un <span>Talent</span></h3>
                  <p class="tiny text-muted uppercase ls-1 mb-0">Nouveau accès candidat</p>
                </div>
                <button class="btn-close-custom" @click="showInviteForm = false">
                  <i class="fa-solid fa-xmark"></i>
                </button>
              </div>

              <div class="modal-body-premium">
                <div class="row g-3">
                  <div class="col-12">
                    <label class="label-pro">Nom Complet</label>
                    <div class="input-wrap-pro">
                      <i class="fa-solid fa-user"></i>
                      <input type="text" placeholder="Ex: Jean Dupont">
                    </div>
                  </div>
                  <div class="col-12">
                    <label class="label-pro">Adresse Email</label>
                    <div class="input-wrap-pro">
                      <i class="fa-solid fa-envelope"></i>
                      <input type="email" placeholder="candidat@email.com">
                    </div>
                  </div>
                  <div class="col-12">
                    <label class="label-pro">Groupe / Campagne de recrutement</label>
                    <select class="select-pro-v2">
                      <option>Sélectionner un groupe</option>
                      <option>Développeur Senior</option>
                      <option>Stage PFE 2024</option>
                      <option>Fullstack JS</option>
                    </select>
                  </div>
                </div>

                <div class="info-box-premium mt-4">
                  <i class="fa-solid fa-circle-info"></i>
                  <p class="m-0">Un email d'invitation contenant les accès sera envoyé automatiquement au candidat.</p>
                </div>
              </div>

              <div class="modal-footer-premium">
                <button class="btn-cancel" @click="showInviteForm = false">Annuler</button>
                <button class="btn-confirm-premium" @click="showInviteForm = false">
                  <i class="fa-solid fa-paper-plane me-2"></i> Envoyer l'invitation
                </button>
              </div>
            </div>
          </div>
        </Transition>

      </main>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'; // Ajout de ref
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

// État pour afficher/masquer le formulaire
const showInviteForm = ref(false);

const kpis = [
  { label: 'Candidats Total', val: '1,248', icon: 'fa-solid fa-users', bg: 'rgba(59, 130, 246, 0.1)', color: '#3b82f6' },
  { label: 'Analyses Complètes', val: '890', icon: 'fa-solid fa-microchip', bg: 'rgba(16, 185, 129, 0.1)', color: '#10b981' },
  { label: 'Progression Glo.', val: '72%', icon: 'fa-solid fa-chart-line', bg: 'rgba(234, 179, 8, 0.1)', color: '#f59e0b' },
  { label: 'Alertes / Alertes', val: '04', icon: 'fa-solid fa-shield-virus', bg: 'rgba(239, 68, 68, 0.1)', color: '#ef4444' },
];

const candidates = [
  { id: 1, name: 'Sami Ben Ali', email: 'sami@mail.com', group: 'Dev Senior', score: 88, status: 'Terminé' },
  { id: 2, name: 'Lina Mansour', email: 'lina@test.tn', group: 'Stage PFE', score: 45, status: 'En cours' },
  { id: 3, name: 'Ahmed Rezgui', email: 'ahmed@dev.tn', group: 'Fullstack JS', score: 92, status: 'Terminé' },
];

const getScoreClass = (s) => s >= 80 ? 'bg-success' : s >= 60 ? 'bg-amber' : 'bg-danger';
const getScoreTextClass = (s) => s >= 80 ? 'text-success' : s >= 60 ? 'text-warning' : 'text-danger';
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap');

/* --- LAYOUT CORE --- */
.admin-body { 
  background-color: #f8fafc; font-family: 'Plus Jakarta Sans', sans-serif; 
  min-height: 100vh; color: #0f172a; overflow: hidden;
}
.main-viewport { position: relative; z-index: 10; }

/* DECORATIONS */
.background-overlay { position: absolute; inset: 0; background: radial-gradient(circle at center, transparent 0%, #f1f5f9 100%); z-index: 0; }
.tech-grid-subtle { position: absolute; inset: 0; background-image: radial-gradient(#e2e8f0 1.2px, transparent 1.2px); background-size: 40px 40px; opacity: 0.6; z-index: 1; }
.glow-orb { position: absolute; border-radius: 50%; filter: blur(120px); opacity: 0.1; z-index: 1; }
.orb-amber { width: 500px; height: 500px; background: #fbbf24; top: -5%; left: -5%; }
.orb-indigo { width: 600px; height: 600px; background: #4f46e5; bottom: -5%; right: -5%; }

/* --- HUD & HEADER --- */
.breadcrumb-pro { font-size: 10px; font-weight: 800; color: #94a3b8; letter-spacing: 2px; }
.breadcrumb-pro .active { color: #0f172a; }
.display-title-v2 { font-weight: 800; font-size: 32px; letter-spacing: -1.5px; margin: 0; color: #0f172a; }
.display-title-v2 span { color: #eab308; }

/* --- KPI DASHBOARD --- */
.kpi-card-v2 { background: #fff; border-radius: 20px; padding: 25px; border: 1px solid #f1f5f9; transition: transform 0.3s; }
.kpi-card-v2:hover { transform: translateY(-5px); border-color: #eab308; }
.icon-vessel-v2 { width: 44px; height: 44px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 1.1rem; }

/* --- TOOLBAR PRO --- */
.toolbar-pro { background: rgba(255,255,255,0.85); backdrop-filter: blur(12px); border-radius: 100px; border: 1px solid #e2e8f0; display: flex; align-items: center; }
.input-pro-search { border: none; background: transparent; padding: 12px; font-size: 14px; outline: none; width: 100%; font-weight: 600; color: #1e293b; }
.search-pro-wrapper { display: flex; align-items: center; color: #94a3b8; }
.select-pro-mini { border: none; background: transparent; font-weight: 800; color: #0f172a; font-size: 12px; cursor: pointer; padding-right: 15px; }

/* --- TABLE GLASS & AVATAR --- */
.glass-surface-table { background: rgba(255, 255, 255, 0.7); backdrop-filter: blur(12px); border: 1px solid rgba(226, 232, 240, 0.8); border-radius: 24px; }
.candidate-row { transition: 0.3s; }
.candidate-row:hover { background: #fcfcfd !important; }

.avatar-v2 { 
  width: 44px; height: 44px; background: #0f172a; color: #fff; 
  border-radius: 12px; display: flex; align-items: center; justify-content: center; 
  font-weight: 800; position: relative; font-size: 16px; border: 3px solid white;
}
.presence-indicator {
  position: absolute; bottom: -3px; right: -3px; width: 12px; height: 12px; 
  border: 3px solid white; border-radius: 50%;
}
.presence-indicator.online { background: #10b981; }
.presence-indicator.offline { background: #94a3b8; }

/* --- SCORE & GROUP PILLS --- */
.progress-premium { flex-grow: 1; height: 8px; background: #f1f5f9; border-radius: 10px; overflow: hidden; position: relative; }
.progress-premium .fill { height: 100%; border-radius: 10px; transition: 1s ease-out; }
.group-pills { 
  background: #fff; padding: 8px 16px; border-radius: 12px; border: 1px solid #f1f5f9;
  font-size: 11px; font-weight: 800; color: #64748b; text-transform: uppercase;
}

.status-badge-v3 { 
  display: inline-flex; align-items: center; gap: 8px; padding: 5px 14px; 
  border-radius: 100px; font-size: 10px; font-weight: 800; letter-spacing: 0.5px;
}
.status-badge-v3.success { background: #dcfce7; color: #166534; border: 1px solid #bbf7d0; }
.status-badge-v3.warning { background: #eff6ff; color: #1e40af; border: 1px solid #dbeafe; }

/* --- BUTTONS --- */
.btn-primary-premium {
  background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%); color: #fff; border: none; 
  padding: 12px 24px; border-radius: 16px; font-weight: 800; font-size: 13px; transition: 0.3s;
}
.btn-primary-premium:hover { transform: translateY(-2px); box-shadow: 0 10px 25px rgba(15, 23, 42, 0.1); }

.btn-export-excel { background: #fff; border: 1.5px solid #e2e8f0; color: #475569; padding: 12px 20px; border-radius: 14px; font-weight: 700; font-size: 11px; }

/* --- MODALE INVITATION STYLES --- */
.invite-overlay {
  position: fixed; inset: 0; background: rgba(15, 23, 42, 0.6);
  backdrop-filter: blur(8px); z-index: 2000;
  display: flex; align-items: center; justify-content: center; padding: 20px;
}
.invite-modal-card {
  background: #ffffff; width: 100%; max-width: 500px;
  border-radius: 30px; border: 1px solid rgba(255,255,255,0.2);
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5);
  overflow: hidden;
}
.modal-header-premium {
  padding: 30px; background: #f8fafc; border-bottom: 1px solid #f1f5f9;
  display: flex; justify-content: space-between; align-items: center;
}
.modal-header-premium h3 span { color: #eab308; }
.btn-close-custom {
  background: #fff; border: 1px solid #e2e8f0; width: 36px; height: 36px;
  border-radius: 10px; color: #64748b; transition: 0.2s;
}
.btn-close-custom:hover { background: #ef4444; color: #fff; border-color: #ef4444; }

.modal-body-premium { padding: 30px; }
.label-pro { font-size: 11px; font-weight: 800; color: #64748b; text-transform: uppercase; margin-bottom: 8px; display: block; }
.input-wrap-pro {
  background: #f1f5f9; border-radius: 14px; padding: 0 15px;
  display: flex; align-items: center; gap: 12px; border: 1px solid transparent;
  transition: 0.3s;
}
.input-wrap-pro:focus-within { border-color: #eab308; background: #fff; box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.1); }
.input-wrap-pro i { color: #94a3b8; font-size: 14px; }
.input-wrap-pro input {
  border: none; background: transparent; padding: 12px 0; width: 100%;
  font-size: 14px; font-weight: 600; outline: none;
}
.select-pro-v2 {
  width: 100%; background: #f1f5f9; border: none; padding: 12px 15px;
  border-radius: 14px; font-weight: 600; font-size: 14px; outline: none;
}

.info-box-premium {
  background: #eff6ff; border-radius: 14px; padding: 15px;
  display: flex; gap: 12px; border: 1px solid #dbeafe;
}
.info-box-premium i { color: #3b82f6; margin-top: 3px; }
.info-box-premium p { font-size: 12px; font-weight: 600; color: #1e40af; line-height: 1.5; }

.modal-footer-premium {
  padding: 20px 30px; background: #f8fafc; border-top: 1px solid #f1f5f9;
  display: flex; justify-content: flex-end; gap: 12px;
}
.btn-cancel {
  background: transparent; border: none; font-weight: 700; color: #94a3b8;
  padding: 10px 20px; border-radius: 12px; transition: 0.2s;
}
.btn-cancel:hover { color: #0f172a; background: #e2e8f0; }
.btn-confirm-premium {
  background: #0f172a; color: #fff; border: none; padding: 12px 25px;
  border-radius: 14px; font-weight: 800; font-size: 13px; transition: 0.3s;
}
.btn-confirm-premium:hover { background: #eab308; transform: translateY(-2px); }

/* ANIMATIONS */
.fade-blur-enter-active, .fade-blur-leave-active { transition: all 0.4s; }
.fade-blur-enter-from, .fade-blur-leave-to { opacity: 0; backdrop-filter: blur(0px); }

.animate-slide-up { animation: slideUp 0.4s cubic-bezier(0.16, 1, 0.3, 1); }
@keyframes slideUp { from { transform: translateY(30px); opacity: 0; } to { transform: translateY(0); opacity: 1; } }

/* --- UTILS RESTANTS --- */
.btn-action-view { width: 34px; height: 34px; border: none; background: #0f172a; color: white; border-radius: 10px; font-size: 13px; transition: 0.2s; }
.btn-action-view:hover { background: #eab308; }
.btn-action-more { background: transparent; border: none; color: #cbd5e1; }
.bg-success { background-color: #10b981; }
.bg-amber { background-color: #facc15; }
.bg-danger { background-color: #ef4444; }
.fw-800 { font-weight: 800; }
.ls-1 { letter-spacing: 1px; }
.tiny { font-size: 10px; }
.uppercase { text-transform: uppercase; }
.divider-v { width: 1px; height: 30px; background: #e2e8f0; margin: 0 5px; }

@keyframes statusPulse { 0% { opacity: 1; transform: scale(1); } 50% { opacity: 0.3; transform: scale(1.1); } 100% { opacity: 1; transform: scale(1); } }
.online { animation: statusPulse 2s infinite; }
.animate-fade-in { animation: fadeIn 0.6s ease-out; }
@keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
</style>