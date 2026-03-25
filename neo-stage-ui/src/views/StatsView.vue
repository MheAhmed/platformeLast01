<template>
  <div class="d-flex admin-body">
    <!-- 1. SIDEBAR -->
    <AppSidebar />

    <div class="content flex-grow-1">
      <!-- 2. NAVBAR -->
      <AppNavbar />

      <main class="p-4 animate-fade-in">
        <!-- HEADER ANALYTIQUE -->
        <div class="d-flex justify-content-between align-items-end mb-4">
          <div>
            <nav class="breadcrumb-cyber mb-2">ANALYTICS / PERFORMANCE_GLOBALE</nav>
            <h2 class="fw-800 text-navy m-0">
              Statistiques <span>Globales</span>
            </h2>
          </div>
          <div class="d-flex gap-2">
            <button class="btn-outline-tech-sm"><i class="fa-solid fa-calendar-day me-2"></i>30 derniers jours</button>
            <button class="btn-primary-pro-sm"><i class="fa-solid fa-download me-2"></i>Rapport complet</button>
          </div>
        </div>

        <!-- 3. KPI CARDS (Bento Style) -->
        <div class="row g-3 mb-4">
          <div class="col-md-3" v-for="kpi in kpis" :key="kpi.label">
            <div class="glass-card p-3 border-0 shadow-sm d-flex align-items-center gap-3">
              <div class="icon-vessel-sm" :style="{ background: kpi.bg, color: kpi.color }">
                <i :class="kpi.icon"></i>
              </div>
              <div>
                <div class="fw-800 fs-4 text-navy">{{ kpi.value }}</div>
                <div class="tiny fw-bold text-muted uppercase">{{ kpi.label }}</div>
              </div>
            </div>
          </div>
        </div>

        <div class="row g-4">
          <!-- 4. REPARTITION DES SCORES (Histogramme amélioré) -->
          <div class="col-lg-8">
            <div class="glass-card p-4 h-100 shadow-sm border-0">
              <div class="d-flex justify-content-between align-items-center mb-5">
                <h6 class="fw-bold m-0 text-navy uppercase tiny ls-1">Répartition des Scores par Groupe</h6>
                <div class="badge bg-light text-navy border tiny fw-bold">MOYENNE : 74%</div>
              </div>
              
              <div class="chart-container-pro d-flex align-items-end gap-3">
                <div v-for="(group, idx) in chartData" :key="idx" class="chart-column-wrapper">
                  <div class="chart-value-hint">{{ group.score }}%</div>
                  <div class="chart-bar-pro" :style="{ height: group.score + '%' }">
                    <div class="bar-glow"></div>
                  </div>
                  <span class="chart-label-pro">{{ group.name }}</span>
                </div>
              </div>
            </div>
          </div>

          <!-- 5. LEADERBOARD (Top Candidats stylisé) -->
          <div class="col-lg-4">
            <div class="glass-card p-4 h-100 shadow-sm border-0">
              <div class="d-flex justify-content-between align-items-center mb-4">
                <h6 class="fw-bold m-0 text-navy uppercase tiny ls-1">Meilleures Performances</h6>
                <i class="fa-solid fa-award text-amber fs-5"></i>
              </div>

              <div class="top-users-list">
                <div v-for="(user, index) in topUsers" :key="user.name" class="user-rank-card mb-3">
                  <div class="rank-number" :class="'rank-' + (index + 1)">{{ index + 1 }}</div>
                  <div class="avatar-sm-circle bg-navy text-white fw-bold">{{ user.name.charAt(0) }}</div>
                  <div class="flex-grow-1 ms-3">
                    <div class="small fw-800 text-navy">{{ user.name }}</div>
                    <div class="tiny text-muted fw-bold">{{ user.test }}</div>
                  </div>
                  <div class="score-badge-pro">
                    {{ user.score }}%
                  </div>
                </div>
              </div>
              
              <button class="btn btn-light border w-100 mt-3 tiny fw-800 text-muted uppercase">Voir le classement complet</button>
            </div>
          </div>
        </div>
      </main>
    </div>
  </div>
</template>

<script setup>
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

