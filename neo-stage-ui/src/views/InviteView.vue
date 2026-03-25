<template>
  <div class="d-flex admin-body">
    <!-- 1. NAVIGATION -->
    <AppSidebar />
    
    <!-- Décor technique discret (Points gris sur fond blanc) -->
    <div class="tech-grid-bg-light"></div>

    <div class="content flex-grow-1 p-lg-5 p-4 position-relative">
      <AppNavbar />

      <main class="mt-4 animate-fade-in">
        <!-- HEADER DE LA PAGE -->
        <div class="d-flex justify-content-between align-items-end mb-5">
          <div>
            <nav class="breadcrumb-tiny mb-2">GESTION / TALENTS / <span class="active">INVITATIONS</span></nav>
            <h2 class="fw-black text-navy display-5">Inviter des <span>Candidats</span></h2>
            <p class="text-muted-pro ls-tight">Déployez des accès sécurisés pour vos futures évaluations techniques.</p>
          </div>
          <div class="sync-indicator">
            <span class="pulse-dot"></span>
            <span class="live-text">HUB INVITATION ACTIF</span>
          </div>
        </div>

        <div class="row g-4">
          <!-- 2. COLONNE FORMULAIRE (Surface Premium) -->
          <div class="col-lg-7">
            <div class="premium-surface p-5 shadow-sm">
              <div class="d-flex align-items-center gap-3 mb-5">
                <div class="engine-icon-v2 bg-indigo-light">
                  <i class="fa-solid fa-paper-plane text-indigo"></i>
                </div>
                <div>
                  <h5 class="fw-800 text-navy m-0">Nouveau Ticket d'accès</h5>
                  <p class="tiny text-muted uppercase ls-1 mb-0">Remplissez les détails du destinataire</p>
                </div>
              </div>

              <!-- Input Email -->
              <div class="mb-4">
                <label class="label-pro mb-2">Identifiant (Email)</label>
                <div class="input-wrap-pro">
                  <i class="fa-solid fa-envelope"></i>
                  <input 
                    type="email" 
                    v-model="newInvite.email" 
                    placeholder="candidat@email.com"
                    :disabled="sending"
                  >
                </div>
              </div>

              <!-- Input Groupe -->
              <div class="mb-5">
                <label class="label-pro mb-2">Affectation au Groupe / Campagne</label>
                <div class="input-wrap-pro">
                  <i class="fa-solid fa-users-rectangle"></i>
                  <select v-model="newInvite.campaign" :disabled="sending">
                    <option>Développeur FullStack .NET</option>
                    <option>Expert DevOps Cloud</option>
                    <option>Stagiaire Data Science</option>
                    <option>Direction IT / Architecture</option>
                  </select>
                </div>
              </div>

              <!-- Bouton d'action -->
              <button 
                class="btn-send-premium w-100 py-3" 
                @click="sendInvite" 
                :disabled="sending || !newInvite.email"
              >
                <span v-if="!sending">
                  EXPÉDIER L'INVITATION <i class="fa-solid fa-chevron-right ms-2"></i>
                </span>
                <span v-else>
                  TRAITEMENT IA EN COURS... <i class="fa-solid fa-spinner fa-spin ms-2"></i>
                </span>
              </button>
            </div>
          </div>

          <!-- 3. COLONNE INFOS & CONTEXTE -->
          <div class="col-lg-5">
            <!-- CARTE INFO DYNAMIQUE -->
            <div class="info-surface mb-4">
              <div class="p-4 border-dashed-custom">
                <div class="d-flex gap-3 align-items-start">
                  <i class="fa-solid fa-shield-halved text-warning fs-4"></i>
                  <div>
                    <h6 class="fw-800 text-navy mb-2">Sécurisation Neuronale</h6>
                    <p class="small text-muted-pro lh-base">
                      L'invitation génère un <strong>token unique</strong> crypté. 
                      Le candidat sera automatiquement rattaché aux modules d'examens 
                      définis dans la configuration du groupe sélectionné.
                    </p>
                  </div>
                </div>
              </div>
            </div>

            <!-- CARTE RAPPEL DES STATS -->
            <div class="mini-stat-card shadow-sm">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <span class="tiny fw-800 text-muted ls-2 uppercase">Volume Invitations</span>
                <i class="fa-solid fa-chart-line text-success"></i>
              </div>
              <h2 class="fw-black text-navy">{{ invitations.length || 0 }}</h2>
              <p class="tiny text-muted mb-0">Profils enregistrés via .NET Core</p>
            </div>
          </div>
        </div>

        <!-- 4. SECTION HISTORIQUE (Tableau Light) -->
        <div class="mt-5 pb-5">
          <h6 class="fw-800 text-navy mb-4 uppercase ls-1">Invitations récentes</h6>
          <div class="table-surface shadow-sm overflow-hidden">
            <table class="table align-middle m-0">
              <thead>
                <tr>
                  <th class="ps-4 py-3">CANDIDAT</th>
                  <th>CAMPAGNE ASSIGNÉE</th>
                  <th>STATUT SYSTÈME</th>
                  <th class="text-end pe-4">ACTIONS</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="inv in invitations" :key="inv.id">
                  <td class="ps-4 fw-bold text-navy">{{ inv.email }}</td>
                  <td><span class="pill-gray">{{ inv.campaign }}</span></td>
                  <td>
                    <span :class="inv.isAccepted ? 'text-success tiny fw-900' : 'text-warning tiny fw-900'">
                      <i class="fa-solid fa-circle me-1" style="font-size: 8px"></i> 
                      {{ inv.isAccepted ? 'ACCEPTÉE' : 'EN ATTENTE' }}
                    </span>
                  </td>
                  <td class="text-end pe-4">
                    <button class="btn-icon-tiny"><i class="fa-solid fa-rotate-right"></i></button>
                    <button class="btn-icon-tiny ms-2 text-danger"><i class="fa-solid fa-trash-can"></i></button>
                  </td>
                </tr>
                <!-- Placeholder si vide -->
                <tr v-if="invitations.length === 0">
                  <td colspan="4" class="text-center py-4 text-muted small italic">Aucune invitation envoyée pour le moment.</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </main>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

