<template>
  <div class="d-flex admin-body">
    <!-- FontAwesome 6 & Google Fonts -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css">

    <AppSidebar />

    <div class="content flex-grow-1">
      <AppNavbar />
      
      <div class="main-container p-4 pt-2">
        <!-- HEADER DYNAMIQUE -->
        <header class="dashboard-header d-flex justify-content-between align-items-end mb-4">
          <div>
            <nav aria-label="breadcrumb">
              <ol class="breadcrumb mb-1">
                <li class="breadcrumb-item"><a href="#">Admin</a></li>
                <li class="breadcrumb-item active">Dashboard</li>
              </ol>
            </nav>
            <h2 class="page-title m-0">Master Control Panel</h2>
            <p class="text-secondary small m-0">Supervision en temps réel de l'écosystème NeoEvaluation</p>
          </div>
          
          <div class="header-actions d-flex gap-3 align-items-center">
             <div class="status-pill d-none d-lg-flex">
               <span class="pulse-dot"></span>
               <span class="status-text">Serveurs IA : <span class="text-success fw-bold">Optimum</span></span>
             </div>
             
             <button @click="showOrgModal = true" class="btn-premium secondary">
                <i class="fa-solid fa-plus-circle"></i>
                <span>Enregistrer une Entreprise</span>
             </button>
          </div>
        </header>

        <!-- STATS ROW -->
        <div class="row g-4 mb-4">
          <div class="col-xl-3 col-md-6" v-for="s in masterStats" :key="s.label">
            <div class="card-premium stat-item">
              <div class="d-flex justify-content-between align-items-start mb-3">
                <div class="stat-icon-wrapper" :style="{ backgroundColor: s.bg, color: s.color }">
                  <i :class="s.icon"></i>
                </div>
                <span class="trend-badge" :class="s.trendUp ? 'up' : 'down'">
                  <i :class="s.trendUp ? 'fa-solid fa-arrow-up' : 'fa-solid fa-arrow-down'"></i>
                  {{ s.trend }}
                </span>
              </div>
              <div class="stat-content">
                <h3 class="stat-number">{{ s.val }}</h3>
                <p class="stat-label text-uppercase">{{ s.label }}</p>
              </div>
            </div>
          </div>
        </div>

        <!-- BARRE DE FILTRES INTELLIGENTE -->
        <div class="card-premium filter-bar mb-4">
          <div class="search-box">
            <i class="fa-solid fa-magnifying-glass"></i>
            <input v-model="searchQuery" type="text" placeholder="Rechercher une entreprise, un email, un ID...">
          </div>
          <div class="filter-controls">
            <select class="form-select-premium"><option>Statut : Tous</option></select>
            <select class="form-select-premium"><option>Période : 30 jours</option></select>
            <button class="btn-refresh"><i class="fa-solid fa-rotate"></i></button>
          </div>
        </div>

        <!-- SECTION GESTION DES UTILISATEURS (Nouvelle) -->
        <div class="row g-4 mb-5">
            <div class="col-12">
                <div class="card-premium p-0 overflow-hidden">
                    <div class="card-header-premium p-4 d-flex justify-content-between align-items-center">
                        <h6 class="m-0 fw-bold"><i class="fa-solid fa-users-gear text-info me-2"></i>Gestion des Utilisateurs Meta</h6>
                        <span class="badge-count-pro">{{ platformUsers.length }} utilisateurs</span>
                    </div>
                    <div class="table-responsive">
                        <table class="table table-custom m-0">
                            <thead>
                                <tr>
                                    <th class="ps-4">UTILISATEUR</th>
                                    <th>RÔLE</th>
                                    <th>ENTREPRISE</th>
                                    <th>STATUT</th>
                                    <th class="text-end pe-4">ACTION</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="user in platformUsers" :key="user.id" class="align-middle">
                                    <td class="ps-4">
                                        <div class="d-flex align-items-center">
                                            <div class="avatar-letter">{{ user.nomComplet.charAt(0) }}</div>
                                            <div class="ms-3">
                                                <div class="fw-bold text-dark">{{ user.nomComplet }}</div>
                                                <div class="tiny text-muted">{{ user.email }}</div>
                                            </div>
                                        </div>
                                    </td>
                                    <td><span class="badge-role">{{ user.role }}</span></td>
                                    <td class="small">{{ user.nomEntreprise || 'N/A' }}</td>
                                    <td>
                                        <span :class="['status-indicator', user.estActif ? 'active' : 'inactive']">
                                            {{ user.estActif ? 'Actif' : 'Bloqué' }}
                                        </span>
                                    </td>
                                    <td class="text-end pe-4">
                                        <button @click="toggleUser(user.id)" class="btn-sm-cyber" :title="user.estActif ? 'Bloquer' : 'Activer'">
                                            <i :class="['fa-solid', user.estActif ? 'fa-user-slash text-danger' : 'fa-user-check text-success']"></i>
                                        </button>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <!-- ANALYSE RESSOURCES IA & SESSIONS -->
        <div class="row g-4 mb-5">
          <!-- SECTION DEMANDES D'ACCÈS -->
          <div class="col-lg-8">
            <div class="card-premium h-100 p-0 overflow-hidden">
              <div class="card-header-premium p-4 d-flex justify-content-between align-items-center">
                <h6 class="m-0 fw-bold"><i class="fa-solid fa-id-card-clip text-indigo me-2"></i>Demandes d'adhésion</h6>
                <span class="badge-count-pro">{{ pendingRequests.length }} dossiers</span>
              </div>
              
              <div class="table-responsive">
                <table class="table table-custom m-0">
                  <thead>
                    <tr>
                      <th class="ps-4">ENTREPRISE</th>
                      <th>CONTACT</th>
                      <th>DATE</th>
                      <th class="text-end pe-4">ACTIONS</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-for="req in pendingRequests" :key="req.id" class="align-middle">
                      <td class="ps-4">
                        <div class="d-flex align-items-center">
                          <div class="avatar-letter">{{ req.nomEntreprise.charAt(0) }}</div>
                          <div class="ms-3">
                            <div class="fw-bold text-dark">{{ req.nomEntreprise }}</div>
                            <div class="tiny text-muted">Matricule: {{ req.matriculeFiscale || 'Non renseigné' }}</div>
                          </div>
                        </div>
                      </td>
                      <td>
                        <div class="small fw-semibold">{{ req.nomResponsable }}</div>
                        <div class="tiny text-indigo">{{ req.emailResponsable }}</div>
                      </td>
                      <td class="tiny text-secondary">{{ formatDate(req.creeLe) }}</td>
                      <td class="text-end pe-4">
                        <div class="d-flex justify-content-end gap-2">
                          <button @click="handleApprove(req.id)" class="btn-circle approve" title="Approuver"><i class="fa-solid fa-check"></i></button>
                          <button @click="handleReject(req.id)" class="btn-circle reject" title="Refuser"><i class="fa-solid fa-xmark"></i></button>
                        </div>
                      </td>
                    </tr>
                    <tr v-if="pendingRequests.length === 0">
                      <td colspan="4" class="text-center py-5">
                        <img src="https://cdn-icons-png.flaticon.com/512/7486/7486744.png" width="60" class="opacity-25 mb-3">
                        <p class="text-muted small">Aucun dossier en attente de validation</p>
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <!-- ANALYSE RESSOURCES IA -->
          <div class="col-lg-4">
            <div class="card-premium h-100 p-4">
              <h6 class="fw-bold mb-4"><i class="fa-solid fa-microchip text-indigo me-2"></i>Performance IA</h6>
              <div class="chart-container mb-4">
                <canvas id="masterChart"></canvas>
                <div class="chart-center-text">
                  <span class="number">82%</span>
                  <span class="label">Charge</span>
                </div>
              </div>
              
              <ul class="list-unstyled mb-0">
                <li class="d-flex justify-content-between align-items-center mb-3">
                  <div class="d-flex align-items-center gap-2">
                    <span class="dot-sm bg-indigo"></span>
                    <span class="small text-secondary">Tokens LLM</span>
                  </div>
                  <span class="small fw-bold">1.2M / 1.5M</span>
                </li>
                <li class="d-flex justify-content-between align-items-center">
                  <div class="d-flex align-items-center gap-2">
                    <span class="dot-sm bg-success"></span>
                    <span class="small text-secondary">Temps de réponse</span>
                  </div>
                  <span class="small fw-bold">240ms</span>
                </li>
              </ul>
            </div>
          </div>
        </div>

        <!-- SESSIONS RÉCENTES -->
        <div class="section-recent-sessions">
          <div class="d-flex justify-content-between align-items-center mb-3">
            <h6 class="fw-bold m-0"><i class="fa-solid fa-bolt-lightning text-warning me-2"></i>Activité Récente</h6>
            <button class="btn btn-link-pro">Historique complet</button>
          </div>
          <div class="row g-3">
            <div class="col-md-4" v-for="log in auditLogs" :key="log.id">
              <div class="card-premium session-card-mini">
                <div class="d-flex justify-content-between align-items-center mb-2">
                   <span class="badge-status-pro active">
                     {{ log.action }}
                   </span>
                   <span class="tiny text-muted">{{ formatRelativeTime(log.timestamp) }}</span>
                </div>
                <h6 class="fw-bold mb-1">{{ log.details }}</h6>
                <div class="d-flex align-items-center gap-2 text-muted tiny">
                   <i class="fa-solid fa-user-shield"></i> {{ log.userEmail }}
                </div>
              </div>
            </div>
            <div v-if="auditLogs.length === 0" class="col-12 text-center py-4">
                <p class="text-muted small">Aucune activité enregistrée.</p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- MODALE PROFESSIONNELLE -->
    <Transition name="slide-up">
      <div v-if="showOrgModal" class="modal-backdrop-custom" @click.self="showOrgModal = false">
        <div class="modal-content-pro modal-wide">
          <div class="modal-header-pro border-bottom-0 pb-0">
            <h5 class="fw-bold m-0 text-dark">Créer une organisation</h5>
            <button @click="showOrgModal = false" class="btn-close-modal"><i class="fa-solid fa-xmark"></i></button>
          </div>
          
          <form @submit.prevent="handleCreateOrg" class="modal-body-pro pt-2">
            <div class="section-title-mod mb-3 mt-2">
               <i class="fa-solid fa-building text-warning me-2"></i>
               <span class="fw-bold">Informations sur l'organisation</span>
            </div>

            <div class="mb-3">
              <label class="form-label-photo">Nom de l'organisation <span class="text-danger">*</span></label>
              <input type="text" v-model="newOrg.name" class="form-control-photo" placeholder="Entrez le nom de l'organisation" required>
            </div>

            <div class="row g-3 mb-3">
              <div class="col-md-6">
                <label class="form-label-photo">Domaine</label>
                <input type="text" v-model="newOrg.domain" class="form-control-photo" placeholder="entreprise.com">
              </div>
              <div class="col-md-6">
                <label class="form-label-photo">Industrie</label>
                <select v-model="newOrg.industry" class="form-select-photo">
                  <option value="" disabled selected>Sélectionnez une industrie</option>
                  <option value="IT">Technologie / IT</option>
                  <option value="Finance">Finance</option>
                  <option value="Sante">Santé</option>
                </select>
              </div>
            </div>

            <div class="row g-3 mb-3">
              <div class="col-md-6">
                <label class="form-label-photo">Site web</label>
                <input type="url" v-model="newOrg.website" class="form-control-photo" placeholder="https://example.com">
              </div>
              <div class="col-md-6">
                <label class="form-label-photo">Ville</label>
                <input type="text" v-model="newOrg.city" class="form-control-photo" placeholder="Ville">
              </div>
            </div>

            <div class="row g-3 mb-3">
              <div class="col-md-6">
                <label class="form-label-photo">Pays</label>
                <input type="text" v-model="newOrg.country" class="form-control-photo" placeholder="Pays">
              </div>
              <div class="col-md-6">
                <label class="form-label-photo">Code postal</label>
                <input type="text" v-model="newOrg.zipCode" class="form-control-photo" placeholder="12345">
              </div>
            </div>

            <div class="mb-3">
              <label class="form-label-photo">Adresse</label>
              <input type="text" v-model="newOrg.address" class="form-control-photo" placeholder="Adresse de la rue">
            </div>

            <div class="mb-4">
              <label class="form-label-photo">Description</label>
              <textarea v-model="newOrg.description" class="form-control-photo" rows="2" placeholder="Brève description de l'organisation"></textarea>
            </div>

            <div class="section-title-mod mb-3">
               <i class="fa-solid fa-circle-user text-info me-2"></i>
               <span class="fw-bold">Informations sur l'administrateur</span>
            </div>

            <div class="alert alert-info-photo mb-3">
              Remarque: Un mot de passe sécurisé sera automatiquement généré et envoyé à l'administrateur par e-mail.
            </div>

            <div class="row g-3 mb-3">
              <div class="col-md-6">
                <label class="form-label-photo">Prénom <span class="text-danger">*</span></label>
                <input type="text" v-model="newOrg.adminFirstName" class="form-control-photo" placeholder="Prénom de l'administrateur" required>
              </div>
              <div class="col-md-6">
                <label class="form-label-photo">Nom <span class="text-danger">*</span></label>
                <input type="text" v-model="newOrg.adminLastName" class="form-control-photo" placeholder="Nom de l'administrateur" required>
              </div>
            </div>

            <div class="row g-3 mb-4">
              <div class="col-md-6">
                <label class="form-label-photo">Adresse e-mail <span class="text-danger">*</span></label>
                <input type="email" v-model="newOrg.adminEmail" class="form-control-photo" placeholder="Adresse e-mail de l'admin" required>
              </div>
              <div class="col-md-6">
                <label class="form-label-photo">Numéro de téléphone</label>
                <div class="d-flex gap-2 position-relative">
                  <!-- SÉLECTEUR DE PAYS DYNAMIQUE -->
                  <div class="phone-prefix-container" @click="showCountryList = !showCountryList">
                    <div class="phone-prefix">
                      <img :src="selectedCountry.flag" width="20" class="me-1"> 
                      <span>{{ selectedCountry.prefix }}</span>
                      <i class="fa-solid fa-chevron-down ms-1 tiny"></i>
                    </div>
                    <!-- Liste des pays -->
                    <div v-if="showCountryList" class="country-dropdown shadow">
                      <div v-for="country in countryList" :key="country.code" 
                           class="country-item" @click.stop="selectCountry(country)">
                        <img :src="country.flag" width="20" class="me-2">
                        <span>{{ country.name }} ({{ country.prefix }})</span>
                      </div>
                    </div>
                  </div>
                  <input type="text" v-model="newOrg.adminPhone" class="form-control-photo flex-grow-1" placeholder="(555) 123-4567">
                </div>
              </div>
            </div>
            
            <div class="modal-footer-photo border-top-0 pt-0 d-flex justify-content-end gap-2">
                <button type="button" @click="showOrgModal = false" class="btn-annuler-photo">Annuler</button>
                <button type="submit" class="btn-creer-photo">Créer une organisation</button>
            </div>
          </form>
        </div>
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';
import Chart from 'chart.js/auto';
import api from '@/services/api';
import { useToast } from 'vue-toastification';

