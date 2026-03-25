<template>
  <div class="d-flex admin-body">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.2/css/all.min.css">
    
    <AppSidebar />
    
    <div class="content flex-grow-1 bg-light-soft">
      <AppNavbar />
      
      <div class="p-4 pt-2">
        <!-- EN-TÊTE -->
        <header class="d-flex justify-content-between align-items-end mb-4">
          <div>
            <h2 class="page-title mb-1">Banque de Questions</h2>
            <p class="text-muted small mb-0">Gérez et organisez vos questions d'évaluation par thème et complexité.</p>
          </div>
          <div class="d-flex gap-2">
            <button class="btn-evalia-secondary" @click="generateAI">
              <i class="fa-solid fa-wand-magic-sparkles me-2"></i>Générer par IA
            </button>
            <button class="btn-evalia-primary shadow-sm" @click="showAddModal = true">
              <i class="fa-solid fa-plus me-2"></i>Ajouter une question
            </button>
          </div>
        </header>

        <!-- CARTES DE STATISTIQUES -->
        <div class="row g-4 mb-4">
          <div class="col-md-4" v-for="s in stats" :key="s.label">
            <div class="stat-card shadow-sm border-0">
              <div class="stat-icon-wrapper" :style="{ backgroundColor: s.bg, color: s.color }">
                <i :class="s.icon"></i>
              </div>
              <div class="stat-meta ms-3">
                <h3 class="stat-value">{{ s.value }}</h3>
                <span class="stat-label">{{ s.label }}</span>
              </div>
            </div>
          </div>
        </div>

        <!-- RECHERCHE ET FILTRES -->
        <div class="filter-container mb-4 shadow-sm">
          <div class="search-box flex-grow-1">
            <i class="fa-solid fa-search search-icon"></i>
            <input v-model="searchQuery" type="text" placeholder="Rechercher une question, un mot-clé...">
          </div>
          <div class="filter-actions d-flex gap-2">
            <select v-model="filterTheme" class="form-select-evalia">
              <option value="">Tous les thèmes</option>
              <option value="Vue.js">Vue.js</option>
              <option value=".NET Core">.NET Core</option>
              <option value="SQL">SQL</option>
            </select>
            <select v-model="filterDifficulty" class="form-select-evalia">
              <option value="">Tous les niveaux</option>
              <option value="Facile">Facile</option>
              <option value="Moyen">Moyen</option>
              <option value="Difficile">Difficile</option>
            </select>
          </div>
        </div>

        <!-- BANNIÈRE IA ANIMÉE -->
        <transition name="fade">
          <div class="ai-banner mb-4" v-if="isGenerating">
            <div class="spinner-border spinner-border-sm text-white me-3"></div>
            <span>L'IA EvaluaTech compose de nouvelles questions...</span>
          </div>
        </transition>

        <!-- GRILLE DE QUESTIONS -->
        <div class="row g-4">
          <div class="col-xl-4 col-md-6" v-for="q in filteredQuestions" :key="q.id">
            <div class="question-card shadow-sm animate__animated animate__fadeInUp">
              <div class="card-header-q">
                <span :class="['badge-level', difficultyKey(q.difficulty)]">{{ q.difficulty }}</span>
                <div class="actions">
                   <button @click="openEditModal(q)" class="btn-icon-q edit" title="Modifier"><i class="fa-regular fa-pen-to-square"></i></button>
                   <button @click="deleteQuestion(q.id)" class="btn-icon-q delete" title="Supprimer"><i class="fa-regular fa-trash-can"></i></button>
                </div>
              </div>
              
              <h6 class="question-text">{{ q.text }}</h6>
              
              <div class="tags-row mb-4">
                <span class="tag-item theme">{{ q.theme }}</span>
                <span class="tag-item type">QCM</span>
              </div>
              
              <div class="card-footer-q">
                <div class="meta-item">
                  <i class="fa-regular fa-clock me-1"></i> {{ q.duration }}s
                </div>
                <div class="meta-item">
                  <i class="fa-solid fa-chart-line me-1"></i> {{ q.usage || 0 }} utilisations
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- MODALE : AJOUTER UNE QUESTION -->
      <transition name="fade">
        <div v-if="showAddModal" class="modal-overlay" @click.self="showAddModal = false">
          <div class="modal-card shadow-xl animate__animated animate__zoomIn">
            <div class="modal-header">
              <h5 class="fw-bold m-0"><i class="fa-solid fa-circle-plus text-indigo me-2"></i>Nouvelle Question</h5>
              <button class="btn-close-modal" @click="showAddModal = false">&times;</button>
            </div>
            
            <form @submit.prevent="submitNewQuestion" class="modal-body">
              <div class="mb-3">
                <label class="form-label-small">Énoncé de la question</label>
                <textarea v-model="newQuestion.text" class="custom-input" rows="3" placeholder="Ex: Quelle est la différence entre..." required></textarea>
              </div>

              <div class="row g-3 mb-3">
                <div class="col-6">
                  <label class="form-label-small">Thème</label>
                  <select v-model="newQuestion.theme" class="custom-input">
                    <option value="Vue.js">Vue.js</option>
                    <option value=".NET Core">.NET Core</option>
                    <option value="SQL">SQL</option>
                  </select>
                </div>
                <div class="col-6">
                  <label class="form-label-small">Difficulté</label>
                  <select v-model="newQuestion.difficulty" class="custom-input">
                    <option value="Facile">Facile</option>
                    <option value="Moyen">Moyen</option>
                    <option value="Difficile">Difficile</option>
                  </select>
                </div>
              </div>

              <div class="mb-4">
                <label class="form-label-small">Durée estimée (secondes)</label>
                <input v-model="newQuestion.duration" type="number" class="custom-input" min="10" max="300">
              </div>

              <div class="d-flex gap-2 justify-content-end">
                <button type="button" class="btn-evalia-secondary" @click="showAddModal = false">Annuler</button>
                <button type="submit" class="btn-evalia-primary">Enregistrer</button>
              </div>
            </form>
          </div>
        </div>
      </transition>

      <!-- MODALE : MODIFIER UNE QUESTION -->
      <transition name="fade">
        <div v-if="showEditModal" class="modal-overlay" @click.self="showEditModal = false">
          <div class="modal-card shadow-xl animate__animated animate__zoomIn">
            <div class="modal-header">
              <h5 class="fw-bold m-0"><i class="fa-solid fa-pen-to-square text-indigo me-2"></i>Modifier la Question</h5>
              <button class="btn-close-modal" @click="showEditModal = false">&times;</button>
            </div>
            
            <form @submit.prevent="submitEdit" class="modal-body" v-if="editingQuestion">
              <div class="mb-3">
                <label class="form-label-small">Énoncé de la question</label>
                <textarea v-model="editingQuestion.text" class="custom-input" rows="3" required></textarea>
              </div>

              <div class="row g-3 mb-3">
                <div class="col-6">
                  <label class="form-label-small">Thème</label>
                  <select v-model="editingQuestion.theme" class="custom-input">
                    <option value="Vue.js">Vue.js</option>
                    <option value=".NET Core">.NET Core</option>
                    <option value="SQL">SQL</option>
                  </select>
                </div>
                <div class="col-6">
                  <label class="form-label-small">Difficulté</label>
                  <select v-model="editingQuestion.difficulty" class="custom-input">
                    <option value="Facile">Facile</option>
                    <option value="Moyen">Moyen</option>
                    <option value="Difficile">Difficile</option>
                  </select>
                </div>
              </div>

              <div class="mb-4">
                <label class="form-label-small">Durée estimée (secondes)</label>
                <input v-model="editingQuestion.duration" type="number" class="custom-input" min="10" max="300">
              </div>

              <div class="d-flex gap-2 justify-content-end">
                <button type="button" class="btn-evalia-secondary" @click="showEditModal = false">Annuler</button>
                <button type="submit" class="btn-evalia-primary">Sauvegarder les modifications</button>
              </div>
            </form>
          </div>
        </div>
      </transition>

    </div>
  </div>
