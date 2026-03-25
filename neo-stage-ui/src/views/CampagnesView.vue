<template>
  <div class="d-flex admin-body">
    <!-- FIX ICONES : Importation forcée de FontAwesome 6 -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css">

    <AppSidebar />
    
    <div class="content flex-grow-1 position-relative">
      <!-- COUCHES DÉCORATIVES PROFESSIONNELLES -->
      <div class="background-overlay"></div>
      <div class="tech-grid-subtle"></div>
      <div class="glow-orb orb-amber"></div>
      <div class="glow-orb orb-indigo"></div>

      <AppNavbar />

      <main class="p-4 main-viewport animate-fade-in">
        
        <!-- 1. HEADER ÉPURÉ -->
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-5 gap-3">
          <div class="header-main">
            <nav class="breadcrumb-pro mb-1">DASHBOARD / RECRUTEMENT / <span class="active">CAMPAGNES</span></nav>
            <h2 class="display-title-v2">Gestion des <span>Campagnes</span></h2>
            <p class="text-muted-pro small m-0">Suivi analytique et pilotage de vos processus d'évaluation.</p>
          </div>
          <div class="d-flex gap-3 align-items-center">
            <div class="status-indicator-pro d-none d-lg-flex">
              <span class="dot pulse-green"></span>
              <span class="tiny fw-800">MOTEUR IA ACTIF</span>
            </div>
            <button @click="showModal = true" class="btn-primary-premium">
              <i class="fa-solid fa-plus-circle me-2"></i> Initialiser une Campagne
            </button>
          </div>
        </div>

        <!-- 2. KPI GRID (Style Bento Épuré) -->
        <div class="row g-3 mb-5">
          <div class="col-md-3" v-for="kpi in kpiStats" :key="kpi.label">
            <div class="kpi-card-v2 shadow-sm">
              <div class="d-flex justify-content-between align-items-start">
                <div class="icon-vessel-v2" :style="{ background: kpi.bg, color: kpi.color }">
                  <i :class="kpi.icon"></i>
                </div>
                <div class="trend-pro up">+12%</div>
              </div>
              <div class="mt-4">
                <div class="h2 fw-800 text-navy m-0">{{ kpi.val }}</div>
                <div class="tiny-label uppercase ls-1">{{ kpi.label }}</div>
              </div>
            </div>
          </div>
        </div>

        <!-- 3. BARRE D'OUTILS (COMMAND CENTER) -->
        <div class="toolbar-pro p-2 mb-4 shadow-sm">
          <div class="search-pro-wrapper flex-grow-1">
            <i class="fa-solid fa-magnifying-glass ms-3"></i>
            <input v-model="searchQuery" type="text" placeholder="Rechercher par titre, poste ou référence..." class="input-pro-search">
          </div>
          <div class="filter-pills-group d-none d-md-flex px-3">
            <button v-for="f in ['Toutes', 'Active', 'Brouillon', 'Archivée']" :key="f" 
                    @click="filterStatus = f"
                    :class="['btn-filter-pro', { active: filterStatus === f }]">
              {{ f }}
            </button>
          </div>
        </div>

        <!-- 4. GRID DES CAMPAGNES -->
        <div class="row g-4" v-if="filteredCampaigns.length > 0">
          <div v-for="c in filteredCampaigns" :key="c.id" class="col-xl-4 col-md-6">
            <div class="card-premium-campaign h-100">
              <div class="p-4">
                <div class="d-flex justify-content-between align-items-start mb-4">
                  <span :class="['status-chip-pro', c.status.toLowerCase()]">
                    <span class="dot"></span> {{ c.status.toUpperCase() }}
                  </span>
                  <button class="btn-more"><i class="fa-solid fa-ellipsis-v"></i></button>
                </div>

                <h5 class="fw-800 text-navy mb-1 ls-tight">{{ c.title }}</h5>
                <p class="text-secondary small mb-4 fw-600"><i class="fa-solid fa-tag me-2 opacity-50"></i>{{ c.position }}</p>

                <!-- STATS CARTE -->
                <div class="mini-bento-grid mb-4">
                  <div class="m-item">
                    <span class="val">{{ c.candidates }}</span>
                    <span class="lab">Candidats</span>
                  </div>
                  <div class="m-item">
                    <span class="val text-amber">{{ c.avgScore }}%</span>
                    <span class="lab">Score IA</span>
                  </div>
                  <div class="m-item">
                    <span class="val">{{ c.daysLeft }}j</span>
                    <span class="lab">Restant</span>
                  </div>
                </div>

                <!-- PROGRESSION -->
                <div class="progress-zone-pro mb-4">
                  <div class="d-flex justify-content-between tiny fw-800 uppercase text-muted mb-2">
                    <span>Validation technique</span>
                    <span>{{ c.progress }}%</span>
                  </div>
                  <div class="progress-bar-v2">
                    <div class="progress-fill-pro" :style="{ width: c.progress + '%' }"></div>
                  </div>
                </div>

                <div class="d-flex gap-2 pt-3 border-top-light">
                  <router-link to="/invite" class="btn-action-pro primary-action">
                    <i class="fa-solid fa-paper-plane me-2"></i>INVITER
                  </router-link>
                  <button class="btn-action-pro secondary-action px-3"><i class="fa-solid fa-chart-line"></i></button>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 5. EMPTY STATE PROFESSIONNEL -->
        <div v-else class="empty-state-v2">
          <div class="empty-icon-wrap"><i class="fa-solid fa-database"></i></div>
          <h4>Aucun enregistrement détecté</h4>
          <p>La recherche n'a retourné aucun protocole actif pour "{{ searchQuery }}".</p>
          <button @click="searchQuery = ''" class="btn-link-pro mt-2">Réinitialiser les filtres</button>
        </div>
      </main>
    </div>

    <!-- 6. MODAL PREMIUM STUDIO -->
    <Transition name="fade">
      <div v-if="showModal" class="modal-backdrop-pro" @click.self="showModal = false">
        <div class="modal-card-premium animate-zoom-in">
          <div class="modal-header-premium">
            <div class="d-flex align-items-center gap-3">
              <div class="icon-circle-v2 bg-navy"><i class="fa-solid fa-rocket"></i></div>
              <h4 class="fw-800 text-navy m-0">Nouvelle Campagne</h4>
            </div>
            <button @click="showModal = false" class="btn-close-pro"><i class="fa-solid fa-xmark"></i></button>
          </div>

          <form @submit.prevent="addCampaign" class="modal-body-pro p-5">
            <div class="row g-4">
              <div class="col-12">
                <label class="label-pro">INTITULÉ DU PROJET *</label>
                <input v-model="newCampaign.title" type="text" class="input-pro-field" placeholder="ex: Assessment Fullstack Senior" required>
              </div>
              <div class="col-12">
                <label class="label-pro">POSTE CIBLE *</label>
                <input v-model="newCampaign.position" type="text" class="input-pro-field" placeholder="ex: Software Engineer" required>
              </div>
              <div class="col-md-6">
                <label class="label-pro">ÉCHÉANCE DU TEST</label>
                <input v-model="newCampaign.deadline" type="date" class="input-pro-field">
              </div>
              <div class="col-md-6">
                <label class="label-pro">STATUT INITIAL</label>
                <select v-model="newCampaign.status" class="input-pro-field">
                  <option value="Active">Publication immédiate</option>
                  <option value="Brouillon">Mode Brouillon</option>
                </select>
              </div>
            </div>
            
            <div class="mt-5 pt-4 d-flex gap-3">
              <button type="button" @click="showModal = false" class="btn-pro-outline w-100">Annuler</button>
              <button type="submit" class="btn-pro-primary w-100">DÉPLOYER LA CAMPAGNE</button>
            </div>
          </form>
        </div>
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import axios from 'axios'
import AppSidebar from '../components/AppSidebar.vue'
import AppNavbar from '../components/AppNavbar.vue'

