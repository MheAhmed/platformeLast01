<template>
  <div class="d-flex admin-body">
    <!-- Intégration FontAwesome et Google Fonts -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css">
    
    <AppSidebar />
    
    <div class="content flex-grow-1 bg-light-soft">
      <AppNavbar />

      <div class="main-viewport animate-fade-in">
        
        <!-- 1. HEADER STUDIO / BARRE D'ÉTAT -->
        <div class="builder-status-bar px-4 py-3 sticky-top">
          <div class="container-fluid d-flex align-items-center justify-content-between">
            <div class="d-flex align-items-center gap-4">
              <div class="stat-pill-v2">
                <div class="icon-wrap"><i class="fa-solid fa-list-check"></i></div>
                <div>
                  <span class="label">Questions</span>
                  <span class="value">{{ totalQuestions }}</span>
                </div>
              </div>
              <div class="stat-pill-v2">
                <div class="icon-wrap"><i class="fa-solid fa-hourglass-half"></i></div>
                <div>
                  <span class="label">Durée</span>
                  <span class="value">{{ totalDuration }} min</span>
                </div>
              </div>
              <div class="stat-pill-v2 d-none d-lg-flex">
                <div class="icon-wrap indigo"><i class="fa-solid fa-brain"></i></div>
                <div>
                  <span class="label">Score Recommandé</span>
                  <span class="value">75%</span>
                </div>
              </div>
            </div>
            
            <div class="d-flex gap-3">
              <!-- TOGGLE BOUTON STYLE IMAGE -->
              <button @click="isCreatingSession = !isCreatingSession" 
                      :class="['btn-toggle-session', { 'active': isCreatingSession }]">
                <i :class="isCreatingSession ? 'fa-solid fa-arrow-left' : 'fa-solid fa-plus-circle'"></i>
                <span>{{ isCreatingSession ? 'Éditer le Contenu' : 'Planifier Session' }}</span>
              </button>
              
              <button v-if="!isCreatingSession" @click="publishModel" class="btn-publish">
                <i class="fa-solid fa-rocket me-2"></i><span>Publier</span>
              </button>
            </div>
          </div>
        </div>

        <div class="container-fluid px-4 py-4">
          
          <!-- VUE A : STUDIO DE CONCEPTION (BUILDER) -->
          <Transition name="fade-slide" mode="out-in">
            <div v-if="!isCreatingSession" class="row g-4">
              <!-- TOOLBOX -->
              <div class="col-lg-3">
                <div class="studio-sidebar card-pro p-4">
                  <div class="mb-4">
                    <h6 class="fw-800 text-navy mb-1 uppercase tiny ls-1">Composants IA</h6>
                    <p class="text-muted tiny">Glissez-déposez pour enrichir l'évaluation.</p>
                  </div>
                  <div class="toolbox-group" v-for="group in componentGroups" :key="group.name">
                    <label class="group-label">{{ group.name }}</label>
                    <div v-for="comp in group.items" :key="comp.id" @click="addModule(comp)" class="toolbox-item-v2">
                      <div class="item-icon" :style="{ color: comp.color, background: comp.bg }">
                        <i :class="comp.icon"></i>
                      </div>
                      <span class="item-name">{{ comp.name }}</span>
                      <i class="fa-solid fa-plus add-icon"></i>
                    </div>
                  </div>
                </div>
              </div>

              <!-- CANVAS (STRUCTURE) -->
              <div class="col-lg-6">
                <div class="canvas-card shadow-sm">
                  <div class="canvas-header p-3 border-bottom d-flex justify-content-between align-items-center bg-white">
                    <h6 class="m-0 fw-800 text-navy"><i class="fa-solid fa-layer-group me-2 text-amber"></i>SÉQUENCE DU TEST</h6>
                    <span class="badge-tech">{{ examStructure.length }} blocs</span>
                  </div>
                  <div class="canvas-body p-4 custom-scrollbar">
                    <div v-if="examStructure.length === 0" class="empty-state">
                      <div class="empty-circle"><i class="fa-solid fa-wand-magic-sparkles"></i></div>
                      <p>Commencez à construire votre examen technique</p>
                    </div>
                    <div v-for="(module, index) in examStructure" :key="module.tempId" class="module-block">
                      <div class="block-number">{{ index + 1 }}</div>
                      <div class="block-content">
                        <div class="d-flex justify-content-between align-items-center">
                          <h6 class="m-0 fw-bold">{{ module.name }}</h6>
                          <button @click="removeModule(index)" class="btn-del-mini"><i class="fa-solid fa-trash-can"></i></button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <!-- CONFIG SÉCURITÉ -->
              <div class="col-lg-3">
                  <div class="studio-sidebar card-pro p-4">
                      <h6 class="fw-800 text-navy mb-3 uppercase tiny ls-1">Surveillance IA</h6>
                      <div v-for="opt in securityOptions" :key="opt.title" class="security-toggle-card mb-3">
                          <div class="d-flex justify-content-between align-items-center">
                              <div class="d-flex align-items-center gap-2">
                                <i :class="opt.icon" class="text-muted"></i>
                                <span class="small fw-bold">{{ opt.title }}</span>
                              </div>
                              <div class="form-check form-switch"><input class="form-check-input" type="checkbox" v-model="opt.active"></div>
                          </div>
                      </div>
                  </div>
              </div>
            </div>

            <!-- VUE B : FORMULAIRE DE SESSION (STYLE PREMIUM) -->
            <div v-else class="session-wrapper mx-auto" style="max-width: 900px;">
              
              <!-- ÉTAPE 1 : INFOS -->
              <div class="card-pro p-5 mb-4 shadow-sm">
                <div class="d-flex align-items-center gap-3 mb-4">
                  <div class="step-badge">1</div>
                  <h5 class="m-0 fw-800 text-navy">Informations de la Session</h5>
                </div>
                <div class="row g-4">
                  <div class="col-12">
                    <label class="form-label-v2">Titre de la session *</label>
                    <input type="text" class="form-control-v2" placeholder="ex: Recrutement Développeur Senior #402">
                  </div>
                  <div class="col-12">
                    <label class="form-label-v2">Description du contexte</label>
                    <textarea class="form-control-v2" rows="2" placeholder="Décrivez les objectifs de cette évaluation..."></textarea>
                  </div>
                  <div class="col-md-6">
                    <label class="form-label-v2">Catégorie</label>
                    <select class="form-select-v2">
                      <option>Développement Web</option>
                      <option>Intelligence Artificielle</option>
                      <option>Cloud & DevOps</option>
                    </select>
                  </div>
                  <div class="col-md-6">
                    <label class="form-label-v2">Difficulté</label>
                    <select class="form-select-v2">
                      <option>Niveaux Mixtes</option>
                      <option>Junior</option>
                      <option>Expert</option>
                    </select>
                  </div>
                </div>
              </div>

              <!-- ÉTAPE 2 : PARAMÈTRES TECHNIQUES -->
              <div class="card-pro p-5 mb-4 shadow-sm">
                <div class="d-flex align-items-center gap-3 mb-4">
                  <div class="step-badge">2</div>
                  <h5 class="m-0 fw-800 text-navy">Réglages & Délais</h5>
                </div>
                <div class="row g-4">
                  <div class="col-md-4">
                    <label class="form-label-v2">Durée (minutes)</label>
                    <div class="input-with-icon">
                      <i class="fa-solid fa-clock"></i>
                      <input type="number" class="form-control-v2 ps-5" value="60">
                    </div>
                  </div>
                  <div class="col-md-4">
                    <label class="form-label-v2">Score de passage (%)</label>
                    <div class="input-with-icon">
                      <i class="fa-solid fa-percent"></i>
                      <input type="number" class="form-control-v2 ps-5" value="70">
                    </div>
                  </div>
                  <div class="col-md-4">
                    <label class="form-label-v2">Tentatives max</label>
                    <select class="form-select-v2">
                      <option>1 essai unique</option>
                      <option>2 essais</option>
                    </select>
                  </div>
                  <div class="col-md-6">
                     <label class="form-label-v2">Date d'ouverture</label>
                     <input type="datetime-local" class="form-control-v2">
                  </div>
                  <div class="col-md-6">
                     <label class="form-label-v2">Date de fermeture</label>
                     <input type="datetime-local" class="form-control-v2">
                  </div>
                </div>
              </div>

              <!-- ÉTAPE 3 : ASSIGNATION -->
              <div class="card-pro p-5 mb-5 shadow-sm">
                <div class="d-flex align-items-center gap-3 mb-4">
                  <div class="step-badge">3</div>
                  <h5 class="m-0 fw-800 text-navy">Assignation des Candidats</h5>
                </div>
                <div class="row g-3">
                  <div class="col-md-4" v-for="type in assignmentTypes" :key="type.id">
                    <div :class="['assign-card-v2', { 'active': selectedAssign === type.id }]" 
                         @click="selectedAssign = type.id">
                      <div class="check-mark"><i class="fa-solid fa-circle-check"></i></div>
                      <div class="icon-box" :style="{ background: type.bg }"><i :class="type.icon"></i></div>
                      <h6 class="fw-bold mb-1">{{ type.title }}</h6>
                      <p class="tiny text-muted m-0">{{ type.desc }}</p>
                    </div>
                  </div>
                </div>
              </div>

              <div class="d-flex justify-content-between align-items-center mb-5">
                <button @click="isCreatingSession = false" class="btn-text-only"><i class="fa-solid fa-arrow-left me-2"></i>Retour</button>
                <button class="btn-launch-session">LANCER LA SESSION <i class="fa-solid fa-paper-plane ms-2"></i></button>
              </div>

            </div>
          </Transition>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