const toast = useToast();
const showOrgModal = ref(false);
const searchQuery = ref('');
const isLoading = ref(true);

// --- GESTION DES PAYS ---
const showCountryList = ref(false);
const countryList = [
  { name: 'USA', prefix: '+1', code: 'us', flag: 'https://flagcdn.com/w20/us.png' },
  { name: 'France', prefix: '+33', code: 'fr', flag: 'https://flagcdn.com/w20/fr.png' },
  { name: 'Tunisie', prefix: '+216', code: 'tn', flag: 'https://flagcdn.com/w20/tn.png' },
  { name: 'Maroc', prefix: '+212', code: 'ma', flag: 'https://flagcdn.com/w20/ma.png' },
  { name: 'Algérie', prefix: '+213', code: 'dz', flag: 'https://flagcdn.com/w20/dz.png' },
];
const selectedCountry = ref(countryList[2]); // Par défaut Tunisie

const selectCountry = (country) => {
  selectedCountry.value = country;
  showCountryList.value = false;
};

// --- DATA ---
const masterStats = ref([
  { label: 'Entreprises', val: '0', icon: 'fa-solid fa-building', bg: '#eef2ff', color: '#4f46e5', trend: 'Live', trendUp: true },
  { label: 'Sessions IA', val: '0', icon: 'fa-solid fa-wand-magic-sparkles', bg: '#fff7ed', color: '#f97316', trend: 'Live', trendUp: true },
  { label: 'Utilisateurs', val: '0', icon: 'fa-solid fa-users', bg: '#ecfdf5', color: '#10b981', trend: 'Live', trendUp: true },
  { label: 'En attente', val: '0', icon: 'fa-solid fa-hourglass-half', bg: '#fef2f2', color: '#ef4444', trend: 'Live', trendUp: false }
]);

