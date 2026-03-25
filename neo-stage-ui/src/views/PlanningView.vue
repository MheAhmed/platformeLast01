<template>
  <div class="d-flex admin-body">
    <AppSidebar />
    <div class="content flex-grow-1">
      <AppNavbar />
      <div class="p-4 pt-0">
        <h2 class="page-title text-slate-800 mb-4">Planification des Sessions</h2>

        <div class="row g-4">
          <!-- CALENDRIER -->
          <div class="col-lg-8">
            <div class="glass-card p-4 rounded-4 shadow-sm h-100">
              <div class="d-flex justify-content-between align-items-center mb-4">
                <h6 class="fw-bold m-0">Mars 2026</h6>
                <div class="btn-group shadow-sm">
                  <button class="btn btn-sm btn-white border"><i class="fa fa-chevron-left"></i></button>
                  <button class="btn btn-sm btn-white border"><i class="fa fa-chevron-right"></i></button>
                </div>
              </div>
              <div class="calendar-grid">
                <div v-for="day in days" :key="day" class="calendar-header">{{ day }}</div>
                <div v-for="n in 31" :key="n" class="calendar-day border-light">
                  <span class="day-num">{{ n }}</span>
                  <!-- Exemple statique d'événement -->
                  <div v-if="n === 14" class="event-pill bg-indigo">Examen .NET</div>
                </div>
              </div>
            </div>
          </div>

          <!-- FORMULAIRE DE PLANIFICATION -->
          <div class="col-lg-4">
            <div class="glass-card p-4 rounded-4 shadow-sm border-0">
              <h6 class="fw-bold mb-3"><i class="fa fa-clock text-indigo me-2"></i>Fenêtre de passage</h6>
              
              <div class="mb-3">
                <label class="small fw-bold text-muted">Durée de l'examen (min)</label>
                <!-- FIX: Ajout du v-model -->
                <input type="number" v-model="duration" class="form-control-pro">
              </div>

              <div class="mb-3">
                <label class="small fw-bold text-muted">Date d'ouverture</label>
                <!-- FIX: Ajout du v-model -->
                <input type="date" v-model="openingDate" class="form-control-pro">
              </div>

              <div class="mb-4">
                <label class="small fw-bold text-muted">Mode de notation</label>
                <!-- FIX: Ajout du v-model -->
                <select v-model="gradingMode" class="form-select-pro text-indigo fw-bold">
                  <option value="IA Scoring (Automatique)">IA Scoring (Automatique)</option>
                  <option value="Manuel (Manager)">Manuel (Manager)</option>
                  <option value="Mixte">Mixte</option>
                </select>
              </div>

              <!-- FIX: Ajout du @click -->
              <button @click="appliquerHoraires" class="btn btn-indigo w-100 rounded-3 py-2">
                Appliquer les horaires
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'; // FIX: Importation obligatoire de ref
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

// Données pour le calendrier
const days = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];

// États du formulaire
const duration = ref(45);
const openingDate = ref('');
const gradingMode = ref('IA Scoring (Automatique)');

const appliquerHoraires = async () => {
  // Vérification simple
  if (!openingDate.value) {
    alert("Veuillez choisir une date d'ouverture");
    return;
  }

  const payload = {
    examenId: 1, // L'ID de l'examen créé précédemment
    duration: parseInt(duration.value),
    openingDate: openingDate.value,
    gradingMode: gradingMode.value
  };

  try {
    const response = await fetch('http://localhost:5172/api/plannings/programmer', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    const result = await response.json();
    if (response.ok) {
      alert("Succès : " + result.message);
    } else {
      alert("Erreur : " + result.message);
    }
  } catch (error) {
    console.error("Erreur de connexion:", error);
    alert("Vérifiez que votre backend .NET est lancé sur le port 5172");
  }
};
</script>

<style scoped>
/* Conservez votre style original ici */
.calendar-grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: 1px; background: #f1f5f9; border-radius: 12px; overflow: hidden; }
.calendar-header { background: white; padding: 10px; text-align: center; font-weight: 800; font-size: 11px; color: #94a3b8; text-transform: uppercase; }
.calendar-day { background: white; min-height: 90px; padding: 10px; position: relative; }
.day-num { font-size: 12px; font-weight: 700; color: #cbd5e1; }
.event-pill { font-size: 9px; padding: 3px 6px; border-radius: 4px; color: white; margin-top: 5px; font-weight: 700; }
.form-control-pro, .form-select-pro { width: 100%; padding: 10px; border: 1px solid #e2e8f0; border-radius: 10px; background: #f8fafc; font-size: 13px; }
.btn-indigo { background: #4f46e5; color: white; border: none; font-weight: 700; transition: 0.3s; }
.btn-indigo:hover { background: #3730a3; }
</style>