// --- ÉTATS ---
const isCreatingSession = ref(false);
const selectedAssign = ref('link');
const examStructure = ref([]);

const componentGroups = [
  {
    name: 'Standard IA',
    items: [
      { id: 1, name: 'Questions QCM', icon: 'fa-solid fa-list-ul', bg: '#eff6ff', color: '#3b82f6' },
      { id: 2, name: 'Challenge Code', icon: 'fa-solid fa-code', bg: '#f0fdf4', color: '#10b981' }
    ]
  },
  {
    name: 'Soft Skills',
    items: [
      { id: 3, name: 'Psychométrie', icon: 'fa-solid fa-brain', bg: '#fff7ed', color: '#f59e0b' }
    ]
  }
];

const securityOptions = ref([
  { title: 'IA Eye Tracking', icon: 'fa-solid fa-eye', active: true },
  { title: 'Blocage Navigateur', icon: 'fa-solid fa-lock', active: true },
  { title: 'Détection Mobile', icon: 'fa-solid fa-mobile-screen', active: false }
]);

const assignmentTypes = [
  { id: 'link', title: 'Lien Public', desc: 'Accès via URL partagée', icon: 'fa-solid fa-link', bg: '#fffbeb' },
  { id: 'email', title: 'Email Direct', desc: 'Invitations nominatives', icon: 'fa-solid fa-envelope', bg: '#eff6ff' },
  { id: 'group', title: 'Groupes RH', desc: 'Candidats enregistrés', icon: 'fa-solid fa-users-viewfinder', bg: '#f0fdf4' }
];