const pendingRequests = ref([]);
const platformUsers = ref([]);
const auditLogs = ref([]);
const newOrg = reactive({
    name: '', domain: '', industry: '', website: '', city: '', country: '', zipCode: '', address: '', description: '', adminFirstName: '', adminLastName: '', adminEmail: '', adminPhone: ''
});

const loadDashboardData = async () => {
    try {
        isLoading.value = true;
        
        // 1. Fetch Stats
        const statsRes = await api.getSuperAdminStats();
        masterStats.value[0].val = statsRes.data.totalEntreprises;
        masterStats.value[1].val = statsRes.data.sessionsActives + "%";
        masterStats.value[2].val = statsRes.data.totalUtilisateurs;
        masterStats.value[3].val = statsRes.data.demandesEnAttente;

        // 2. Fetch Pending Requests
        const reqRes = await api.getPending();
        pendingRequests.value = reqRes.data;

        // 3. Fetch Platform Users
        const usersRes = await api.getPlatformUsers();
        platformUsers.value = usersRes.data;

        // 4. Fetch Audit Logs
        const logsRes = await api.getAuditLogs();
        auditLogs.value = logsRes.data;

        // 5. Update Chart
        updateChart(statsRes.data.sessionsActives);

    } catch (error) {
        toast.error("Erreur de chargement des données Master.");
        console.error(error);
    } finally {
        isLoading.value = false;
    }
};

