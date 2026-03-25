<template>
  <div class="d-flex admin-body">
    <AppSidebar />
    <div class="content flex-grow-1 p-4">
      <AppNavbar />

      <div class="main-viewport mt-4 animate__animated animate__fadeIn">
        
        <!-- EN-TÊTE & ACTIONS -->
        <div class="d-flex justify-content-between align-items-center mb-4">
          <div>
            <h2 class="fw-800 m-0">Rôles & Permissions</h2>
            <p class="text-muted small">Gérez les rôles et attribuez les permissions pour contrôler l'accès au sein de votre organisation.</p>
          </div>
          <div class="d-flex gap-2">
            <button class="btn-secondary-pro"><i class="fa-solid fa-arrow-left me-2"></i> Retour au Personnel</button>
            <button @click="openAddModal" class="btn-primary-gradient">
              <i class="fa-solid fa-plus me-2"></i> Ajouter un rôle
            </button>
          </div>
        </div>

        <!-- STATISTIQUES (Cartes KPI) -->
        <div class="row g-3 mb-4">
          <div class="col-md-3" v-for="stat in stats" :key="stat.label">
            <div class="glass-card p-3 d-flex align-items-center gap-3 border-0 shadow-sm">
              <div class="icon-stat-box" :style="{ color: stat.color, background: stat.bg }">
                <i :class="stat.icon"></i>
              </div>
              <div>
                <div class="fw-800 fs-4 text-dark">{{ stat.value }}</div>
                <div class="tiny text-muted uppercase fw-bold">{{ stat.label }}</div>
              </div>
            </div>
          </div>
        </div>

        <!-- BARRE DE RECHERCHE -->
        <div class="glass-card p-3 mb-4 border-0 shadow-sm d-flex align-items-center gap-3">
          <div class="search-vessel flex-grow-1">
            <i class="fa-solid fa-magnifying-glass search-icon"></i>
            <input type="text" class="input-search-pro" placeholder="Rechercher des rôles...">
          </div>
          <div class="d-flex gap-2">
            <button class="btn-icon-square active"><i class="fa-solid fa-grip-vertical"></i></button>
            <button class="btn-icon-square"><i class="fa-solid fa-list"></i></button>
          </div>
        </div>

        <!-- GRILLE DES RÔLES -->
        <div class="row g-4">
          <div class="col-md-4" v-for="(role, index) in roles" :key="role.name">
            <div class="role-card-premium p-4 h-100">
              <div class="d-flex justify-content-between align-items-start mb-3">
                <div class="d-flex align-items-center gap-3">
                  <div class="role-icon-vessel"><i class="fa-solid fa-shield-halved"></i></div>
                  <div>
                    <div class="fw-bold d-flex align-items-center gap-2 text-dark">
                      {{ role.name }} 
                      <span v-if="role.isDefault" class="badge-default">Par défaut</span>
                    </div>
                    <div class="tiny text-muted">{{ role.count }} membres</div>
                  </div>
                </div>
                <div class="dropdown">
                  <i class="fa-solid fa-ellipsis-vertical text-muted cursor-pointer" data-bs-toggle="dropdown"></i>
                  <ul class="dropdown-menu shadow border-0">
                    <li><a class="dropdown-item small fw-bold" @click="openEditModal(role)" href="#">Modifier</a></li>
                    <li><a class="dropdown-item small fw-bold text-danger" @click="deleteRole(index)" href="#">Supprimer</a></li>
                  </ul>
                </div>
              </div>

              <p class="small text-muted mb-3">{{ role.description }}</p>
              
              <div class="permissions-preview">
                <label class="tiny text-muted uppercase fw-bold d-block mb-2">Permissions</label>
                <div class="d-flex flex-wrap gap-2">
                  <span v-for="p in role.previewPermissions" :key="p" class="perm-tag">
                    <i class="fa-solid fa-circle-check me-1"></i> {{ p }}
                  </span>
                  <span v-if="role.permissions.length > 4" class="perm-tag-more">
                    +{{ role.permissions.length - 4 }} de plus
                  </span>
                </div>
              </div>

              <div class="mt-4 pt-3 border-top d-flex justify-content-between align-items-center">
                <span class="tiny text-muted">Créé le : {{ role.createdAt }}</span>
                <button @click="openViewModal(role)" class="btn-link-sm">Détails <i class="fa-solid fa-chevron-right ms-1"></i></button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- MODALE : AJOUTER / MODIFIER -->
    <Transition name="fade">
      <div v-if="showModal" class="modal-overlay" @click.self="closeModal">
        <div class="modal-card shadow-pro animate__animated animate__slideInUp">
          
          <div class="modal-header-pro">
            <h5 class="fw-800 m-0">{{ isViewOnly ? 'Détails du rôle' : (isEditing ? 'Modifier le rôle' : 'Ajouter un nouveau rôle') }}</h5>
            <button @click="closeModal" class="btn-close-modal">&times;</button>
          </div>

          <div class="modal-body-pro custom-scrollbar">
            <!-- Détails du rôle -->
            <section class="mb-5">
              <div class="section-title"><i class="fa-solid fa-tags text-amber me-2"></i> Détails du rôle</div>
              <div class="mb-3">
                <label class="form-label-pro">Nom du rôle *</label>
                <input type="text" v-model="form.name" class="input-pro" placeholder="ex. Manager, Formateur, Évaluateur..." :disabled="isViewOnly">
              </div>
              <div class="mb-3">
                <label class="form-label-pro">Description</label>
                <textarea v-model="form.description" class="input-pro" rows="2" placeholder="Décrivez l'objectif de ce rôle..." :disabled="isViewOnly"></textarea>
              </div>
            </section>

            <!-- Permissions Groupées -->
            <section>
              <div class="d-flex justify-content-between align-items-center mb-4">
                <div class="section-title m-0"><i class="fa-solid fa-shield-halved text-amber me-2"></i> Permissions</div>
                <div class="d-flex gap-3" v-if="!isViewOnly">
                  <button @click="selectAll" class="btn-link-pro text-amber">Tout sélectionner</button>
                  <button @click="clearAll" class="btn-link-pro text-muted">Tout effacer</button>
                </div>
              </div>

              <div v-for="cat in permissionGroups" :key="cat.title" class="permission-category mb-4">
                <div class="d-flex justify-content-between align-items-center mb-2">
                  <div class="category-header fw-bold small">
                    <i :class="cat.icon + ' me-2'"></i> {{ cat.title }}
                  </div>
                  <span class="counter tiny text-muted fw-bold">{{ getSelectedCount(cat.items) }}/{{ cat.items.length }}</span>
                </div>

                <div class="permission-grid">
                  <div v-for="item in cat.items" :key="item.id" 
                       class="permission-item-card" 
                       :class="{ active: form.permissions.includes(item.id), 'disabled-card': isViewOnly }"
                       @click="!isViewOnly && togglePermission(item.id)">
                    <div class="form-check m-0 d-flex align-items-start">
                      <input class="form-check-input" type="checkbox" :value="item.id" v-model="form.permissions" :disabled="isViewOnly">
                      <div class="ms-2">
                        <div class="fw-bold text-dark small">{{ item.label }}</div>
                        <div class="tiny text-muted">{{ item.desc }}</div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </section>
          </div>

          <div class="modal-footer-pro">
            <button @click="closeModal" class="btn-outline-tech">{{ isViewOnly ? 'Fermer' : 'Annuler' }}</button>
            <button v-if="!isViewOnly" @click="saveRole" class="btn-primary-gradient px-5">
              {{ isEditing ? 'Mettre à jour' : 'Enregistrer le rôle' }}
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import AppSidebar from '../components/AppSidebar.vue';
import AppNavbar from '../components/AppNavbar.vue';