// --- CALCULS ---
const totalQuestions = computed(() => examStructure.value.length * 4);
const totalDuration = computed(() => examStructure.value.length * 12);

// --- MÉTHODES ---
const addModule = (comp) => examStructure.value.push({ ...comp, tempId: Date.now() });
const removeModule = (index) => examStructure.value.splice(index, 1);
const publishModel = () => alert("Le modèle d'examen a été enregistré.");
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap');

/* --- THEME CORE --- */
.admin-body { background-color: #f8fafc; font-family: 'Plus Jakarta Sans', sans-serif; color: #0f172a; }
.text-navy { color: #0f172a; }
.fw-800 { font-weight: 800; }
.uppercase { text-transform: uppercase; }
.ls-1 { letter-spacing: 1px; }
.tiny { font-size: 11px; }

/* --- STUDIO HEADER --- */
.builder-status-bar { background: rgba(255, 255, 255, 0.9); backdrop-filter: blur(10px); border-bottom: 1px solid #f1f5f9; z-index: 1000; }
.stat-pill-v2 { display: flex; align-items: center; gap: 12px; border-right: 1px solid #f1f5f9; padding-right: 25px; }
.stat-pill-v2 .icon-wrap { width: 36px; height: 36px; border-radius: 10px; background: #fffbeb; color: #eab308; display: flex; align-items: center; justify-content: center; }
.stat-pill-v2 .icon-wrap.indigo { background: #eef2ff; color: #6366f1; }
.stat-pill-v2 .label { display: block; font-size: 10px; font-weight: 800; color: #94a3b8; text-transform: uppercase; }
.stat-pill-v2 .value { font-size: 14px; font-weight: 700; }

/* --- BOUTONS --- */
.btn-toggle-session {
  background: #facc15; color: white; border: none; padding: 10px 20px; border-radius: 12px;
  font-weight: 800; font-size: 13px; display: flex; align-items: center; gap: 10px; transition: 0.3s;
}
.btn-toggle-session:hover { background: #eab308; transform: translateY(-2px); }
.btn-toggle-session.active { background: #0f172a; }

.btn-publish {
  background: white; border: 1px solid #e2e8f0; color: #0f172a; padding: 10px 20px;
  border-radius: 12px; font-weight: 800; font-size: 13px; transition: 0.2s;
}
.btn-publish:hover { background: #f8fafc; border-color: #0f172a; }

/* --- CARDS & PANELS --- */
.card-pro { background: white; border: 1px solid #f1f5f9; border-radius: 20px; }
.canvas-card { background: #fcfcfd; border: 1px solid #f1f5f9; border-radius: 20px; min-height: 65vh; overflow: hidden; }

.toolbox-item-v2 {
  display: flex; align-items: center; gap: 12px; padding: 12px; border-radius: 14px;
  background: #fff; border: 1px solid #f8fafc; cursor: pointer; transition: 0.2s; margin-bottom: 10px;
}
.toolbox-item-v2:hover { transform: translateX(5px); border-color: #eab308; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }
.item-icon { width: 34px; height: 34px; border-radius: 8px; display: flex; align-items: center; justify-content: center; font-size: 14px; }
.item-name { flex-grow: 1; font-size: 13px; font-weight: 700; color: #334155; }
.add-icon { color: #cbd5e1; font-size: 10px; }

.group-label { font-size: 10px; font-weight: 800; color: #94a3b8; margin: 15px 0 10px; display: block; }

/* --- MODULES IN CANVAS --- */
.module-block {
  display: flex; gap: 15px; margin-bottom: 15px; animation: slideIn 0.3s ease-out;
}
.block-number {
  width: 30px; height: 30px; border-radius: 50%; background: #0f172a; color: white;
  display: flex; align-items: center; justify-content: center; font-size: 12px; font-weight: 800; flex-shrink: 0;
}
.block-content {
  flex-grow: 1; background: white; padding: 15px 20px; border-radius: 14px; border: 1px solid #f1f5f9;
}
.btn-del-mini { background: none; border: none; color: #cbd5e1; transition: 0.2s; }
.btn-del-mini:hover { color: #ef4444; }

/* --- FORM ELEMENTS V2 --- */
.step-badge {
  width: 32px; height: 32px; background: #eef2ff; color: #6366f1; border-radius: 50%;
  display: flex; align-items: center; justify-content: center; font-weight: 800; font-size: 14px;
}
.form-label-v2 { font-size: 12px; font-weight: 800; color: #64748b; margin-bottom: 8px; text-transform: uppercase; }
.form-control-v2, .form-select-v2 {
  background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 14px; padding: 14px 18px;
  font-size: 14px; font-weight: 600; color: #0f172a; transition: 0.3s;
}
.form-control-v2:focus { background: white; border-color: #facc15; outline: none; box-shadow: 0 0 0 4px rgba(250, 204, 21, 0.1); }

.input-with-icon { position: relative; }
.input-with-icon i { position: absolute; left: 18px; top: 50%; transform: translateY(-50%); color: #94a3b8; }

/* --- ASSIGN CARDS --- */
.assign-card-v2 {
  background: #f8fafc; border: 2px solid transparent; border-radius: 20px; padding: 25px;
  cursor: pointer; position: relative; transition: 0.3s; height: 100%;
}
.assign-card-v2:hover { background: #fff; border-color: #e2e8f0; transform: translateY(-5px); }
.assign-card-v2.active { background: white; border-color: #facc15; box-shadow: 0 15px 30px rgba(250, 204, 21, 0.1); }
.icon-box { width: 44px; height: 44px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 18px; margin-bottom: 15px; }
.check-mark { position: absolute; top: 15px; right: 15px; color: #facc15; opacity: 0; transform: scale(0.5); transition: 0.3s; }
.active .check-mark { opacity: 1; transform: scale(1); }

.btn-launch-session {
  background: linear-gradient(135deg, #0f172a, #1e293b); color: white; border: none;
  padding: 18px 45px; border-radius: 16px; font-weight: 800; font-size: 15px; transition: 0.3s;
}
.btn-launch-session:hover { transform: translateY(-3px); box-shadow: 0 10px 25px rgba(15, 23, 42, 0.2); }

/* --- MISC --- */
.empty-state { text-align: center; margin-top: 100px; color: #94a3b8; }
.empty-circle { width: 60px; height: 60px; border-radius: 50%; background: #f1f5f9; display: flex; align-items: center; justify-content: center; margin: 0 auto 15px; font-size: 24px; }
.badge-tech { background: #eef2ff; color: #6366f1; padding: 4px 10px; border-radius: 8px; font-size: 11px; font-weight: 800; }

/* --- ANIMATIONS --- */
@keyframes slideIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
.fade-slide-enter-active, .fade-slide-leave-active { transition: all 0.3s ease; }
.fade-slide-enter-from { opacity: 0; transform: translateY(20px); }
.fade-slide-leave-to { opacity: 0; transform: translateY(-20px); }

.custom-scrollbar::-webkit-scrollbar { width: 4px; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #e2e8f0; border-radius: 10px; }
</style>