</template>

<script setup>
import { ref, computed, reactive, onMounted } from 'vue';
import axios from 'axios';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

const API_URL = "http://localhost:5172/api/Questions";

// États des modales
const showAddModal = ref(false);
const showEditModal = ref(false);
const isGenerating = ref(false);

// Recherche et Filtres
const searchQuery = ref('');
const filterTheme = ref('');
const filterDifficulty = ref('');

// Données
const questions = ref([]);
const editingQuestion = ref(null);

const newQuestion = reactive({
  text: '',
  theme: 'Vue.js',
  difficulty: 'Moyen',
  duration: 60
});

// Stats calculées
const stats = computed(() => [
  { label: 'Total Questions', value: questions.value.length, icon: 'fa-solid fa-database', bg: '#eff6ff', color: '#3b82f6' },
  { label: 'Thèmes Actifs', value: [...new Set(questions.value.map(q => q.theme))].length, icon: 'fa-solid fa-layer-group', bg: '#f5f3ff', color: '#8b5cf6' },
  { label: 'Temps Moyen', value: questions.value.length ? Math.round(questions.value.reduce((acc, q) => acc + q.duration, 0) / questions.value.length) + 's' : '0s', icon: 'fa-solid fa-clock', bg: '#fff7ed', color: '#f97316' }
]);