const showModal = ref(false);
const isEditing = ref(false);
const isViewOnly = ref(false);

// Statistiques
const stats = [
  { label: 'Total des rôles', value: 2, icon: 'fa-solid fa-shield-halved', color: '#eab308', bg: '#fffbeb' },
  { label: 'Personnel assigné', value: 1, icon: 'fa-solid fa-user-group', color: '#10b981', bg: '#ecfdf5' },
  { label: 'Total des permissions', value: 12, icon: 'fa-solid fa-key', color: '#3b82f6', bg: '#eff6ff' },
  { label: 'Catégories', value: 4, icon: 'fa-solid fa-layer-group', color: '#f59e0b', bg: '#fff7ed' },
];

const roles = ref([
  { 
    name: 'Admin', 
    description: 'Rôle administrateur par défaut avec un accès complet à toutes les fonctionnalités.', 
    isDefault: true,
    count: 1, 
    createdAt: '24 Fév 2026',
    previewPermissions: ['Supprimer Staff', 'Voir Candidats', 'Voir Groupes', 'Ajouter Staff'],
    permissions: ['del_can', 'inv_can', 'view_can', 'add_grp', 'del_grp', 'view_grp', 'add_rol', 'del_rol', 'del_staff', 'add_staff', 'view_staff', 'edit_staff'] 
  },
]);