// --- ÉTATS ---
const sending = ref(false);
const invitations = ref([]); 
const newInvite = reactive({ 
  email: '', 
  campaign: 'Développeur FullStack .NET' 
});

// --- MÉTHODES API ---

const fetchInvitations = async () => {
  try {
    const response = await fetch('http://localhost:5172/api/invitations');
    if (response.ok) {
      invitations.value = await response.json();
    }
  } catch (error) {
    console.error("Erreur Backend:", error);
  }
};

const sendInvite = async () => {
  if (!newInvite.email) return;
  sending.value = true;
  
  try {
    const response = await fetch('http://localhost:5172/api/invitations/envoyer', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(newInvite)
    });

    if (response.ok) {
      // Notification simple (remplacer par Toast plus tard)
      alert("📡 Signal transmis : Invitation envoyée avec succès.");
      newInvite.email = ''; 
      await fetchInvitations();
    }
  } catch (error) {
    alert("❌ Liaison au serveur interrompue.");
  } finally {
    sending.value = false;
  }
};

onMounted(fetchInvitations);
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800;900&display=swap');

/* --- LAYOUT CONFIG --- */
.admin-body { background: #ffffff; min-height: 100vh; font-family: 'Plus Jakarta Sans', sans-serif; }
.tech-grid-bg-light { 
  position: fixed; inset: 0; pointer-events: none; z-index: 0;
  background-image: radial-gradient(circle at 2px 2px, #f1f5f9 1.5px, transparent 0); background-size: 32px 32px; 
}
.text-navy { color: #0f172a !important; }
.fw-black { font-weight: 900; }

/* --- HUD & HEADER --- */
.breadcrumb-tiny { font-size: 10px; font-weight: 900; color: #94a3b8; letter-spacing: 1.5px; }
.breadcrumb-tiny .active { color: #6366f1; }
.sync-indicator { 
  display: flex; align-items: center; gap: 10px; background: #f8fafc; padding: 10px 18px; 
  border-radius: 12px; border: 1px solid #e2e8f0; 
}
.live-text { font-size: 9px; font-weight: 900; color: #10b981; letter-spacing: 0.5px; }
.pulse-dot { width: 8px; height: 8px; background: #10b981; border-radius: 50%; animation: pulse 2s infinite; }

/* --- PREMIUM FORM SURFACES --- */
.premium-surface { background: #fff; border-radius: 30px; border: 1px solid #f1f5f9; box-shadow: 0 10px 30px -10px rgba(0,0,0,0.05); }
.engine-icon-v2 { width: 54px; height: 54px; border-radius: 15px; display: flex; align-items: center; justify-content: center; font-size: 20px; }

.label-pro { font-size: 10px; font-weight: 900; color: #94a3b8; letter-spacing: 1px; text-transform: uppercase; }
.input-wrap-pro {
  background: #f8fafc; border: 1.5px solid #f1f5f9; padding: 6px 16px; border-radius: 14px;
  display: flex; align-items: center; gap: 12px; transition: 0.3s;
}
.input-wrap-pro:focus-within { border-color: #6366f1; background: #fff; box-shadow: 0 4px 15px rgba(99,102,241,0.08); }
.input-wrap-pro i { color: #cbd5e1; }
.input-wrap-pro input, .input-wrap-pro select { border: none; background: transparent; width: 100%; outline: none; padding: 10px 0; font-weight: 600; font-size: 14px; color: #0f172a; }

/* --- SIDE CARDS --- */
.info-surface { background: #fffbeb; border-radius: 24px; border: 1px solid #fef3c7; }
.border-dashed-custom { border: 2px dashed rgba(251, 191, 36, 0.3); border-radius: 20px; margin: 10px; padding: 25px; }
.mini-stat-card { background: #fff; border: 1px solid #f1f5f9; padding: 25px; border-radius: 24px; border-left: 5px solid #10b981; }

/* --- TABLE HISTORIQUE --- */
.table-surface { background: #fff; border-radius: 20px; border: 1px solid #f1f5f9; }
.table thead { background: #f8fafc; font-size: 10px; letter-spacing: 1px; }
.pill-gray { background: #f1f5f9; color: #64748b; padding: 4px 12px; border-radius: 50px; font-size: 11px; font-weight: 700; }
.btn-icon-tiny { border: none; background: #f8fafc; color: #94a3b8; width: 34px; height: 34px; border-radius: 8px; transition: 0.2s; }
.btn-icon-tiny:hover { background: #0f172a; color: #fff; }

/* --- BUTTONS --- */
.btn-send-premium { 
  background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%); color: white; border: none;
  border-radius: 14px; font-weight: 800; font-size: 13px; letter-spacing: 1px; transition: 0.3s;
}
.btn-send-premium:hover:not(:disabled) { transform: translateY(-3px); box-shadow: 0 10px 25px rgba(0,0,0,0.2); }
.btn-send-premium:disabled { opacity: 0.5; filter: grayscale(1); }

/* --- ANIMATIONS --- */
@keyframes pulse { 0% { box-shadow: 0 0 0 0 rgba(16, 185, 106, 0.4); } 70% { box-shadow: 0 0 0 10px rgba(16, 185, 106, 0); } 100% { box-shadow: 0 0 0 0 rgba(16, 185, 106, 0); } }
.animate-fade-in { animation: fadeIn 0.6s ease-out; }
@keyframes fadeIn { from { opacity: 0; transform: translateY(20px); } to { opacity: 1; transform: translateY(0); } }
.ls-tight { letter-spacing: -0.5px; }
</style>