const API_URL = "http://localhost:5172/api/Campagnes"
const showModal = ref(false)
const searchQuery = ref('')
const filterStatus = ref('Toutes')
const campaigns = ref([])

const kpiStats = [
  { label: 'Campagnes Total', val: '12', icon: 'fa-solid fa-rocket', bg: 'rgba(59, 130, 246, 0.1)', color: '#3b82f6' },
  { label: 'Tests Finis', val: '852', icon: 'fa-solid fa-user-check', bg: 'rgba(16, 185, 129, 0.1)', color: '#10b981' },
  { label: 'Moyenne Globale', val: '74%', icon: 'fa-solid fa-chart-line', bg: 'rgba(234, 179, 8, 0.1)', color: '#f59e0b' },
  { label: 'Index IA', val: 'Optimum', icon: 'fa-solid fa-brain', bg: 'rgba(99, 102, 241, 0.1)', color: '#6366f1' },
]

const newCampaign = reactive({
  title: '', position: '', deadline: '', status: 'Active'
})

const loadCampagnes = async () => {
  try {
    const res = await axios.get(API_URL)
    campaigns.value = res.data
  } catch (e) { console.error("API error", e) }
}

const addCampaign = async () => {
  await axios.post(API_URL, newCampaign)
  await loadCampagnes()
  showModal.value = false
  Object.assign(newCampaign, { title: '', position: '', deadline: '', status: 'Active' })
}