// CHARGEMENT INITIAL
onMounted(async () => {
  fetchQuestions();
});

const fetchQuestions = async () => {
  try {
    const response = await axios.get(API_URL);
    questions.value = response.data;
  } catch (error) {
    console.error("Erreur chargement :", error);
  }
};

// FILTRAGE
const filteredQuestions = computed(() => {
  return questions.value.filter(q => {
    const matchSearch = q.text.toLowerCase().includes(searchQuery.value.toLowerCase());
    const matchTheme = !filterTheme.value || q.theme === filterTheme.value;
    const matchDiff = !filterDifficulty.value || q.difficulty === filterDifficulty.value;
    return matchSearch && matchTheme && matchDiff;
  });
});

// AJOUT
const submitNewQuestion = async () => {
  try {
    const response = await axios.post(API_URL, { ...newQuestion });
    questions.value.unshift(response.data);
    showAddModal.value = false;
    // Reset
    newQuestion.text = '';
    newQuestion.duration = 60;
  } catch (error) {
    console.error("Erreur ajout :", error);
  }
};

// ÉDITION
const openEditModal = (q) => {
  editingQuestion.value = { ...q }; // Clone de l'objet
  showEditModal.value = true;
};

const submitEdit = async () => {
  try {
    await axios.put(`${API_URL}/${editingQuestion.value.id}`, editingQuestion.value);
    
    // Mise à jour locale du tableau
    const index = questions.value.findIndex(q => q.id === editingQuestion.value.id);
    if (index !== -1) {
      questions.value[index] = { ...editingQuestion.value };
    }
    
    showEditModal.value = false;
    editingQuestion.value = null;
  } catch (error) {
    console.error("Erreur modification :", error);
  }
};

// SUPPRESSION
const deleteQuestion = async (id) => {
  if (!confirm("Voulez-vous vraiment supprimer cette question ?")) return;
  try {
    await axios.delete(`${API_URL}/${id}`);
    questions.value = questions.value.filter(q => q.id !== id);
  } catch (error) {
    console.error("Erreur suppression :", error);
  }
};

const generateAI = () => {
  isGenerating.value = true;
  setTimeout(() => { isGenerating.value = false; }, 3000); // Simulation
};

