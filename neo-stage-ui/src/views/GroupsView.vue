<template>
  <div class="d-flex admin-body">
    <!-- 1. SIDEBAR -->
    <AppSidebar />
    
    <div class="content flex-grow-1 position-relative">
      <!-- COUCHES DÉCORATIVES -->
      <div class="background-overlay"></div>
      <div class="tech-grid-subtle"></div>
      <div class="glow-orb orb-amber"></div>
      <div class="glow-orb orb-indigo"></div>

      <!-- 2. NAVBAR -->
      <AppNavbar />

      <main class="p-4 p-lg-5 main-viewport animate-fade-in">
        
        <!-- 3. TOP HEADER -->
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-5 gap-3 position-relative">
          <div class="header-main">
            <nav class="breadcrumb-pro mb-2">NETWORK / ADMINISTRATION / <span class="active">INVITER</span></nav>
            <h2 class="display-title-v2 m-0 text-navy">Inviter des <span>Candidats</span></h2>
            <p class="text-muted-pro small mt-1 fw-500">Gérez vos accès et importez vos talents dans l'écosystème EvaluaTech.</p>
          </div>
          <div class="d-flex gap-3 align-items-center">
             <button @click="clearEmails" class="btn-clear-all"><i class="fa-solid fa-eraser me-2"></i>Tout Effacer</button>
          </div>
        </div>

        <!-- 4. KPI BENTO GRID -->
        <div class="row g-4 mb-5">
          <div class="col-md-4" v-for="stat in inviteStats" :key="stat.l">
            <div class="premium-stat-card shadow-sm h-100 p-4">
              <div class="d-flex align-items-center gap-3">
                <div class="icon-vessel-pro" :style="{ color: stat.c, background: stat.c + '12' }">
                  <i :class="stat.i"></i>
                </div>
                <div>
                  <h2 class="fw-900 text-navy mb-0 ls-tight">{{ stat.v }}</h2>
                  <span class="tiny text-muted fw-800 uppercase ls-1">{{ stat.l }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 5. SECTION ASSIGNATION À UN GROUPE (INTERFACE DYNAMIQUE) -->
        <div class="premium-glass-panel p-4 mb-4 border-0 shadow-sm position-relative overflow-hidden">
           <div class="card-accent-line"></div>
           
           <!-- ÉTAT NORMAL : SÉLECTION -->
           <div v-if="!showInlineCreateGroup" class="fade-content">
             <div class="d-flex justify-content-between align-items-center mb-3">
               <h6 class="fw-900 text-navy m-0 tiny uppercase ls-2">Assigner à un Groupe Organisationnel</h6>
             </div>
             <div class="d-flex flex-column flex-md-row gap-3 align-items-stretch align-items-md-center">
               <div class="group-select-container flex-grow-1 position-relative">
                 <i class="fa-solid fa-layer-group search-icon-left text-muted opacity-50"></i>
                 <select v-model="selectedGroup" class="cyber-select-pro ps-5">
                   <option value="">— Sélectionner une destination (optionnel) —</option>
                   <option v-for="g in groups" :key="g" :value="g">{{ g }}</option>
                 </select>
               </div>
               <div class="text-center tiny fw-800 text-muted mx-2 d-none d-md-block">OU</div>
               <button @click="showInlineCreateGroup = true" class="btn-outline-amber">
                 <i class="fa-solid fa-plus-circle me-2"></i>NOUVEAU GROUPE
               </button>
             </div>
           </div>

           <!-- ÉTAT CRÉATION : FORMULAIRE -->
           <div v-else class="animate__animated animate__fadeIn">
             <div class="d-flex align-items-center gap-2 mb-4">
               <div class="mini-icon-circle bg-amber-soft text-amber"><i class="fa-solid fa-folder-plus"></i></div>
               <h6 class="fw-900 text-navy m-0 small uppercase ls-1">Configuration Nouveau Groupe</h6>
             </div>
             
             <div class="row g-4">
               <div class="col-md-5">
                 <label class="tiny fw-800 text-muted uppercase mb-2 ls-1">Nom du groupe cible *</label>
                 <input type="text" v-model="newGroupName" class="cyber-input-premium" placeholder="ex: Département Cyber">
               </div>
               <div class="col-md-7">
                 <label class="tiny fw-800 text-muted uppercase mb-2 ls-1">Description (Architecture)</label>
                 <div class="d-flex gap-2">
                    <input type="text" v-model="newGroupDesc" class="cyber-input-premium flex-grow-1" placeholder="Objectif du groupe...">
                    <button @click="showInlineCreateGroup = false" class="btn-cancel-pro">Annuler</button>
                    <button @click="handleCreateGroup" class="btn-confirm-amber px-4 shadow-sm">
                      DÉPLOYER
                    </button>
                 </div>
               </div>
             </div>
           </div>
        </div>

        <!-- 6. INTERFACE D'INVITATION (TABS) -->
        <div class="premium-glass-panel p-0 border-0 overflow-hidden shadow-pro">
          <div class="tabs-header-premium d-flex px-4">
             <button v-for="t in ['E-mail Unique', 'E-mails Multiples', 'Importer CSV']" 
                     :key="t" 
                     :class="['tab-pro-premium', { active: activeTab === t }]"
                     @click="activeTab = t">
               <i :class="getTabIcon(t)" class="me-2"></i>
               {{ t }}
             </button>
          </div>

          <div class="p-4 p-lg-5 position-relative">
            <Transition name="fade-slide" mode="out-in">
              <!-- Vue E-mail Unique -->
              <div v-if="activeTab === 'E-mail Unique'" key="unique" class="p-lg-4">
                <label class="tiny fw-900 text-muted uppercase ls-2 mb-3 d-block">Identifiant E-mail du Destinataire</label>
                <div class="d-flex flex-column flex-md-row gap-3">
                   <div class="input-icon-vessel flex-grow-1">
                     <i class="fa-solid fa-at icon-at text-muted"></i>
                     <input type="email" v-model="currentEmail" @keyup.enter="addEmail" placeholder="candidat@reseau-tech.com" class="cyber-input-premium ps-5">
                   </div>
                   <button @click="addEmail" class="btn-add-action px-5 shadow-glow">
                     AJOUTER AU RÉPERTOIRE <i class="fa-solid fa-chevron-right ms-2 small"></i>
                   </button>
                </div>
                <div class="info-alert mt-4 d-flex align-items-center gap-3">
                   <i class="fa-solid fa-circle-info text-indigo"></i>
                   <span class="tiny fw-700 text-muted-pro uppercase">Action : Appuyez sur ENTRÉE pour valider l'entrée e-mail</span>
                </div>
              </div>

              <!-- Loader Tab Simulation -->
              <div v-else class="text-center py-5 animate-pulse-slow">
                <div class="mb-3 text-amber"><i class="fa-solid fa-shield-halved fa-3x opacity-25"></i></div>
                <p class="small fw-800 text-muted ls-1 uppercase">Synchronisation du module {{ activeTab }}...</p>
              </div>
            </Transition>
          </div>
        </div>
      </main>
    </div>
  </div>
</template>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800;900&display=swap');

/* --- LAYOUT CONFIG --- */
.admin-body { min-height: 100vh; background-color: #ffffff; font-family: 'Plus Jakarta Sans', sans-serif; }
.content { z-index: 2; }

/* DECORATIONS TIGHT WHITE THEME */
.tech-grid-subtle { position: absolute; inset: 0; background-image: radial-gradient(#f1f5f9 2px, transparent 0); background-size: 40px 40px; opacity: 1; z-index: 0; }
.background-overlay { position: absolute; inset: 0; background: radial-gradient(circle at 30% 30%, rgba(255,255,255,0.8) 0%, #ffffff 100%); z-index: 0; }
.glow-orb { position: absolute; border-radius: 50%; filter: blur(140px); opacity: 0.15; z-index: 0; }
.orb-amber { width: 500px; height: 500px; background: #eab308; top: -10%; left: -10%; }
.orb-indigo { width: 600px; height: 600px; background: #6366f1; bottom: -10%; right: -10%; }

/* --- HEADER --- */
.breadcrumb-pro { font-size: 10px; font-weight: 900; color: #94a3b8; letter-spacing: 2px; }
.breadcrumb-pro .active { color: #6366f1; }
.display-title-v2 { font-weight: 900; font-size: 38px; letter-spacing: -2px; color: #0f172a; }
.display-title-v2 span { color: #eab308; }

/* --- CARDS & PANELS --- */
.premium-stat-card { 
  background: white; border-radius: 20px; border: 1px solid #f1f5f9;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}
.premium-glass-panel { 
  background: rgba(255, 255, 255, 0.7); backdrop-filter: blur(15px);
  border: 1px solid #f1f5f9 !important; border-radius: 28px;
}
.icon-vessel-pro { width: 50px; height: 50px; border-radius: 14px; display: flex; align-items: center; justify-content: center; font-size: 1.2rem; }

/* --- FORMS & INPUTS (STYLE IMAGE 16) --- */
.cyber-select-pro, .cyber-input-premium {
  width: 100%; border-radius: 14px; border: 1.5px solid #f1f5f9; background: #fff;
  padding: 14px 20px; font-size: 14px; font-weight: 700; color: #1e293b;
  outline: none; transition: 0.3s all ease;
}
.cyber-select-pro:focus, .cyber-input-premium:focus {
  border-color: #eab308 !important;
  background: #fff;
  box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.1);
}

.input-icon-vessel { position: relative; }
.icon-at { position: absolute; left: 20px; top: 50%; transform: translateY(-50%); font-size: 16px; }

/* --- BUTTONS PREMIUM --- */
.btn-confirm-amber, .btn-add-action {
  background: linear-gradient(135deg, #eab308 0%, #f59e0b 100%);
  color: white; border: none; padding: 14px 28px; border-radius: 14px;
  font-weight: 900; font-size: 13px; letter-spacing: 0.5px; transition: 0.3s;
}
.btn-confirm-amber:hover, .btn-add-action:hover {
  transform: translateY(-2px);
  box-shadow: 0 10px 25px rgba(234, 179, 8, 0.25);
}

.btn-outline-amber {
  background: white; border: 2px solid #fef3c7; color: #d97706;
  padding: 12px 22px; border-radius: 14px; font-weight: 800; font-size: 12px; transition: 0.2s;
}
.btn-outline-amber:hover { border-color: #eab308; background: #fffbeb; }

.btn-cancel-pro { background: transparent; border: none; color: #94a3b8; font-weight: 800; font-size: 12px; }

/* --- TABS --- */
.tabs-header-premium { background: #fcfdfe; border-bottom: 1px solid #f1f5f9; }
.tab-pro-premium {
  border: none; background: transparent; padding: 22px 35px;
  font-size: 12px; font-weight: 900; color: #94a3b8; text-transform: uppercase;
  letter-spacing: 1.5px; transition: 0.3s; position: relative;
}
.tab-pro-premium.active { color: #eab308; }
.tab-pro-premium.active::after {
  content: ""; position: absolute; bottom: 0; left: 20%; width: 60%; height: 4px;
  background: #eab308; border-radius: 10px 10px 0 0;
}

/* --- MISC --- */
.info-alert { background: #eff6ff; padding: 12px 20px; border-radius: 12px; border-left: 4px solid #6366f1; }
.mini-icon-circle { width: 32px; height: 32px; border-radius: 50%; display: flex; align-items: center; justify-content: center; }
.bg-amber-soft { background: #fffbeb; }
.card-accent-line { position: absolute; top: 0; left: 0; width: 4px; height: 100%; background: #6366f1; border-radius: 0 4px 4px 0; }

.btn-clear-all { border: none; background: transparent; color: #ef4444; font-weight: 900; font-size: 11px; text-transform: uppercase; letter-spacing: 1px; }

.shadow-pro { box-shadow: 0 30px 60px -12px rgba(15, 23, 42, 0.08) !important; }
.ls-2 { letter-spacing: 1px; }
.fw-900 { font-weight: 900; }

.animate-pulse-slow { animation: pulse-opacity 3s infinite; }
@keyframes pulse-opacity { 0% { opacity: 0.5; } 50% { opacity: 1; } 100% { opacity: 0.5; } }
</style>

<script setup>
import { ref, reactive } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

// On maintient vos états existants sans modifications de logique
const showInlineCreateGroup = ref(false);
const groups = ref(['Formation linux', 'Dev Fullstack', 'Data Science', 'Infrastructures Cloud']);
const newGroupName = ref('');
const newGroupDesc = ref('');

const activeTab = ref('E-mail Unique');
const selectedGroup = ref('');
const currentEmail = ref('');

const inviteStats = reactive([
  { l: 'Total des E-mails', v: 42, i: 'fa-solid fa-envelope', c: '#eab308' },
  { l: 'E-mails Valides', v: 40, i: 'fa-solid fa-circle-check', c: '#10b981' },
  { l: 'Doublons Bloqués', v: 0, i: 'fa-solid fa-shield-virus', c: '#6366f1' }
]);

const handleCreateGroup = () => {
  if (newGroupName.value) {
    groups.value.push(newGroupName.value);
    selectedGroup.value = newGroupName.value;
    newGroupName.value = '';
    newGroupDesc.value = '';
    showInlineCreateGroup.value = false;
  }
};

const getTabIcon = (t) => {
  if (t === 'E-mail Unique') return 'fa-solid fa-user-plus';
  if (t === 'E-mails Multiples') return 'fa-solid fa-users';
  return 'fa-solid fa-file-csv';
};

const addEmail = () => {
  if(currentEmail.value) {
    inviteStats[0].v++; 
    currentEmail.value = '';
    // Logique d'ajout supplémentaire si nécessaire
  }
};

const clearEmails = () => {
  inviteStats.forEach(s => s.v = 0);
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&family=JetBrains+Mono:wght@400;700&display=swap');

.admin-body { min-height: 100vh; background-color: #f8fafc; font-family: 'Plus Jakarta Sans', sans-serif; overflow: hidden; }
.main-viewport { position: relative; z-index: 10; }

.background-overlay { position: absolute; inset: 0; background: radial-gradient(circle at 30% 30%, #ffffff 0%, #f1f5f9 100%); z-index: 0; }
.tech-grid-subtle { position: absolute; inset: 0; background-image: radial-gradient(#e2e8f0 1px, transparent 1px); background-size: 40px 40px; opacity: 0.5; z-index: 1; }
.glow-orb { position: absolute; border-radius: 50%; filter: blur(120px); opacity: 0.1; z-index: 1; }
.orb-amber { width: 500px; height: 500px; background: #fbbf24; top: -5%; right: -5%; }
.orb-indigo { width: 600px; height: 600px; background: #4f46e5; bottom: -10%; left: -5%; }

.display-title-v2 { font-weight: 800; font-size: 32px; letter-spacing: -1.5px; color: #0f172a; }
.display-title-v2 span { color: #eab308; }

.glass-surface { background: rgba(255, 255, 255, 0.75); backdrop-filter: blur(10px); border: 1px solid rgba(226, 232, 240, 0.8); border-radius: 24px; }
.icon-vessel-pro { width: 55px; height: 55px; border-radius: 18px; display: flex; align-items: center; justify-content: center; font-size: 1.5rem; }

/* INPUTS AVEC FOCUS JAUNE AMBRE (Image 16) */
.cyber-input, .cyber-input-pro { 
  width: 100%; border-radius: 12px; border: 1.5px solid #e2e8f0; background: #fff; padding: 12px 18px; font-size: 14px; outline: none; transition: 0.3s; 
}
.cyber-input-pro:focus, .active-focus:focus { 
  border-color: #facc15 !important; 
  background: #fff; 
  box-shadow: 0 0 0 4px rgba(250, 204, 21, 0.1); 
}

/* BOUTONS */
.btn-amber-premium { background: #facc15; color: #fff; border: none; padding: 12px 24px; border-radius: 12px; font-weight: 800; transition: 0.3s; font-size: 13px; }
.btn-amber-premium:hover { background: #eab308; transform: translateY(-1px); }

.btn-secondary-pro { background: #fff; border: 1px solid #e2e8f0; color: #0f172a; padding: 10px 20px; border-radius: 12px; font-weight: 700; }
.btn-cancel { background: #fff; border: 1px solid #e2e8f0; padding: 10px 20px; border-radius: 10px; color: #64748b; font-weight: 700; font-size: 13px; transition: 0.2s; }
.btn-cancel:hover { background: #f8fafc; }

.tab-pro { border: none; background: transparent; padding: 15px 30px; font-size: 14px; font-weight: 800; color: #64748b; border-bottom: 3px solid transparent; transition: 0.3s; }
.tab-pro.active { color: #facc15; border-color: #facc15; }

.search-icon-left { position: absolute; left: 18px; top: 50%; transform: translateY(-50%); z-index: 5; }
.fw-800 { font-weight: 800; }
.uppercase { text-transform: uppercase; }
.tiny { font-size: 10px; }
.ls-1 { letter-spacing: 0.5px; }

.animate-fade-in { animation: fadeIn 0.4s ease-out; }
</style>