<template>
  <div class="d-flex admin-body">
    <AppSidebar />
    <div class="content flex-grow-1">
      <AppNavbar />
      <div class="p-4 pt-0">
        <div class="d-flex justify-content-between align-items-center mb-4">
          <button @click="$router.back()" class="btn btn-light-pro btn-sm shadow-sm">
            <i class="fa fa-arrow-left me-2"></i>Retour à la liste
          </button>
          <div class="d-flex gap-2">
            <button class="btn btn-outline-danger btn-sm rounded-3">Rejeter</button>
            <button class="btn btn-indigo btn-sm rounded-3 px-4">Retenir le candidat</button>
          </div>
        </div>

        <div class="row g-4">
       
          <div class="col-lg-4">
            <div class="glass-card p-4 rounded-5 shadow-sm border-0 text-center">
              <img src="https://images.unsplash.com/photo-1494790108377-be9c29b29330?q=80&w=150" class="rounded-4 mb-3 shadow" width="120">
              <h4 class="fw-bold text-slate-800 m-0">Aicha Goubaa</h4>
              <p class="text-indigo small fw-bold">Score Global : 85%</p>
              <hr class="my-4 opacity-50">
              <div class="text-start">
                <label class="tiny text-muted uppercase fw-bold d-block">Campagne</label>
                <p class="small fw-bold text-slate-700">Recrutement Senior Vue.js</p>
                <label class="tiny text-muted uppercase fw-bold d-block mt-3">Email</label>
                <p class="small fw-bold text-slate-700">aicha@gmail.com</p>
              </div>
            </div>
            <div class="glass-card p-4 rounded-5 shadow-sm border-0 mt-4 border-top border-danger border-4">
              <h6 class="fw-bold text-danger mb-3"><i class="fa fa-shield-alt me-2"></i>Journal de Surveillance</h6>
              <div class="audit-timeline small">
                <div class="log-item pb-3 border-start ps-3 position-relative">
                  <div class="dot bg-success"></div>
                  <span class="text-muted tiny">14:02</span> - Début de l'examen
                </div>
                <div class="log-item pb-3 border-start ps-3 position-relative">
                  <div class="dot bg-warning"></div>
                  <span class="text-muted tiny">14:15</span> - Sortie d'onglet détectée (1/3)
                </div>
                <div class="log-item ps-3 position-relative">
                  <div class="dot bg-success"></div>
                  <span class="text-muted tiny">14:45</span> - Test soumis normalement
                </div>
              </div>
            </div>
          </div>

     
          <div class="col-lg-8">
            <div class="glass-card p-4 rounded-5 shadow-sm border-0 mb-4 bg-indigo-gradient text-white">
              <h5 class="fw-bold mb-3"><i class="fa fa-robot me-2"></i>Verdict de l'IA EvaluaTech</h5>
              <p class="small opacity-90 leading-relaxed">
                "Candidat à fort potentiel technique. Démontre une maîtrise exceptionnelle des concepts réactifs. 
                Sa vitesse de résolution est supérieure à la moyenne de 25%. Profil recommandé pour un poste de Senior."
              </p>
            </div>

            <div class="glass-card p-4 rounded-5 shadow-sm border-0">
              <h6 class="fw-bold text-slate-800 mb-4">Répartition technique</h6>
              <div v-for="skill in skills" :key="skill.name" class="mb-4">
                <div class="d-flex justify-content-between mb-1">
                  <span class="small fw-bold text-slate-700">{{ skill.name }}</span>
                  <span class="small fw-bold text-indigo">{{ skill.val }}%</span>
                </div>
                <div class="progress" style="height: 8px; border-radius: 10px; background: #f1f5f9;">
                  <div class="progress-bar bg-indigo" :style="{width: skill.val + '%'}"></div>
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
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

const skills = [
  { name: 'Vue.js Framework', val: 92 },
  { name: 'Architecture Frontend', val: 88 },
  { name: 'Logique Algorithmique', val: 75 },
  { name: 'Tests Unitaires', val: 60 }
];
</script>

<style scoped>
.admin-body { background: #f8fafc; min-height: 100vh; font-family: 'Plus Jakarta Sans', sans-serif; }
.glass-card { background: white; border: 1px solid #e2e8f0; }
.bg-indigo-gradient { background: linear-gradient(135deg, #4f46e5 0%, #312e81 100%); }
.audit-timeline { border-left: none; }
.log-item { border-left: 2px solid #f1f5f9; }
.dot { position: absolute; left: -6px; top: 5px; width: 10px; height: 10px; border-radius: 50%; }
.text-indigo { color: #4f46e5 !important; }
.btn-indigo { background: #4f46e5; color: white; border: none; font-weight: 700; }
.btn-light-pro { background: white; border: 1px solid #e2e8f0; color: #64748b; font-weight: 700; border-radius: 10px; }
.tiny { font-size: 10px; }
</style>