const difficultyKey = (d) => {
  const map = { 'Facile': 'easy', 'Moyen': 'medium', 'Difficile': 'hard' };
  return map[d] || 'medium';
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap');

.admin-body { background: #f8fafc; font-family: 'Plus Jakarta Sans', sans-serif; min-height: 100vh; }
.bg-light-soft { background-color: #fcfcfd; }
.page-title { font-weight: 800; color: #1e293b; letter-spacing: -0.5px; }

/* BOUTONS EVALIATECH */
.btn-evalia-primary { background: #f59e0b; color: white; border: none; padding: 10px 24px; border-radius: 10px; font-weight: 700; transition: all 0.3s; }
.btn-evalia-primary:hover { background: #d97706; transform: translateY(-1px); }
.btn-evalia-secondary { background: white; border: 1px solid #e2e8f0; color: #1e293b; padding: 10px 24px; border-radius: 10px; font-weight: 600; }

/* STATS CARDS */
.stat-card { background: white; padding: 20px; border-radius: 16px; display: flex; align-items: center; border: 1px solid #f1f5f9; }
.stat-icon-wrapper { width: 48px; height: 48px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 20px; }
.stat-value { font-size: 24px; font-weight: 800; color: #1e293b; margin: 0; }
.stat-label { font-size: 10px; color: #94a3b8; font-weight: 700; text-transform: uppercase; letter-spacing: 0.5px; }

/* FILTRES */
.filter-container { background: white; padding: 12px; border-radius: 16px; display: flex; gap: 12px; border: 1px solid #f1f5f9; align-items: center; }
.search-box { position: relative; flex-grow: 1; display: flex; align-items: center; }
.search-icon { position: absolute; left: 15px; color: #cbd5e1; font-size: 14px; }
.search-box input { width: 100%; padding: 10px 15px 10px 40px; border-radius: 10px; border: 1px solid transparent; background: #f8fafc; font-size: 14px; outline: none; }
.search-box input:focus { border-color: #f59e0b; background: white; }
.form-select-evalia { border: 1px solid transparent; background: #f8fafc; border-radius: 10px; padding: 8px 12px; font-size: 13px; font-weight: 600; color: #64748b; outline: none; }

/* QUESTION CARD */
.question-card { background: white; border-radius: 20px; padding: 24px; border: 1px solid #f1f5f9; transition: all 0.3s ease; height: 100%; display: flex; flex-direction: column; }
.question-card:hover { border-color: #f59e0b; transform: translateY(-4px); }
.card-header-q { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 16px; }
.badge-level { padding: 4px 10px; border-radius: 6px; font-size: 10px; font-weight: 800; text-transform: uppercase; }
.badge-level.easy { background: #ecfdf5; color: #10b981; }
.badge-level.medium { background: #fffbeb; color: #f59e0b; }
.badge-level.hard { background: #fef2f2; color: #ef4444; }

.btn-icon-q { background: none; border: none; padding: 4px; color: #cbd5e1; transition: 0.2s; }
.btn-icon-q.edit:hover { color: #4f46e5; }
.btn-icon-q.delete:hover { color: #ef4444; }

.question-text { font-weight: 700; color: #1e293b; line-height: 1.5; margin-bottom: 20px; flex-grow: 1; font-size: 15px; }
.tag-item { background: #f1f5f9; color: #64748b; padding: 4px 12px; border-radius: 8px; font-size: 11px; font-weight: 700; }
.tag-item.theme { background: #f5f3ff; color: #4f46e5; }

.card-footer-q { display: flex; justify-content: space-between; padding-top: 15px; border-top: 1px solid #f8fafc; }
.meta-item { font-size: 12px; font-weight: 600; color: #94a3b8; }

/* MODALE STYLE */
.modal-overlay { position: fixed; inset: 0; background: rgba(15, 23, 42, 0.4); backdrop-filter: blur(5px); display: flex; align-items: center; justify-content: center; z-index: 3000; }
.modal-card { background: white; width: 500px; border-radius: 24px; padding: 0; overflow: hidden; }
.modal-header { padding: 20px 24px; border-bottom: 1px solid #f1f5f9; display: flex; justify-content: space-between; align-items: center; }
.modal-body { padding: 24px; }
.form-label-small { display: block; font-size: 12px; font-weight: 700; color: #64748b; margin-bottom: 6px; text-transform: uppercase; }
.custom-input { width: 100%; padding: 12px; border: 1px solid #e2e8f0; border-radius: 12px; font-size: 14px; outline: none; background: #f8fafc; }
.custom-input:focus { border-color: #f59e0b; background: white; }
.btn-close-modal { background: none; border: none; font-size: 24px; color: #94a3b8; }
.text-indigo { color: #4f46e5; }

.ai-banner { background: linear-gradient(135deg, #4f46e5 0%, #3730a3 100%); color: white; padding: 14px 20px; border-radius: 12px; display: flex; align-items: center; font-weight: 600; font-size: 14px; }

/* TRANSITIONS */
.fade-enter-active, .fade-leave-active { transition: opacity 0.3s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>