const kpis = [
  { label: 'Tests Finis', value: '1,284', icon: 'fa-solid fa-check-double', color: '#10B981', bg: '#ecfdf5' },
  { label: 'Moyenne Glo.', value: '76.4%', icon: 'fa-solid fa-chart-line', color: '#3B82F6', bg: '#eff6ff' },
  { label: 'Candidats IA', value: '450', icon: 'fa-solid fa-brain', color: '#EAB308', bg: '#fffbeb' },
  { label: 'Taux Échec', value: '12%', icon: 'fa-solid fa-triangle-exclamation', color: '#EF4444', bg: '#fff1f2' },
];

const chartData = [
  { name: 'G. Alpha', score: 60 },
  { name: 'G. Beta', score: 85 },
  { name: 'G. Gamma', score: 45 },
  { name: 'G. Delta', score: 95 },
  { name: 'G. Epsilon', score: 70 },
];

const topUsers = [
  { name: 'Oumayma M.', test: 'Frontend Vue', score: 98 },
  { name: 'Ahmed R.', test: 'Backend .NET', score: 95 },
  { name: 'Aicha G.', test: 'SQL Expert', score: 92 }
];
</script>

<style scoped>
/* --- TYPOGRAPHIE & BASES --- */
.breadcrumb-cyber { font-family: monospace; font-size: 10px; color: #94a3b8; letter-spacing: 2px; }
.fw-800 { font-weight: 800; }
.ls-1 { letter-spacing: 1px; }

/* --- ICON BOXES --- */
.icon-vessel-sm {
  width: 42px; height: 42px;
  border-radius: 12px;
  display: flex; align-items: center; justify-content: center;
  font-size: 1.2rem;
}

/* --- GRAPHIQUE CUSTOM --- */
.chart-container-pro {
  height: 300px;
  padding-bottom: 30px;
  border-bottom: 2px solid #f1f5f9;
}
.chart-column-wrapper {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  position: relative;
  height: 100%;
  justify-content: flex-end;
}
.chart-bar-pro {
  width: 45px;
  background: linear-gradient(to top, #EAB308, #FCD34D);
  border-radius: 8px 8px 4px 4px;
  position: relative;
  transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
}
.chart-bar-pro:hover {
  transform: scaleX(1.1);
  filter: brightness(1.1);
}
.bar-glow {
  position: absolute; top: 0; left: 0; width: 100%; height: 20px;
  background: white; opacity: 0.2; border-radius: 8px 8px 0 0;
}
.chart-label-pro {
  position: absolute; bottom: -30px;
  font-size: 10px; font-weight: 800; color: #94a3b8; text-transform: uppercase;
}
.chart-value-hint {
  font-size: 11px; font-weight: 800; color: #0F172A; margin-bottom: 8px;
}

/* --- LEADERBOARD --- */
.user-rank-card {
  display: flex; align-items: center;
  padding: 12px;
  background: #f8fafc;
  border-radius: 16px;
  border: 1px solid #f1f5f9;
  transition: 0.2s;
}
.user-rank-card:hover { border-color: #EAB308; background: #fff; }

.rank-number {
  width: 24px; height: 24px;
  border-radius: 50%;
  font-size: 10px; font-weight: 900;
  display: flex; align-items: center; justify-content: center;
  margin-right: 10px;
}
.rank-1 { background: #FEF9C3; color: #854D0E; }
.rank-2 { background: #F1F5F9; color: #475569; }
.rank-3 { background: #FFF7ED; color: #9A3412; }

.avatar-sm-circle {
  width: 35px; height: 35px;
  border-radius: 50%;
  display: flex; align-items: center; justify-content: center; font-size: 12px;
}

.score-badge-pro {
  background: white; padding: 4px 10px;
  border-radius: 50px; font-weight: 800;
  color: #10B981; border: 1px solid #dcfce7;
  font-size: 12px;
}

/* --- BOUTONS --- */
.btn-primary-pro-sm {
  background: #0F172A; color: white; border: none;
  padding: 8px 16px; border-radius: 10px; font-size: 11px; font-weight: 800;
}
.btn-outline-tech-sm {
  background: white; border: 1.5px solid #e2e8f0; color: #64748b;
  padding: 8px 16px; border-radius: 10px; font-size: 11px; font-weight: 800;
}
</style>