const handleApprove = async (id) => {
  toast.info("Validation du compte...");
  try {
    await api.approuverEntreprise(id);
    toast.success("Entreprise activée avec succès !");
    loadDashboardData();
  } catch (e) { toast.error("Erreur lors de l'activation."); }
};

const handleReject = async (id) => {
  if(confirm("Voulez-vous vraiment refuser cette demande ?")) {
    await api.rejectRegistration(id);
    loadDashboardData();
  }
};

const toggleUser = async (id) => {
    try {
        const res = await api.toggleUserStatus(id);
        toast.success(res.data.message);
        loadDashboardData();
    } catch (e) { toast.error("Erreur lors de la modification du statut."); }
};

const handleCreateOrg = async () => {
    try {
        await api.createOrganization(newOrg);
        toast.success(`L'organisation ${newOrg.name} a été créée. Un email d'activation a été envoyé.`);
        showOrgModal.value = false;
        // Reset form
        Object.assign(newOrg, {
            name: '', domain: '', industry: '', website: '', city: '', country: '', zipCode: '', address: '', description: '', adminFirstName: '', adminLastName: '', adminEmail: '', adminPhone: ''
        });
        loadDashboardData();
    } catch (e) {
        toast.error("Erreur lors de la création de l'organisation.");
    }
};