const form = reactive({ name: '', description: '', permissions: [] });

const permissionGroups = [
  {
    title: 'Gestion des Candidats',
    icon: 'fa-solid fa-users',
    items: [
      { id: 'del_can', label: 'Supprimer Candidat', desc: 'Supprimer des candidats de la base' },
      { id: 'inv_can', label: 'Inviter Candidat', desc: 'Envoyer des invitations aux nouveaux candidats' },
      { id: 'view_can', label: 'Voir Candidats', desc: 'Consulter la liste et les détails' },
    ]
  },
  {
    title: 'Gestion des Groupes',
    icon: 'fa-solid fa-layer-group',
    items: [
      { id: 'add_grp', label: 'Ajouter Groupe', desc: 'Créer et modifier des groupes' },
      { id: 'del_grp', label: 'Supprimer Groupe', desc: 'Supprimer des groupes existants' },
      { id: 'view_grp', label: 'Voir Groupes', desc: 'Consulter la liste des groupes' },
    ]
  },
  {
    title: 'Gestion des Rôles',
    icon: 'fa-solid fa-shield-lock',
    items: [
      { id: 'add_rol', label: 'Ajouter Rôle', desc: 'Créer des rôles personnalisés' },
      { id: 'del_rol', label: 'Supprimer Rôle', desc: 'Retirer des rôles du système' },
      { id: 'view_rol', label: 'Voir Rôles', desc: 'Consulter les permissions attribuées' },
    ]
  },
  {
    title: 'Gestion du Personnel',
    icon: 'fa-solid fa-user-tie',
    items: [
      { id: 'add_staff', label: 'Ajouter Staff', desc: 'Ajouter des membres à l\'équipe' },
      { id: 'del_staff', label: 'Supprimer Staff', desc: 'Révoquer l\'accès d\'un membre' },
      { id: 'view_staff', label: 'Voir Staff', desc: 'Voir la liste des collaborateurs' },
    ]
  }
];

const openAddModal = () => { 
  isEditing.value = false; 
  isViewOnly.value = false;
  resetForm(); 
  showModal.value = true; 
};

const openEditModal = (role) => { 
  isEditing.value = true; 
  isViewOnly.value = false;
  Object.assign(form, role); 
  showModal.value = true; 
};

const openViewModal = (role) => {
  Object.assign(form, role);
  isViewOnly.value = true;
  showModal.value = true;
};

const closeModal = () => { showModal.value = false; };
const resetForm = () => { form.name = ''; form.description = ''; form.permissions = []; };

const togglePermission = (id) => {
  const index = form.permissions.indexOf(id);
  if (index > -1) form.permissions.splice(index, 1);
  else form.permissions.push(id);
};

const getSelectedCount = (items) => items.filter(i => form.permissions.includes(i.id)).length;
const selectAll = () => { form.permissions = permissionGroups.flatMap(g => g.items.map(i => i.id)); };
const clearAll = () => { form.permissions = []; };

const saveRole = () => {
  // Logique d'enregistrement ici
  showModal.value = false;
};

const deleteRole = (index) => {
  if (confirm('Voulez-vous vraiment supprimer ce rôle ?')) {
    roles.value.splice(index, 1);
  }
};
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap');