const filteredCampaigns = computed(() => {
  return campaigns.value.filter(c => {
    const matchesSearch = c.title.toLowerCase().includes(searchQuery.value.toLowerCase()) || 
                          c.position.toLowerCase().includes(searchQuery.value.toLowerCase())
    const matchesStatus = filterStatus.value === 'Toutes' || c.status === filterStatus.value
    return matchesSearch && matchesStatus
  })
})

onMounted(loadCampagnes)
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap');

/* --- LAYOUT CORE --- */
.admin-body { 
  background-color: #f8fafc; 
  font-family: 'Plus Jakarta Sans', sans-serif; 
  min-height: 100vh;
  color: #0f172a;
}
.main-viewport { position: relative; z-index: 10; }

/* DÉCORS */
.tech-grid-subtle { position: absolute; inset: 0; background-image: radial-gradient(#e2e8f0 1px, transparent 1px); background-size: 40px 40px; opacity: 0.5; z-index: 1; }
.glow-orb { position: absolute; border-radius: 50%; filter: blur(120px); opacity: 0.1; z-index: 1; }
.orb-amber { width: 500px; height: 500px; background: #fbbf24; top: -10%; right: -5%; }
.orb-indigo { width: 400px; height: 400px; background: #4f46e5; bottom: -5%; left: -5%; }

/* --- TYPOGRAPHY --- */
.display-title-v2 { font-weight: 800; font-size: 32px; letter-spacing: -1.5px; margin: 0; color: #0f172a; }
.display-title-v2 span { color: #eab308; }
.breadcrumb-pro { font-size: 10px; font-weight: 800; color: #94a3b8; letter-spacing: 1.5px; }
.breadcrumb-pro .active { color: #0f172a; }
.text-muted-pro { color: #64748b; font-weight: 500; }

/* --- KPI CARDS --- */
.kpi-card-v2 {
  background: #fff; border-radius: 20px; padding: 24px;
  border: 1px solid #f1f5f9; transition: transform 0.3s;
}
.icon-vessel-v2 { width: 44px; height: 44px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 1.1rem; }
.trend-pro { font-size: 10px; font-weight: 800; color: #10b981; background: #ecfdf5; padding: 4px 8px; border-radius: 100px; }
.tiny-label { font-size: 9px; font-weight: 800; color: #94a3b8; }

/* --- TOOLBAR --- */
.toolbar-pro { background: #fff; border-radius: 100px; border: 1px solid #f1f5f9; display: flex; align-items: center; }
.input-pro-search { border: none; background: transparent; padding: 12px; font-size: 14px; outline: none; width: 100%; color: #0f172a; }
.search-pro-wrapper { display: flex; align-items: center; color: #94a3b8; }
.btn-filter-pro {
  border: none; background: transparent; padding: 8px 20px; border-radius: 100px;
  font-size: 13px; font-weight: 700; color: #64748b; transition: 0.2s;
}
.btn-filter-pro.active { background: #0f172a; color: #fff; box-shadow: 0 4px 12px rgba(15, 23, 42, 0.2); }

/* --- CAMPAIGN CARDS --- */
.card-premium-campaign {
  background: #fff; border-radius: 24px; border: 1px solid #f1f5f9;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}
.card-premium-campaign:hover { transform: translateY(-8px); border-color: #eab308; box-shadow: 0 20px 40px -15px rgba(0,0,0,0.05); }

.status-chip-pro { display: inline-flex; align-items: center; gap: 6px; padding: 4px 12px; border-radius: 100px; font-size: 10px; font-weight: 800; }
.status-chip-pro.active { background: #dcfce7; color: #15803d; }
.status-chip-pro .dot { width: 6px; height: 6px; border-radius: 50%; background: currentColor; }

.mini-bento-grid { display: grid; grid-template-columns: repeat(3, 1fr); background: #f8fafc; border-radius: 16px; padding: 12px 0; }
.m-item { text-align: center; border-right: 1px solid #eef2f7; }
.m-item:last-child { border: none; }
.m-item .val { display: block; font-size: 18px; font-weight: 800; }
.m-item .lab { font-size: 9px; font-weight: 800; color: #94a3b8; text-transform: uppercase; }

.progress-bar-v2 { height: 6px; background: #f1f5f9; border-radius: 100px; overflow: hidden; }
.progress-fill-pro { height: 100%; background: linear-gradient(90deg, #0f172a, #4f46e5); border-radius: 100px; }

/* --- BUTTONS PREMIUM --- */
.btn-primary-premium {
  background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
  color: #fff; border: none; padding: 12px 24px; border-radius: 14px;
  font-weight: 800; font-size: 13px; transition: 0.3s;
}
.btn-primary-premium:hover { transform: translateY(-2px); box-shadow: 0 8px 20px rgba(15, 23, 42, 0.2); }

.btn-action-pro { border: none; padding: 10px; border-radius: 12px; font-size: 11px; font-weight: 800; transition: 0.2s; }
.primary-action { background: #f1f5f9; color: #0f172a; }
.primary-action:hover { background: #0f172a; color: #fff; }
.secondary-action { background: transparent; border: 1px solid #f1f5f9; color: #94a3b8; }

/* --- MODAL --- */
.modal-backdrop-pro { position: fixed; inset: 0; background: rgba(15, 23, 42, 0.5); backdrop-filter: blur(8px); z-index: 2000; display: flex; align-items: center; justify-content: center; }
.modal-card-premium { background: #fff; width: 100%; max-width: 600px; border-radius: 32px; overflow: hidden; box-shadow: 0 40px 100px -20px rgba(0,0,0,0.3); }
.modal-header-premium { padding: 30px; display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #f1f5f9; }
.input-pro-field { width: 100%; padding: 14px 20px; border-radius: 14px; border: 1px solid #e2e8f0; background: #f8fafc; outline: none; transition: 0.3s; font-weight: 600; }
.input-pro-field:focus { border-color: #eab308; background: #fff; }
.label-pro { font-size: 10px; font-weight: 800; color: #94a3b8; margin-bottom: 8px; display: block; }
.btn-pro-primary { background: #eab308; color: #0f172a; border: none; padding: 16px; border-radius: 16px; font-weight: 800; }
.btn-pro-outline { background: #fff; border: 1px solid #f1f5f9; color: #64748b; padding: 16px; border-radius: 16px; font-weight: 800; }

/* --- ANIMATIONS --- */
.pulse-green { animation: pulse 2s infinite; background: #10b981; }
@keyframes pulse { 0% { box-shadow: 0 0 0 0 rgba(16, 185, 129, 0.4); } 70% { box-shadow: 0 0 0 10px rgba(16, 185, 129, 0); } 100% { box-shadow: 0 0 0 0 rgba(16, 185, 129, 0); } }

.animate-fade-in { animation: fadeIn 0.5s ease-out; }
@keyframes fadeIn { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
</style>