const formatDate = (date) => new Date(date).toLocaleDateString('fr-FR', { day: 'numeric', month: 'short' });

const formatRelativeTime = (date) => {
    const diff = new Date() - new Date(date);
    const minutes = Math.floor(diff / 60000);
    if (minutes < 1) return "À l'instant";
    if (minutes < 60) return `Il y a ${minutes}m`;
    const hours = Math.floor(minutes / 60);
    if (hours < 24) return `Il y a ${hours}h`;
    return formatDate(date);
};

let masterChart = null;
const updateChart = (charge) => {
    const ctx = document.getElementById('masterChart');
    if (!ctx) return;

    if (masterChart) masterChart.destroy();

    masterChart = new Chart(ctx, {
      type: 'doughnut',
      data: {
        labels: ['Libre', 'Occupé'],
        datasets: [{
          data: [100 - charge, charge],
          backgroundColor: ['#f1f5f9', '#4f46e5'],
          borderWidth: 0,
          borderRadius: 5
        }]
      },
      options: { cutout: '80%', plugins: { legend: { display: false } } }
    });
};

onMounted(async () => {
  await loadDashboardData();
});
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap');

.admin-body { background: #fcfcfd; font-family: 'Inter', sans-serif; color: #1e293b; }
.card-premium { background: white; border: 1px solid rgba(226, 232, 240, 0.8); border-radius: 16px; box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.02); transition: all 0.3s ease; }
.page-title { font-family: 'Plus Jakarta Sans', sans-serif; font-weight: 800; letter-spacing: -0.03em; color: #0f172a; }
.status-pill { background: white; border: 1px solid #e2e8f0; padding: 8px 16px; border-radius: 100px; font-size: 13px; display: flex; align-items: center; gap: 10px; }
.pulse-dot { width: 8px; height: 8px; background: #10b981; border-radius: 50%; animation: pulse 2s infinite; }

/* NOUVEAUX STYLES GESTION UTILISATEURS */
.badge-role { background: #f1f5f9; color: #475569; padding: 4px 8px; border-radius: 6px; font-size: 11px; font-weight: 700; text-transform: uppercase; }
.status-indicator { display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 600; }
.status-indicator::before { content: ""; width: 8px; height: 8px; border-radius: 50%; }
.status-indicator.active { color: #10b981; }
.status-indicator.active::before { background: #10b981; }
.status-indicator.inactive { color: #ef4444; }
.status-indicator.inactive::before { background: #ef4444; }
.btn-sm-cyber { width: 32px; height: 32px; border-radius: 8px; border: 1px solid #e2e8f0; background: #fff; display: inline-flex; align-items: center; justify-content: center; transition: 0.2s; }
.btn-sm-cyber:hover { border-color: #eab308; background: #fefce8; }

/* MODAL & PHONE PICKER */
.phone-prefix-container { position: relative; cursor: pointer; height: 100%; }
.phone-prefix { display: flex; align-items: center; padding: 0 12px; border: 1px solid #e2e8f0; border-radius: 8px; background: #f8fafc; font-size: 14px; height: 100%; min-width: 80px; }
.country-dropdown { position: absolute; top: 110%; left: 0; background: white; border: 1px solid #e2e8f0; border-radius: 8px; z-index: 100; width: 220px; max-height: 200px; overflow-y: auto; }
.country-item { padding: 8px 12px; font-size: 13px; display: flex; align-items: center; transition: 0.2s; }
.country-item:hover { background: #f1f5f9; }

@keyframes pulse {
  0% { transform: scale(0.95); box-shadow: 0 0 0 0 rgba(16, 185, 129, 0.7); }
  70% { transform: scale(1); box-shadow: 0 0 0 10px rgba(16, 185, 129, 0); }
  100% { transform: scale(0.95); box-shadow: 0 0 0 0 rgba(16, 185, 129, 0); }
}

.btn-premium { padding: 10px 20px; border-radius: 12px; font-weight: 600; font-size: 14px; border: none; display: flex; align-items: center; gap: 8px; transition: 0.2s; }
.btn-premium.secondary { background: #0f172a; color: white; }
.stat-item { padding: 24px; }
.stat-icon-wrapper { width: 48px; height: 48px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 20px; }
.stat-number { font-weight: 800; font-size: 28px; margin-bottom: 4px; letter-spacing: -0.02em; }
.stat-label { font-size: 11px; font-weight: 700; color: #64748b; letter-spacing: 0.05em; }
.trend-badge { padding: 4px 8px; border-radius: 6px; font-size: 11px; font-weight: 700; }
.trend-badge.up { background: #ecfdf5; color: #059669; }
.filter-bar { padding: 12px 20px; display: flex; justify-content: space-between; align-items: center; }
.search-box { position: relative; flex-grow: 1; max-width: 400px; }
.search-box input { width: 100%; padding: 10px 15px 10px 42px; border-radius: 10px; border: 1px solid #e2e8f0; background: #f8fafc; font-size: 14px; outline: none; }
.avatar-letter { width: 38px; height: 38px; background: #eef2ff; color: #4f46e5; border-radius: 10px; display: flex; align-items: center; justify-content: center; font-weight: 800; border: 1px solid #e0e7ff; }
.btn-circle { width: 32px; height: 32px; border-radius: 8px; border: none; display: inline-flex; align-items: center; justify-content: center; transition: 0.2s; }
.btn-circle.approve { background: #ecfdf5; color: #10b981; }
.btn-circle.reject { background: #fef2f2; color: #ef4444; }

.modal-backdrop-custom { position: fixed; inset: 0; background: rgba(0, 0, 0, 0.4); backdrop-filter: blur(4px); z-index: 9999; display: flex; align-items: center; justify-content: center; }
.modal-content-pro.modal-wide { background: white; width: 95%; max-width: 800px; border-radius: 12px; padding: 24px; box-shadow: 0 10px 25px rgba(0, 0, 0, 0.1); }
.section-title-mod { font-size: 14px; color: #334155; border-bottom: 1px solid #f1f5f9; padding-bottom: 8px; }
.form-label-photo { font-size: 13px; font-weight: 500; color: #475569; margin-bottom: 6px; display: block; }
.form-control-photo, .form-select-photo { width: 100%; padding: 10px 14px; border-radius: 8px; border: 1px solid #e2e8f0; font-size: 14px; color: #1e293b; background: #fff; outline: none; }
.form-control-photo:focus { border-color: #fbbf24; }
.alert-info-photo { background-color: #e0f2fe; color: #0369a1; border: none; padding: 12px 16px; border-radius: 8px; font-size: 13px; }
.btn-annuler-photo { background: #f1f5f9; color: #475569; border: none; padding: 10px 20px; border-radius: 8px; font-weight: 600; font-size: 14px; }
.btn-creer-photo { background: #fbbf24; color: #000; border: none; padding: 10px 24px; border-radius: 8px; font-weight: 700; font-size: 14px; }
.btn-close-modal { border: none; background: transparent; color: #94a3b8; font-size: 20px; cursor: pointer; }
.chart-container { position: relative; height: 200px; }
.chart-center-text { position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%); text-align: center; pointer-events: none; }
.chart-center-text .number { font-size: 24px; font-weight: 800; display: block; color: #0f172a; }
.chart-center-text .label { font-size: 10px; font-weight: 700; color: #94a3b8; text-transform: uppercase; }
.tiny { font-size: 11px; }
.slide-up-enter-active, .slide-up-leave-active { transition: all 0.3s ease-out; }
.slide-up-enter-from { opacity: 0; transform: translateY(20px); }
</style>```