.admin-body { background: #f8fafc; font-family: 'Plus Jakarta Sans', sans-serif; min-height: 100vh; }
.fw-800 { font-weight: 800; letter-spacing: -1px; }

/* KPI Cards */
.icon-stat-box { width: 45px; height: 45px; border-radius: 12px; display: flex; align-items: center; justify-content: center; font-size: 20px; }

/* Recherche */
.input-search-pro { border: none; background: transparent; outline: none; width: 100%; font-size: 14px; font-weight: 600; color: #1e293b; }
.search-icon { color: #94a3b8; }
.btn-icon-square { width: 38px; height: 38px; border-radius: 8px; border: 1px solid #f1f5f9; background: white; color: #94a3b8; }
.btn-icon-square.active { background: #fffbeb; color: #eab308; border-color: #fef3c7; }

/* Carte Rôle */
.role-card-premium { background: white; border: 2px solid #fef3c7; border-radius: 20px; transition: 0.3s; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }
.role-card-premium:hover { transform: translateY(-5px); box-shadow: 0 10px 20px rgba(0,0,0,0.05); }
.role-icon-vessel { width: 40px; height: 40px; background: #fffbeb; color: #eab308; border-radius: 10px; display: flex; align-items: center; justify-content: center; }
.badge-default { background: #fffbeb; color: #b45309; font-size: 9px; font-weight: 800; padding: 2px 8px; border-radius: 5px; text-transform: uppercase; }

.perm-tag { background: #ecfdf5; color: #065f46; font-size: 10px; font-weight: 700; padding: 4px 10px; border-radius: 50px; display: flex; align-items: center; }
.perm-tag-more { background: #fffbeb; color: #b45309; font-size: 10px; font-weight: 800; padding: 4px 10px; border-radius: 50px; }

/* Modale */
.modal-overlay { position: fixed; inset: 0; background: rgba(15, 23, 42, 0.4); backdrop-filter: blur(8px); z-index: 2000; display: flex; align-items: center; justify-content: center; }
.modal-card { background: white; width: 100%; max-width: 750px; height: 90vh; border-radius: 28px; display: flex; flex-direction: column; overflow: hidden; }
.modal-header-pro { padding: 25px 30px; border-bottom: 1px solid #f1f5f9; display: flex; justify-content: space-between; align-items: center; }
.modal-body-pro { padding: 30px; overflow-y: auto; background: #fcfdfe; flex-grow: 1; }
.modal-footer-pro { padding: 20px 30px; border-top: 1px solid #f1f5f9; display: flex; justify-content: flex-end; gap: 15px; background: white; }

/* Formulaire */
.section-title { font-size: 13px; font-weight: 800; text-transform: uppercase; letter-spacing: 1px; color: #1e293b; margin-bottom: 20px; }
.form-label-pro { font-size: 12px; font-weight: 700; color: #64748b; margin-bottom: 6px; display: block; }
.input-pro { width: 100%; padding: 14px 20px; border-radius: 14px; border: 1.5px solid #e2e8f0; background: #f8fafc; font-size: 14px; outline: none; transition: 0.3s; }
.input-pro:focus { border-color: #eab308; background: white; box-shadow: 0 0 0 4px rgba(234, 179, 8, 0.1); }

/* Permissions */
.category-header { font-weight: 800; color: #475569; font-size: 13px; text-transform: uppercase; }
.permission-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
.permission-item-card { padding: 15px; border: 1.5px solid #f1f5f9; border-radius: 16px; cursor: pointer; transition: 0.2s; background: white; }
.permission-item-card:hover:not(.disabled-card) { border-color: #e2e8f0; transform: translateY(-2px); }
.permission-item-card.active { border-color: #eab308; background: #fffbeb; }
.disabled-card { opacity: 0.7; cursor: not-allowed; }

.form-check-input:checked { background-color: #eab308; border-color: #eab308; }

/* Boutons */
.btn-primary-gradient {
  background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
  color: white; border: none; padding: 12px 25px; border-radius: 14px;
  font-weight: 700; font-size: 14px; transition: 0.3s;
}
.btn-primary-gradient:hover { transform: translateY(-2px); box-shadow: 0 10px 20px rgba(0,0,0,0.1); }

.btn-secondary-pro { background: white; border: 1px solid #e2e8f0; color: #475569; padding: 10px 20px; border-radius: 14px; font-weight: 700; font-size: 13px; }
.btn-outline-tech { background: white; border: 1.5px solid #e2e8f0; padding: 10px 25px; border-radius: 14px; font-weight: 700; color: #64748b; }
.btn-link-pro { background: none; border: none; font-size: 11px; font-weight: 800; text-transform: uppercase; }
.btn-link-sm { background: none; border: none; color: #475569; font-size: 12px; font-weight: 700; transition: 0.2s; }
.btn-link-sm:hover { color: #0f172a; }
.btn-close-modal { background: none; border: none; font-size: 28px; color: #94a3b8; }

.text-amber { color: #eab308 !important; }
.glass-card { background: white; border-radius: 20px; }
.tiny { font-size: 10px; }
.uppercase { text-transform: uppercase; }
</style>